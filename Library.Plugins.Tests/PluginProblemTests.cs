using FluentAssertions;

namespace Library.Plugins.Tests;

public sealed class PluginProblemTests
{
	[Fact]
	public void Every_problem_is_reported_at_once()
	{
		var message = ProblemWith("Missing", "Greeter", "Faulty");

		message.Should().Contain("Missing: There is no folder");
		message.Should().Contain("Faulty: The faulty plugin gave up.");
	}

	[Theory]
	[InlineData("../Greeter")]
	[InlineData("..")]
	[InlineData("a:b")]
	[InlineData("a\\b")]
	public void A_name_cannot_point_outside_the_plugin_folder(string name)
		=> ProblemWith(name).Should().Contain("not a valid plugin name");

	[Fact]
	public void The_same_plugin_cannot_be_listed_twice()
		=> ProblemWith("Greeter", "greeter").Should().Contain("greeter: It is listed more than once.");

	[Fact]
	public void A_folder_without_a_published_plugin_is_a_problem()
	{
		var folder = Directory.CreateTempSubdirectory("library-plugins-");

		try
		{
			folder.CreateSubdirectory("Empty");
			var builder = TestApplication.Create(("Plugins:Folder", folder.FullName), ("Plugins:Load:0", "Empty"));

			var act = () => builder.AddPlugins();

			act.Should().Throw<PluginException>().WithMessage("*Was the plugin published there?");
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

		var act = () => builder.AddPlugins(options => options.AddBuiltIn<PluginWithoutContext>("Odd"));

		act.Should().Throw<PluginException>().WithMessage("*needs a public constructor that takes only a PluginBuilderContext*");
	}

	private static string ProblemWith(params string[] names)
	{
		var builder = TestApplication.Create([.. names.Select((name, index) => ($"Plugins:Load:{index}", name))]);
		var act = () => builder.AddPlugins();

		return act.Should().Throw<PluginException>().Which.Message;
	}
}
