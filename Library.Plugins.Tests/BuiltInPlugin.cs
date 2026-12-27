namespace Library.Plugins.Tests;

public sealed class BuiltInPlugin : Plugin
{
	public BuiltInPlugin(PluginBuilderContext context)
		: base(context)
	{
		Colour = Settings["Colour"];
		ApplicationName = Builder.Environment.ApplicationName;
	}

	public string? Colour { get; }

	public string ApplicationName { get; }
}
