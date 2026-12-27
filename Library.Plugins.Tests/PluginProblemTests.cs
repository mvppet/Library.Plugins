namespace Library.Plugins.Tests;

public sealed class PluginProblemTests
{
	[Fact]
	public void Every_problem_is_reported_at_once()
	{
		var message = ProblemWith("Missing", "Greeter", "Faulty");

		Assert.Contains("Could not load 2 of 3 plugins", message);
		Assert.Contains("Missing: There is no folder", message);
		Assert.Contains("Faulty: The faulty plugin gave up.", message);
	}

	[Theory]
	[InlineData("../Greeter")]
	[InlineData("..")]
	[InlineData("a:b")]
	[InlineData("a\\b")]
	public void A_name_cannot_point_outside_the_plugin_folder(string id)
	{
		Assert.Contains("not a valid plugin name", ProblemWith(id));
	}

	[Fact]
	public void The_same_plugin_cannot_be_listed_twice()
	{
		Assert.Contains("greeter: It is listed more than once.", ProblemWith("Greeter", "greeter"));
	}

	[Fact]
	public void A_folder_without_a_published_plugin_is_a_problem()
	{
		var folder = Directory.CreateTempSubdirectory("library-plugins-");

		try
		{
			folder.CreateSubdirectory("Empty");
			var builder = TestApplication.Create(("Plugins:Folder", folder.FullName), ("Plugins:Load:0", "Empty"));

			var exception = Assert.Throws<PluginException>(() => builder.AddPlugins());

			Assert.Contains("Was the plugin published there?", exception.Message);
		}
		finally
		{
			folder.Delete(recursive: true);
		}
	}

	[Fact]
	public void A_plugin_must_take_the_builder_context()
	{
		var builder = TestApplication.Create(("Plugins:Load:0", "Odd"));

		var exception = Assert.Throws<PluginException>(
			() => builder.AddPlugins(options => options.AddBuiltIn<PluginWithoutContext>("Odd")));

		Assert.Contains("needs a public constructor that takes only a PluginBuilderContext", exception.Message);
	}

	private static string ProblemWith(params string[] ids)
	{
		var builder = TestApplication.Create([.. ids.Select((id, index) => ($"Plugins:Load:{index}", id))]);
		return Assert.Throws<PluginException>(() => builder.AddPlugins()).Message;
	}
}
