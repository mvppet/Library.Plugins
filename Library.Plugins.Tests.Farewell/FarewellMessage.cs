using Library.Plugins.Tests.Contracts;

using Semver;

namespace Library.Plugins.Tests.Farewell;

internal sealed class FarewellMessage : IMessage
{
	public string Text => "Goodbye";

	public int Repeat => 1;

	public Version DependencyVersion => typeof(SemVersion).Assembly.GetName().Version!;
}
