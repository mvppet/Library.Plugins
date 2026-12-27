namespace Library.Plugins;

/// <summary>The plugins this application is running, in the order they were loaded. Available as a service.</summary>
public sealed class PluginCatalogue
{
	internal PluginCatalogue(IReadOnlyList<IPlugin> plugins)
		=> Plugins = plugins;

	public IReadOnlyList<IPlugin> Plugins { get; }
}
