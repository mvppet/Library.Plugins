namespace Library.Plugins;

/// <summary>One or more plugins could not be loaded. The message lists every problem found.</summary>
public sealed class PluginException : Exception
{
	public PluginException(string message, Exception? innerException = null)
		: base(message, innerException)
	{
	}
}
