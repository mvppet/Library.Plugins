using Library.Plugins.Tests.Contracts;

using Microsoft.Extensions.DependencyInjection;

namespace Library.Plugins.Tests.Greeter;

public sealed class GreeterPlugin : Plugin
{
	public GreeterPlugin(PluginBuilderContext context)
		: base(context)
	{
		Services.Configure<GreeterSettings>(Settings);
		Services.AddSingleton<IMessage, GreeterMessage>();
	}
}
