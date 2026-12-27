using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;

namespace Library.Plugins.Tests;

/// <summary>An application whose main settings are given by the test.</summary>
internal static class TestApplication
{
	public static HostApplicationBuilder Create(params (string Key, string Value)[] settings)
	{
		return Create("Production", [], settings);
	}

	public static HostApplicationBuilder Create(string environment, string[] args, params (string Key, string Value)[] settings)
	{
		var builder = Host.CreateApplicationBuilder(new HostApplicationBuilderSettings
		{
			ApplicationName = "Test Application",
			EnvironmentName = environment
		});
		builder.Configuration.AddInMemoryCollection(settings.Select(setting => KeyValuePair.Create(setting.Key, (string?)setting.Value)));
		builder.Configuration.AddCommandLine(args);
		return builder;
	}
}
