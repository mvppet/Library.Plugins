using System.Reflection;
using System.Runtime.Loader;

namespace Library.Plugins;

/// <summary>Gives a plugin its own dependencies, apart from the ones it has in common with the application.</summary>
internal sealed class PluginLoadContext : AssemblyLoadContext
{
	private readonly AssemblyDependencyResolver _resolver;

	private PluginLoadContext(string assemblyPath)
		: base(Path.GetFileNameWithoutExtension(assemblyPath))
	{
		_resolver = new AssemblyDependencyResolver(assemblyPath);
	}

	public static Assembly Load(string assemblyPath)
	{
		return new PluginLoadContext(assemblyPath).LoadFromAssemblyPath(assemblyPath);
	}

	protected override Assembly? Load(AssemblyName assemblyName)
	{
		// The application's copy comes first. Types are only the same type if they come from the same copy, so a
		// second copy of a shared contract in the plugin's folder would otherwise stop the two understanding each other.
		try
		{
			return Default.LoadFromAssemblyName(assemblyName);
		}
		catch (Exception exception) when (exception is FileNotFoundException or FileLoadException)
		{
			// The application doesn't have it, or has an older one than the plugin needs.
			var path = _resolver.ResolveAssemblyToPath(assemblyName);
			return path is null ? null : LoadFromAssemblyPath(path);
		}
	}

	protected override IntPtr LoadUnmanagedDll(string unmanagedDllName)
	{
		var path = _resolver.ResolveUnmanagedDllToPath(unmanagedDllName);
		return path is null ? IntPtr.Zero : LoadUnmanagedDllFromPath(path);
	}
}
