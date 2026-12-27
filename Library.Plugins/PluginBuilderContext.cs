using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;

namespace Library.Plugins;

/// <summary>What a plugin is given to build itself with.</summary>
public sealed class PluginBuilderContext
{
	internal PluginBuilderContext(string id, string folder, IHostApplicationBuilder builder, IConfigurationSection settings)
	{
		Id = id;
		Folder = folder;
		Builder = builder;
		Settings = settings;
	}

	public string Id { get; }

	public string Folder { get; }

	/// <summary>The application being built: its services, whole configuration, environment and logging.</summary>
	public IHostApplicationBuilder Builder { get; }

	/// <summary>The plugin's own settings, with the application's overrides already applied.</summary>
	public IConfigurationSection Settings { get; }
}
