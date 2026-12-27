using Library.Plugins.Tests.Contracts;

using Microsoft.Extensions.DependencyInjection;

namespace Library.Plugins.Tests;

public sealed class PluginSettingsTests
{
	private static readonly (string, string) LoadGreeter = ("Plugins:Load:0", "Greeter");

	[Fact]
	public void A_plugin_has_settings_of_its_own()
	{
		var message = MessageFrom("Production", [], LoadGreeter);

		Assert.Equal("Hello from the plugin's file", message.Text);
		Assert.Equal(1, message.Repeat);
	}

	[Fact]
	public void The_applications_settings_win_one_value_at_a_time()
	{
		var message = MessageFrom("Production", [], LoadGreeter, ("Plugins:Settings:Greeter:Repeat", "3"));

		Assert.Equal("Hello from the plugin's file", message.Text);
		Assert.Equal(3, message.Repeat);
	}

	[Fact]
	public void The_command_line_wins_over_both()
	{
		var message = MessageFrom(
			"Production",
			["--Plugins:Settings:Greeter:Repeat=9"],
			LoadGreeter,
			("Plugins:Settings:Greeter:Repeat", "3"));

		Assert.Equal(9, message.Repeat);
	}

	[Fact]
	public void A_plugin_can_have_settings_for_one_environment()
	{
		Assert.Equal(5, MessageFrom("Staging", [], LoadGreeter).Repeat);
		Assert.Equal(3, MessageFrom("Staging", [], LoadGreeter, ("Plugins:Settings:Greeter:Repeat", "3")).Repeat);
	}

	[Fact]
	public void A_plugins_file_cannot_change_the_applications_settings()
	{
		var builder = TestApplication.Create(LoadGreeter);

		builder.AddPlugins();

		Assert.Null(builder.Configuration["Text"]);
	}

	private static IMessage MessageFrom(string environment, string[] args, params (string, string)[] settings)
	{
		var builder = TestApplication.Create(environment, args, settings);
		builder.AddPlugins();
		return builder.Build().Services.GetRequiredService<IMessage>();
	}
}
