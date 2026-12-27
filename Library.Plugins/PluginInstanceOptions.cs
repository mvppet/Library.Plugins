namespace Library.Plugins;

/// <summary>
/// One use of a plugin, from the application's "Plugins:Instances:{name}" section. That section's "Settings" are laid
/// over the plugin's own defaults, and only this instance sees them.
/// </summary>
public sealed class PluginInstanceOptions
{
	/// <summary>The plugin this is an instance of. If it isn't given, it is the one with the instance's own name.</summary>
	public string? Plugin { get; set; }
}
