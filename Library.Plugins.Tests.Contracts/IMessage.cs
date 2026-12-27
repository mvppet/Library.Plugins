namespace Library.Plugins.Tests.Contracts;

/// <summary>Stands in for the contract an application shares with its plugins.</summary>
public interface IMessage
{
	string Text { get; }

	int Repeat { get; }

	/// <summary>The version of a package that both sample plugins use, each in a different version.</summary>
	Version DependencyVersion { get; }
}
