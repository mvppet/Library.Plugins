namespace Library.Plugins.Tests.Faulty;

public sealed class FaultyPlugin : Plugin
{
	public FaultyPlugin(PluginBuilderContext context)
		: base(context)
	{
		throw new InvalidOperationException("The faulty plugin gave up.");
	}
}
