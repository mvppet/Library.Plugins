using Library.Plugins.Tests.Contracts;

using Microsoft.Extensions.DependencyInjection;

namespace Library.Plugins.Tests.Farewell;

public sealed class FarewellPlugin : Plugin
{
	public FarewellPlugin(PluginBuilderContext context)
		: base(context)
	{
		Services.AddSingleton<IMessage, FarewellMessage>();
	}
}
