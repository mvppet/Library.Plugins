using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Library.Plugins;

public static class PluginHostExtensions
{
	/// <param name="builder">The application being built.</param>
	extension(IHostApplicationBuilder builder)
	{
		/// <summary>
		/// Loads the plugins listed in the application's settings, and lets each one register what it provides.
		/// Call it once, before building the application.
		/// </summary>
		/// <param name="configure">Changes the options after they have been read from the settings.</param>
		/// <exception cref="PluginException">A listed plugin could not be loaded.</exception>
		public PluginCatalogue AddPlugins(Action<PluginOptions>? configure = null)
		{
			ArgumentNullException.ThrowIfNull(builder);

			var options = new PluginOptions();
			builder.Configuration.GetSection("Plugins").Bind(options);
			configure?.Invoke(options);

			// Registered before the plugins, so that it starts before anything of theirs.
			var loggers = new List<PluginLogger>();
			builder.Services.AddHostedService(
				services => new PluginLogConnector(services.GetRequiredService<ILoggerFactory>(), loggers));

			var catalogue = new PluginCatalogue(new PluginLoader(builder, options, loggers).LoadAll());
			builder.Services.AddSingleton(catalogue);
			return catalogue;
		}
	}
}
