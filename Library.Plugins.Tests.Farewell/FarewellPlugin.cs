using Library.Plugins.Tests.Contracts;

using Microsoft.Extensions.DependencyInjection;

namespace Library.Plugins.Tests.Farewell;

/// <summary>Implements the contract directly, without the base class.</summary>
public sealed class FarewellPlugin : IPlugin
{
	public FarewellPlugin(PluginBuilderContext context)
	{
		Id = context.Id;
		InstanceName = context.InstanceName;
		Folder = context.Folder;
		context.Builder.Services.AddSingleton<IMessage, FarewellMessage>();
	}

	public Guid Id { get; }

	public string InstanceName { get; }

	public Version Version => new(1, 0, 0, 0);

	public string Folder { get; }
}
