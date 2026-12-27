using Microsoft.Extensions.Logging;

namespace Library.Plugins;

/// <summary>
/// One plugin instance's logger. The application has no logging until it is built, so messages are held until
/// <see cref="Connect"/> is called, and go straight to the application's log after that.
/// </summary>
internal sealed class PluginLogger(string instanceName) : ILogger
{
	private readonly Lock _lock = new();
	private readonly List<Action<ILogger>> _held = [];
	private volatile ILogger? _target;

	public void Connect(ILoggerFactory loggerFactory)
	{
		var target = loggerFactory.CreateLogger($"Plugins.{instanceName}");

		lock (_lock)
		{
			foreach (var write in _held)
			{
				write(target);
			}

			_held.Clear();
			_target = target;
		}
	}

	public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter)
	{
		if (_target is null)
		{
			lock (_lock)
			{
				// It may have been connected while this was waiting.
				if (_target is null)
				{
					// Worded now, because what it describes may have changed by the time it is written.
					var message = formatter(state, exception);
					_held.Add(target => target.Log(logLevel, eventId, state, exception, (_, _) => message));
					return;
				}
			}
		}

		_target.Log(logLevel, eventId, state, exception, formatter);
	}

	/// <summary>Always true while messages are held. The application's own levels are applied when they are written.</summary>
	public bool IsEnabled(LogLevel logLevel)
		=> _target?.IsEnabled(logLevel) ?? true;

	public IDisposable? BeginScope<TState>(TState state)
		where TState : notnull
		=> _target?.BeginScope(state);
}
