using System.Collections.Concurrent;

using Microsoft.Extensions.Logging;

namespace Library.Plugins.Tests;

/// <summary>Stands in for the application's log.</summary>
internal sealed class RecordingLoggerProvider : ILoggerProvider
{
	private readonly ConcurrentQueue<(string Category, string Message)> _entries = new();

	public IEnumerable<string> From(string category)
		=> _entries.Where(entry => entry.Category == category).Select(entry => entry.Message);

	public ILogger CreateLogger(string categoryName)
		=> new RecordingLogger(message => _entries.Enqueue((categoryName, message)));

	public void Dispose()
	{
	}
}
