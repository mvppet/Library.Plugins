using Microsoft.Extensions.Logging;

namespace Library.Plugins.Tests;

public sealed class BuiltInPlugin : Plugin
{
	public BuiltInPlugin(PluginBuilderContext context)
		: base(context)
	{
		Colour = Settings["Colour"];
		ApplicationName = Builder.Environment.ApplicationName;
		Logger.LogInformation("Built {Colour}", Colour);
	}

	public string? Colour { get; }

	public string ApplicationName { get; }

	public void Paint(object what)
		=> Logger.LogInformation("Painted {What}", what);
}
