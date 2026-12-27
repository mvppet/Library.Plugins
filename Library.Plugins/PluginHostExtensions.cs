using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace Library.Plugins;

public static class PluginHostExtensions
{
	/// <summary>
	/// Loads the plugins listed in the application's settings, and lets each one register what it provides.
	/// Call it once, before building the application.
	/// </summary>
	/// <param name="builder">The application being built.</param>
	/// <param name="configure">Changes the options after they have been read from the settings.</param>
	/// <exception cref="PluginException">A listed plugin could not be loaded.</exception>
	public static PluginCatalogue AddPlugins(this IHostApplicationBuilder builder, Action<PluginOptions>? configure = null)
	{
		ArgumentNullException.ThrowIfNull(builder);

		var options = new PluginOptions();
		builder.Configuration.GetSection("Plugins").Bind(options);
		configure?.Invoke(options);

		var catalogue = new PluginCatalogue(new PluginLoader(builder, options).LoadAll());
		builder.Services.AddSingleton(catalogue);
		return catalogue;
	}
}
