using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace Library.Plugins;

/// <summary>
/// The base of every plugin. A plugin has one public constructor that takes a <see cref="PluginBuilderContext"/>,
/// and registers everything it provides there, before the application is built.
/// </summary>
public abstract class Plugin
{
	private readonly PluginBuilderContext _context;

	protected Plugin(PluginBuilderContext context)
	{
		ArgumentNullException.ThrowIfNull(context);
		_context = context;
	}

	/// <summary>The name the application loaded this plugin by.</summary>
	public string Id => _context.Id;

	public Version Version => GetType().Assembly.GetName().Version ?? new Version();

	/// <summary>Where the plugin's own files are. A plugin that is compiled in may not have this folder.</summary>
	public string Folder => _context.Folder;

	/// <summary>The application being built.</summary>
	protected IHostApplicationBuilder Builder => _context.Builder;

	protected IServiceCollection Services => _context.Builder.Services;

	/// <summary>The plugin's own settings, with the application's overrides already applied.</summary>
	protected IConfigurationSection Settings => _context.Settings;
}
