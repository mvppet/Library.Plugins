using Library.Plugins.Tests.Contracts;

using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace Library.Plugins.Tests.Greeter;

/// <summary>Can be used more than once: everything it registers is under the instance's name.</summary>
public sealed class GreeterPlugin : Plugin
{
	public GreeterPlugin(PluginBuilderContext context)
		: base(context)
	{
		Services.Configure<GreeterSettings>(InstanceName, Settings);
		Services.AddKeyedSingleton<IMessage>(InstanceName, (services, _) =>
			new GreeterMessage(services.GetRequiredService<IOptionsMonitor<GreeterSettings>>().Get(InstanceName)));

		// Also without the name, for an application that wants every message.
		Services.AddSingleton(services => services.GetRequiredKeyedService<IMessage>(InstanceName));
	}
}
