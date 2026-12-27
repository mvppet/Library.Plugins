namespace Library.Plugins.Tests;

/// <summary>Wrong on purpose: it doesn't take the builder context.</summary>
public sealed class PluginWithoutContext : Plugin
{
	public PluginWithoutContext()
		: base(null!)
	{
	}
}
