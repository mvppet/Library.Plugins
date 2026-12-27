namespace Library.Plugins;

/// <summary>Which plugins to load and from where. Read from the application's "Plugins" section.</summary>
public sealed class PluginOptions
{
	/// <summary>Holds one folder per plugin. A relative path starts from the application's own folder.</summary>
	public string Folder { get; set; } = "plugins";

	/// <summary>The plugins to load, in order. Nothing else is loaded, even if it is in the folder.</summary>
	public List<string> Load { get; set; } = [];

	/// <summary>
	/// Named instances of the plugins in <see cref="Load"/>, for using one more than once or giving it settings.
	/// A plugin that has none runs once, under its own name.
	/// </summary>
	public Dictionary<string, PluginInstanceOptions?> Instances { get; } = new(StringComparer.OrdinalIgnoreCase);

	internal Dictionary<string, Type> BuiltIn { get; } = new(StringComparer.OrdinalIgnoreCase);

	/// <summary>
	/// Offers a plugin that is compiled into the application, for tests and for platforms that can't load code from
	/// disk. It still has to be listed in <see cref="Load"/>.
	/// </summary>
	public PluginOptions AddBuiltIn<TPlugin>(string name)
		where TPlugin : class, IPlugin
	{
		BuiltIn.Add(name, typeof(TPlugin));
		return this;
	}
}
