using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Library.Plugins;

/// <summary>
/// The usual base of a plugin. A plugin has one public constructor that takes a <see cref="PluginBuilderContext"/>,
/// and registers everything it provides there, before the application is built.
/// </summary>
public abstract class Plugin(PluginBuilderContext context) : IPlugin
{
	private readonly PluginBuilderContext _context = context ?? throw new ArgumentNullException(nameof(context));

	/// <inheritdoc />
	public Guid Id => _context.Id;

	/// <inheritdoc />
	public string InstanceName => _context.InstanceName;

	/// <inheritdoc />
	public Version Version => GetType().Assembly.GetName().Version ?? new Version();

	/// <inheritdoc />
	public string Folder => _context.Folder;

	/// <summary>The application being built.</summary>
	protected IHostApplicationBuilder Builder => _context.Builder;

	protected IServiceCollection Services => _context.Builder.Services;

	/// <summary>This instance's settings: the plugin's defaults with the application's overrides applied.</summary>
	protected IConfigurationSection Settings => _context.Settings;

	/// <summary>
	/// This instance's logger, under the name Plugins.{InstanceName}. What it is given before the application starts is
	/// held, and written when it does.
	/// </summary>
	protected ILogger Logger => _context.Logger;
}
