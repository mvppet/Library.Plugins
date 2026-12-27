namespace Library.Plugins;

/// <summary>
/// What an application knows about a plugin. Most plugins should derive from <see cref="Plugin"/>, which implements
/// this. Implement it directly only when the plugin needs a different base class.
/// </summary>
/// <remarks>
/// Either way, a plugin has one public constructor that takes only a <see cref="PluginBuilderContext"/>, and registers
/// everything it provides there.
/// </remarks>
public interface IPlugin
{
	/// <summary>
	/// Identifies this instance while the application is running. It is new every time the application starts, so don't
	/// store it.
	/// </summary>
	/// <remarks>Comes from <see cref="PluginBuilderContext.Id"/>.</remarks>
	Guid Id { get; }

	/// <summary>
	/// The name the application's settings give this instance, or the plugin's folder name if it is only used once.
	/// </summary>
	/// <remarks>Comes from <see cref="PluginBuilderContext.InstanceName"/>.</remarks>
	string InstanceName { get; }

	Version Version { get; }

	/// <summary>Where the plugin's own files are. A plugin that is compiled in may not have this folder.</summary>
	string Folder { get; }
}
