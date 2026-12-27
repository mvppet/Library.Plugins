using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Library.Plugins;

/// <summary>Connects the plugins' loggers to the application's log when it starts.</summary>
internal sealed class PluginLogConnector(ILoggerFactory loggerFactory, IReadOnlyList<PluginLogger> loggers) : IHostedService
{
	public Task StartAsync(CancellationToken cancellationToken)
	{
		foreach (var logger in loggers)
		{
			logger.Connect(loggerFactory);
		}

		return Task.CompletedTask;
	}

	public Task StopAsync(CancellationToken cancellationToken)
		=> Task.CompletedTask;
}
