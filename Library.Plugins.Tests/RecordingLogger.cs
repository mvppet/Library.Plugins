using Microsoft.Extensions.Logging;

namespace Library.Plugins.Tests;

internal sealed class RecordingLogger(Action<string> record) : ILogger
{
	public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter)
		=> record(formatter(state, exception));

	public bool IsEnabled(LogLevel logLevel)
		=> true;

	public IDisposable? BeginScope<TState>(TState state)
		where TState : notnull
		=> null;
}
