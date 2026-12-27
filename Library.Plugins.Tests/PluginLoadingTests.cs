using FluentAssertions;

using Library.Plugins.Tests.Contracts;

using Microsoft.Extensions.DependencyInjection;

namespace Library.Plugins.Tests;

public sealed class PluginLoadingTests
{
	[Fact]
	public void Only_the_listed_plugins_are_loaded()
	{
		var builder = TestApplication.Create(("Plugins:Load:0", "Farewell"));

		builder.AddPlugins();

		using var host = builder.Build();
		host.Services.GetServices<IMessage>().Should().ContainSingle().Which.Text.Should().Be("Goodbye");
	}

	[Fact]
	public void With_none_listed_the_application_runs_without_plugins()
	{
		var builder = TestApplication.Create();

		builder.AddPlugins();

		using var host = builder.Build();
		host.Services.GetRequiredService<PluginCatalogue>().Plugins.Should().BeEmpty();
	}

	[Fact]
	public void Plugins_load_in_the_order_listed_and_the_application_can_see_them()
	{
		var builder = TestApplication.Create(("Plugins:Load:0", "Greeter"), ("Plugins:Load:1", "Farewell"));

		builder.AddPlugins();

		using var host = builder.Build();
		var plugins = host.Services.GetRequiredService<PluginCatalogue>().Plugins;
		plugins.Select(plugin => plugin.InstanceName).Should().Equal("Greeter", "Farewell");
		plugins.Should().OnlyContain(plugin => plugin.Version == new Version(1, 0, 0, 0));
		plugins.Should().OnlyContain(plugin => Directory.Exists(plugin.Folder));
	}

	[Fact]
	public void A_plugin_can_implement_the_contract_without_the_base_class()
	{
		var builder = TestApplication.Create(("Plugins:Load:0", "Farewell"));

		var plugin = builder.AddPlugins().Plugins.Should().ContainSingle().Subject;

		plugin.Should().NotBeAssignableTo<Plugin>();
		plugin.InstanceName.Should().Be("Farewell");
	}

	[Fact]
	public void Each_plugin_uses_its_own_version_of_a_dependency()
	{
		var builder = TestApplication.Create(("Plugins:Load:0", "Greeter"), ("Plugins:Load:1", "Farewell"));

		builder.AddPlugins();

		using var host = builder.Build();
		host.Services.GetServices<IMessage>().Select(message => message.DependencyVersion.Major).Should().Equal(2, 3);
	}

	[Fact]
	public void A_plugin_can_be_compiled_in()
	{
		var builder = TestApplication.Create(("Plugins:Load:0", "Painter"), ("Plugins:Instances:Painter:Settings:Colour", "blue"));

		var catalogue = builder.AddPlugins(options => options.AddBuiltIn<BuiltInPlugin>("Painter"));

		var plugin = catalogue.Plugins.Should().ContainSingle().Which.Should().BeOfType<BuiltInPlugin>().Subject;
		plugin.Colour.Should().Be("blue");
		plugin.ApplicationName.Should().Be("Test Application");
	}

	[Fact]
	public void A_compiled_in_plugin_still_has_to_be_listed()
	{
		var builder = TestApplication.Create();

		var catalogue = builder.AddPlugins(options => options.AddBuiltIn<BuiltInPlugin>("Painter"));

		catalogue.Plugins.Should().BeEmpty();
	}
}
