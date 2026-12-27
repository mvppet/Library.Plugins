using FluentAssertions;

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

		message.Text.Should().Be("Hello from the plugin's file");
		message.Repeat.Should().Be(1);
	}

	[Fact]
	public void The_applications_settings_win_one_value_at_a_time()
	{
		var message = MessageFrom("Production", [], LoadGreeter, ("Plugins:Instances:Greeter:Settings:Repeat", "3"));

		message.Text.Should().Be("Hello from the plugin's file");
		message.Repeat.Should().Be(3);
	}

	[Fact]
	public void The_command_line_wins_over_both()
	{
		var message = MessageFrom(
			"Production",
			["--Plugins:Instances:Greeter:Settings:Repeat=9"],
			LoadGreeter,
			("Plugins:Instances:Greeter:Settings:Repeat", "3"));

		message.Repeat.Should().Be(9);
	}

	[Fact]
	public void A_plugin_can_have_settings_for_one_environment()
	{
		MessageFrom("Staging", [], LoadGreeter).Repeat.Should().Be(5);
		MessageFrom("Staging", [], LoadGreeter, ("Plugins:Instances:Greeter:Settings:Repeat", "3")).Repeat.Should().Be(3);
	}

	[Fact]
	public void A_plugins_file_cannot_change_the_applications_settings()
	{
		var builder = TestApplication.Create(LoadGreeter);

		builder.AddPlugins();

		builder.Configuration["Text"].Should().BeNull();
	}

	private static IMessage MessageFrom(string environment, string[] args, params (string, string)[] settings)
	{
		var builder = TestApplication.Create(environment, args, settings);
		builder.AddPlugins();
		return builder.Build().Services.GetRequiredService<IMessage>();
	}
}
