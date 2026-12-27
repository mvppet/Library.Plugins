namespace Library.Plugins;

/// <summary>Which plugins to load and from where. Read from the application's "Plugins" section.</summary>
public sealed class PluginOptions
{
	/// <summary>Holds one folder per plugin. A relative path starts from the application's own folder.</summary>
	public string Folder { get; set; } = "plugins";

	/// <summary>The plugins to load, in order. Nothing else is loaded, even if it is in the folder.</summary>
	public List<string> Load { get; set; } = [];

	internal Dictionary<string, Type> BuiltIn { get; } = new(StringComparer.OrdinalIgnoreCase);

	/// <summary>
	/// Offers a plugin that is compiled into the application, for tests and for platforms that can't load code from
	/// disk. It still has to be listed in <see cref="Load"/>.
	/// </summary>
	public PluginOptions AddBuiltIn<TPlugin>(string id)
		where TPlugin : Plugin
	{
		BuiltIn.Add(id, typeof(TPlugin));
		return this;
	}
}
