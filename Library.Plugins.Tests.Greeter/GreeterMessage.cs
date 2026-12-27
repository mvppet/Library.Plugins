using Library.Plugins.Tests.Contracts;

using Semver;

namespace Library.Plugins.Tests.Greeter;

internal sealed class GreeterMessage(GreeterSettings settings) : IMessage
{
	public string Text => settings.Text;

	public int Repeat => settings.Repeat;

	public Version DependencyVersion => typeof(SemVersion).Assembly.GetName().Version!;
}
