namespace Library.Plugins;

/// <summary>One or more plugins could not be loaded. The message lists every problem found.</summary>
public sealed class PluginException(string message, Exception? innerException = null)
	: Exception(message, innerException);
