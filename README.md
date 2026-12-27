# Library.Plugins

A small library for building .NET applications out of plugins. The application is only a runner: it reads which plugins
to load, and each plugin adds its own services to it.

It works with anything built on `IHostApplicationBuilder`, such as `Host.CreateApplicationBuilder` and
`WebApplication.CreateBuilder`. It needs .NET 10.

## Writing a plugin

Derive from `Plugin` and take the builder context in the constructor. Register everything there.

```csharp
public sealed class LightingPlugin : Plugin
{
	public LightingPlugin(PluginBuilderContext context)
		: base(context)
	{
		Services.Configure<LightingSettings>(Settings);
		Services.AddHostedService<LightingWorker>();
	}
}
```

| Member | What it is |
|---|---|
| `Services` | The application's services |
| `Settings` | This plugin's settings, with the application's overrides applied |
| `Builder` | The whole application builder: configuration, environment, logging |
| `Id`, `Version`, `Folder` | The plugin's name, version and folder |

An assembly holds exactly one public plugin class. In its project, leave out what the application already has:

```xml
<ItemGroup>
	<ProjectReference Include="..\..\Library.Plugins\Library.Plugins\Library.Plugins.csproj" Private="false" ExcludeAssets="runtime" />
	<None Update="appsettings*.json" CopyToOutputDirectory="PreserveNewest" />
</ItemGroup>
```

Do the same for any project of shared contracts. Forgetting only costs disk space.

## Running plugins

```csharp
var builder = Host.CreateApplicationBuilder(args);
builder.AddPlugins();
await builder.Build().RunAsync();
```

List the plugins in the application's `appsettings.json`:

```json
{
	"Plugins": {
		"Load": [ "Lighting" ],
		"Settings": {
			"Lighting": { "HoldSeconds": 90 }
		}
	}
}
```

- Plugins load in the order listed. One that is in the folder but not listed is not loaded.
- `Plugins:Folder` changes where they are found. The default is `plugins`, beside the application.
- If any plugin can't be loaded, `AddPlugins` throws a `PluginException` that lists every problem.
- `PluginCatalogue` is available as a service, and says what is running.

To ship plugins with the application, add this to the end of its project. Building and publishing then put each plugin
in `plugins/{Id}`:

```xml
<ItemGroup>
	<Plugin Include="..\My.Lighting\My.Lighting.csproj" Id="Lighting" />
</ItemGroup>
<Import Project="..\..\Library.Plugins\Library.Plugins\Plugins.targets" />
```

A plugin can also be compiled in, for tests or for a platform that can't load code from disk. It still has to be listed:

```csharp
builder.AddPlugins(options => options.AddBuiltIn<LightingPlugin>("Lighting"));
```

## Settings

A plugin's own `appsettings.json` holds its defaults, written as if it were the only application:

```json
{ "HoldSeconds": 60 }
```

Later entries win, one value at a time:

1. the plugin's `appsettings.json`
2. the plugin's `appsettings.{Environment}.json`
3. everything the application has at `Plugins:Settings:{Id}`, in its usual order: `appsettings.json`, environment
   variables (`Plugins__Settings__Lighting__HoldSeconds`), command line

A plugin's file can only set that plugin's own settings. It is read once, at start-up. As everywhere in .NET, lists are
merged by position, so an override with fewer items keeps the rest of the original list.

## Dependencies

Each plugin has its own dependencies, so two can use different versions of the same package. Where the application
already has an assembly that is new enough, the plugin uses the application's copy, so that shared types match.

Plugins can't share types with each other directly. Put a shared contract in a project that the application references.

**Plugins are not sandboxed.** They run with all the application's rights, so only let administrators write to the folder.

## Using it in another project

There is no NuGet package. Clone this repository beside the other one and use a project reference, as above.
