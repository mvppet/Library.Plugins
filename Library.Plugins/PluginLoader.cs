using System.Reflection;
using System.Runtime.ExceptionServices;

using Microsoft.Extensions.Hosting;

namespace Library.Plugins;

internal sealed class PluginLoader
{
	private readonly IHostApplicationBuilder _builder;
	private readonly PluginOptions _options;
	private readonly string _root;

	public PluginLoader(IHostApplicationBuilder builder, PluginOptions options)
	{
		_builder = builder;
		_options = options;

		// Not the working directory, which for a service is rarely where the application is.
		_root = Path.GetFullPath(options.Folder, AppContext.BaseDirectory);
	}

	public IReadOnlyList<Plugin> LoadAll()
	{
		var plugins = new List<Plugin>();
		var problems = new List<string>();
		var causes = new List<Exception>();
		var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

		foreach (var id in _options.Load)
		{
			try
			{
				if (!seen.Add(id))
				{
					throw new PluginException("It is listed more than once.");
				}

				plugins.Add(Load(id));
			}
			catch (Exception exception)
			{
				problems.Add($"{id}: {exception.Message}");
				causes.Add(exception);
			}
		}

		if (problems.Count > 0)
		{
			throw new PluginException(
				$"Could not load {problems.Count} of {_options.Load.Count} plugins:{Environment.NewLine}- "
					+ string.Join($"{Environment.NewLine}- ", problems),
				new AggregateException(causes));
		}

		return plugins;
	}

	private Plugin Load(string id)
	{
		// The name becomes a folder and a settings key, so it must not be able to point anywhere else.
		if (string.IsNullOrWhiteSpace(id) || id is "." or ".." || id.AsSpan().IndexOfAny("/\\:") >= 0)
		{
			throw new PluginException("This is not a valid plugin name.");
		}

		var folder = Path.Combine(_root, id);
		var type = _options.BuiltIn.TryGetValue(id, out var builtIn) ? builtIn : FindPluginType(LoadAssembly(folder));
		var constructor = type.GetConstructor([typeof(PluginBuilderContext)])
			?? throw new PluginException($"{type.FullName} needs a public constructor that takes only a {nameof(PluginBuilderContext)}.");

		var settings = PluginSettings.Add(_builder, id, folder);

		try
		{
			return (Plugin)constructor.Invoke([new PluginBuilderContext(id, folder, _builder, settings)]);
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
			.Where(type => type is { IsClass: true, IsAbstract: false } && type.IsSubclassOf(typeof(Plugin)))
			.ToList();

		return types.Count == 1
			? types[0]
			: throw new PluginException($"{assembly.GetName().Name} should have exactly one public class derived from {nameof(Plugin)}, but has {types.Count}.");
	}
}
