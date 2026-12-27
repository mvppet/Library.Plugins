using System.Text;

using FluentAssertions;

using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Library.Plugins.Tests;

public sealed class PluginLoggingTests
{
	private readonly RecordingLoggerProvider _log = new();

	[Fact]
	public async Task What_a_plugin_logs_while_being_built_is_written_when_the_application_starts()
	{
		var (host, _) = Build();

		using (host)
		{
			_log.From("Plugins.Door").Should().BeEmpty();

			await host.StartAsync();

			_log.From("Plugins.Door").Should().Equal("Built red");
		}
	}

	[Fact]
	public async Task Each_instance_logs_under_its_own_name()
	{
		var (host, plugins) = Build();

		using (host)
		{
			await host.StartAsync();
			plugins[0].Paint("hinges");
			plugins[1].Paint("corners");

			_log.From("Plugins.Door").Should().Equal("Built red", "Painted hinges");
			_log.From("Plugins.Wall").Should().Equal("Built white", "Painted corners");
		}
	}

	[Fact]
	public async Task The_application_can_set_the_level_for_one_instance()
	{
		var (host, _) = Build(("Logging:LogLevel:Plugins.Door", "Warning"));

		using (host)
		{
			await host.StartAsync();

			_log.From("Plugins.Door").Should().BeEmpty();
			_log.From("Plugins.Wall").Should().Equal("Built white");
		}
	}

	[Fact]
	public async Task A_held_message_says_what_was_true_when_it_was_logged()
	{
		var (host, plugins) = Build();

		using (host)
		{
			var changing = new StringBuilder("before");
			plugins[0].Paint(changing);
			changing.Clear().Append("after");

			await host.StartAsync();

			_log.From("Plugins.Door").Should().Equal("Built red", "Painted before");
		}
	}

	private (IHost Host, IReadOnlyList<BuiltInPlugin> Plugins) Build(params (string, string)[] settings)
	{
		var builder = TestApplication.Create(
		[
			("Plugins:Load:0", "Painter"),
			("Plugins:Instances:Door:Plugin", "Painter"),
			("Plugins:Instances:Door:Settings:Colour", "red"),
			("Plugins:Instances:Wall:Plugin", "Painter"),
			("Plugins:Instances:Wall:Settings:Colour", "white"),
			.. settings
		]);
		builder.Logging.ClearProviders().AddProvider(_log);

		var catalogue = builder.AddPlugins(options => options.AddBuiltIn<BuiltInPlugin>("Painter"));
		return (builder.Build(), catalogue.Plugins.Cast<BuiltInPlugin>().ToList());
	}
}
