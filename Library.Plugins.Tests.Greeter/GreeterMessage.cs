using Library.Plugins.Tests.Contracts;

using Microsoft.Extensions.Options;

using Semver;

namespace Library.Plugins.Tests.Greeter;

internal sealed class GreeterMessage(IOptions<GreeterSettings> settings) : IMessage
{
	public string Text => settings.Value.Text;

	public int Repeat => settings.Value.Repeat;

	public Version DependencyVersion => typeof(SemVersion).Assembly.GetName().Version!;
}
