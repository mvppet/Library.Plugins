using FluentAssertions;

using Library.Plugins.Tests.Contracts;

using Microsoft.Extensions.DependencyInjection;

namespace Library.Plugins.Tests;

public sealed class PluginInstanceTests
{
	private static readonly (string, string)[] Two =
	[
		("Plugins:Load:0", "Greeter"),
		("Plugins:Instances:Morning:Plugin", "Greeter"),
		("Plugins:Instances:Morning:Settings:Text", "Good morning"),
		("Plugins:Instances:Evening:Plugin", "greeter"),
		("Plugins:Instances:Evening:Settings:Repeat", "2")
	];

	[Fact]
	public void One_plugin_can_be_used_twice_with_different_settings()
	{
		var builder = TestApplication.Create(Two);

		builder.AddPlugins();

		using var host = builder.Build();
		var morning = host.Services.GetRequiredKeyedService<IMessage>("Morning");
		var evening = host.Services.GetRequiredKeyedService<IMessage>("Evening");
		(morning.Text, morning.Repeat).Should().Be(("Good morning", 1));
		(evening.Text, evening.Repeat).Should().Be(("Hello from the plugin's file", 2));
	}

	[Fact]
	public void Instances_replace_the_one_with_the_plugins_own_name_and_share_its_code()
	{
		var plugins = TestApplication.Create(Two).AddPlugins().Plugins;

		plugins.Select(plugin => plugin.InstanceName).Should().Equal("Evening", "Morning");
		plugins[0].GetType().Should().Be(plugins[1].GetType());
		plugins[0].Folder.Should().Be(plugins[1].Folder);
	}

	[Fact]
	public void Each_instance_has_an_id_of_its_own()
	{
		var plugins = TestApplication.Create([.. Two, ("Plugins:Load:1", "Farewell")]).AddPlugins().Plugins;

		var ids = plugins.Select(plugin => plugin.Id).ToList();
		ids.Should().HaveCount(3).And.OnlyHaveUniqueItems().And.NotContain(Guid.Empty);
		plugins.Select(plugin => plugin.Id).Should().Equal(ids, "an instance keeps its id");
	}

	[Fact]
	public void A_compiled_in_plugin_can_be_used_twice()
	{
		var builder = TestApplication.Create(
			("Plugins:Load:0", "Painter"),
			("Plugins:Instances:Door:Plugin", "Painter"),
			("Plugins:Instances:Door:Settings:Colour", "red"),
			("Plugins:Instances:Wall:Plugin", "Painter"),
			("Plugins:Instances:Wall:Settings:Colour", "white"));

		var plugins = builder.AddPlugins(options => options.AddBuiltIn<BuiltInPlugin>("Painter")).Plugins;

		plugins.Cast<BuiltInPlugin>().Select(plugin => plugin.Colour).Should().Equal("red", "white");
	}

	[Fact]
	public void An_instance_of_a_plugin_that_is_not_listed_is_a_problem()
	{
		var builder = TestApplication.Create(("Plugins:Instances:Morning:Plugin", "Greeter"));

		var act = () => builder.AddPlugins();

		act.Should().Throw<PluginException>().WithMessage("*Morning: It uses the plugin Greeter, which is not listed*");
	}

	[Fact]
	public void Two_plugins_cannot_use_the_same_name()
	{
		var builder = TestApplication.Create(
			("Plugins:Load:0", "Greeter"),
			("Plugins:Load:1", "Farewell"),
			("Plugins:Instances:Farewell:Plugin", "Greeter"));

		var act = () => builder.AddPlugins();

		act.Should().Throw<PluginException>().WithMessage("*Farewell: Another plugin's instance already has this name.*");
	}
}
