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
		Assert.Equal("Goodbye", Assert.Single(host.Services.GetServices<IMessage>()).Text);
	}

	[Fact]
	public void With_none_listed_the_application_runs_without_plugins()
	{
		var builder = TestApplication.Create();

		builder.AddPlugins();

		using var host = builder.Build();
		Assert.Empty(host.Services.GetRequiredService<PluginCatalogue>().Plugins);
	}

	[Fact]
	public void Plugins_load_in_the_order_listed_and_the_application_can_see_them()
	{
		var builder = TestApplication.Create(("Plugins:Load:0", "Greeter"), ("Plugins:Load:1", "Farewell"));

		builder.AddPlugins();

		using var host = builder.Build();
		var plugins = host.Services.GetRequiredService<PluginCatalogue>().Plugins;
		Assert.Equal(["Greeter", "Farewell"], plugins.Select(plugin => plugin.Id));
		Assert.All(plugins, plugin => Assert.Equal(new Version(1, 0, 0, 0), plugin.Version));
		Assert.All(plugins, plugin => Assert.True(Directory.Exists(plugin.Folder)));
	}

	[Fact]
	public void Each_plugin_uses_its_own_version_of_a_dependency()
	{
		var builder = TestApplication.Create(("Plugins:Load:0", "Greeter"), ("Plugins:Load:1", "Farewell"));

		builder.AddPlugins();

		using var host = builder.Build();
		Assert.Equal([2, 3], host.Services.GetServices<IMessage>().Select(message => message.DependencyVersion.Major));
	}

	[Fact]
	public void A_plugin_can_be_compiled_in()
	{
		var builder = TestApplication.Create(("Plugins:Load:0", "Painter"), ("Plugins:Settings:Painter:Colour", "blue"));

		var catalogue = builder.AddPlugins(options => options.AddBuiltIn<BuiltInPlugin>("Painter"));

		var plugin = Assert.IsType<BuiltInPlugin>(Assert.Single(catalogue.Plugins));
		Assert.Equal("blue", plugin.Colour);
		Assert.Equal("Test Application", plugin.ApplicationName);
	}

	[Fact]
	public void A_compiled_in_plugin_still_has_to_be_listed()
	{
		var builder = TestApplication.Create();

		var catalogue = builder.AddPlugins(options => options.AddBuiltIn<BuiltInPlugin>("Painter"));

		Assert.Empty(catalogue.Plugins);
	}
}
