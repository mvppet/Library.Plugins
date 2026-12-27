using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Configuration.Memory;
using Microsoft.Extensions.Hosting;

namespace Library.Plugins;

/// <summary>
/// Puts a plugin's own appsettings files underneath everything the application has for one instance of it, at
/// Plugins:Instances:{instanceName}:Settings. Anything the application sets there wins, whether from a file, the environment or
/// the command line.
/// </summary>
internal static class PluginSettings
{
	public static IConfigurationSection Add(IHostApplicationBuilder builder, string instanceName, string folder)
	{
		var section = $"Plugins:Instances:{instanceName}:Settings";

		if (Directory.Exists(folder))
		{
			var own = new ConfigurationBuilder()
				.SetBasePath(folder)
				.AddJsonFile("appsettings.json", optional: true)
				.AddJsonFile($"appsettings.{builder.Environment.EnvironmentName}.json", optional: true)
				.Build();

			var values = own.AsEnumerable()
				.Where(setting => setting.Value is not null)
				.Select(setting => KeyValuePair.Create($"{section}:{setting.Key}", setting.Value))
				.ToList();

			builder.Configuration.Sources.Insert(0, new MemoryConfigurationSource { InitialData = values });
		}

		return builder.Configuration.GetSection(section);
	}
}
