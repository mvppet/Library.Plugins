using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Library.Plugins;

/// <summary>What a plugin is given to build itself with.</summary>
public sealed class PluginBuilderContext
{
	internal PluginBuilderContext(string instanceName, string folder, IHostApplicationBuilder builder, IConfigurationSection settings, ILogger logger)
	{
		InstanceName = instanceName;
		Folder = folder;
		Builder = builder;
		Settings = settings;
		Logger = logger;
	}

	/// <summary>
	/// Identifies this instance while the application is running. It is new every time the application starts, so don't
	/// store it.
	/// </summary>
	public Guid Id { get; } = Guid.NewGuid();

	/// <summary>
	/// The name of this instance of the plugin. Register options and services under it if the plugin can be used more
	/// than once, so that its instances don't replace each other's.
	/// </summary>
	public string InstanceName { get; }

	public string Folder { get; }

	/// <summary>The application being built: its services, whole configuration, environment and logging.</summary>
	public IHostApplicationBuilder Builder { get; }

	/// <summary>This instance's settings: the plugin's defaults with the application's overrides applied.</summary>
	public IConfigurationSection Settings { get; }

	/// <summary>
	/// This instance's logger, under the name Plugins.{InstanceName}. What it is given before the application starts is
	/// held, and written when it does.
	/// </summary>
	public ILogger Logger { get; }
}
