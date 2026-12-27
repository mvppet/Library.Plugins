using System.Reflection;
using System.Runtime.ExceptionServices;

using Microsoft.Extensions.Hosting;

namespace Library.Plugins;

internal sealed class PluginLoader(IHostApplicationBuilder builder, PluginOptions options, List<PluginLogger> loggers)
{
	// Not the working directory, which for a service is rarely where the application is.
	private readonly string _root = Path.GetFullPath(options.Folder, AppContext.BaseDirectory);

	private readonly List<IPlugin> _plugins = [];
	private readonly List<(string Name, Exception Cause)> _problems = [];

	public IReadOnlyList<IPlugin> LoadAll()
	{
		var instances = options.Instances.ToLookup(
			instance => instance.Value?.Plugin ?? instance.Key,
			instance => instance.Key,
			StringComparer.OrdinalIgnoreCase);

		var names = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		var instanceNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

		foreach (var name in options.Load)
		{
			Try(name, () =>
			{
				if (!names.Add(name))
				{
					throw new PluginException("It is listed more than once.");
				}

				var folder = FindFolder(name);
				var constructor = FindConstructor(name, folder);

				// A plugin without named instances runs once, under its own name.
				foreach (var instanceName in instances[name].DefaultIfEmpty(name))
				{
					Try(instanceName, () =>
					{
						if (!instanceNames.Add(instanceName))
						{
							throw new PluginException("Another plugin's instance already has this name.");
						}

						_plugins.Add(Create(constructor, instanceName, folder));
					});
				}
			});
		}

		foreach (var unlisted in instances.Where(plugin => !names.Contains(plugin.Key)))
		{
			foreach (var instanceName in unlisted)
			{
				_problems.Add((instanceName, new PluginException($"It uses the plugin {unlisted.Key}, which is not listed in Plugins:Load.")));
			}
		}

		if (_problems.Count > 0)
		{
			throw new PluginException(
				"Some plugins could not be loaded:"
					+ string.Concat(_problems.Select(problem => $"{Environment.NewLine}- {problem.Name}: {problem.Cause.Message}")),
				new AggregateException(_problems.Select(problem => problem.Cause)));
		}

		return _plugins;
	}

	private void Try(string name, Action load)
	{
		try
		{
			load();
		}
		catch (Exception exception)
		{
			_problems.Add((name, exception));
		}
	}

	private string FindFolder(string name)
	{
		// The name must not be able to point anywhere else.
		if (string.IsNullOrWhiteSpace(name) || name is "." or ".." || name.AsSpan().IndexOfAny("/\\:") >= 0)
		{
			throw new PluginException("This is not a valid plugin name.");
		}

		return Path.Combine(_root, name);
	}

	private ConstructorInfo FindConstructor(string name, string folder)
	{
		var type = options.BuiltIn.TryGetValue(name, out var builtIn)
			? builtIn
			: FindPluginType(LoadAssembly(folder));

		return type.GetConstructor([typeof(PluginBuilderContext)])
			?? throw new PluginException($"{type.FullName} needs a public constructor that takes only a {nameof(PluginBuilderContext)}.");
	}

	private IPlugin Create(ConstructorInfo constructor, string instanceName, string folder)
	{
		var settings = PluginSettings.Add(builder, instanceName, folder);
		var logger = new PluginLogger(instanceName);
		loggers.Add(logger);

		try
		{
			return (IPlugin)constructor.Invoke([new PluginBuilderContext(instanceName, folder, builder, settings, logger)]);
		}
		catch (TargetInvocationException exception) when (exception.InnerException is not null)
		{
			// The plugin's own error is the useful one.
			ExceptionDispatchInfo.Throw(exception.InnerException);
			throw;
		}
	}

	private static Assembly LoadAssembly(string folder)
	{
		if (!Directory.Exists(folder))
		{
			throw new PluginException($"There is no folder {folder}.");
		}

		// Publishing writes one .deps.json, named after the plugin's own assembly rather than its dependencies.
		const string Suffix = ".deps.json";
		var descriptions = Directory.GetFiles(folder, "*" + Suffix);

		if (descriptions.Length != 1)
		{
			throw new PluginException($"{folder} should have exactly one {Suffix} file, but has {descriptions.Length}. Was the plugin published there?");
		}

		return PluginLoadContext.Load(descriptions[0][..^Suffix.Length] + ".dll");
	}

	private static Type FindPluginType(Assembly assembly)
	{
		var types = assembly.GetExportedTypes()
			.Where(type => type is { IsClass: true, IsAbstract: false } && type.IsAssignableTo(typeof(IPlugin)))
			.ToList();

		return types.Count == 1
			? types[0]
			: throw new PluginException($"{assembly.GetName().Name} should have exactly one public class that implements {nameof(IPlugin)}, but has {types.Count}.");
	}
}
