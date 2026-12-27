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
| `Settings` | This instance's settings: the plugin's defaults with the application's overrides applied |
| `Logger` | This instance's logger (see below) |
| `Builder` | The whole application builder: configuration, environment, logging |
| `InstanceName` | The name of this instance of the plugin |
| `Id` | A GUID for this instance, new every time the application starts |
| `Version`, `Folder` | The plugin's version and folder |

`Plugin` implements `IPlugin`, the contract the application sees: `Id`, `InstanceName`, `Version` and `Folder`. A plugin that needs a
different base class can implement `IPlugin` directly. It still takes only a `PluginBuilderContext` in its constructor,
which gives it the same services and settings.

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
		"Instances": {
			"Lighting": {
				"Settings": { "HoldSeconds": 90 }
			}
		}
	}
}
```

- `Load` says which plugins are used. They load in that order. One that is in the folder but not listed is not loaded.
- `Instances` is optional. It gives a plugin settings, or uses it more than once (see below).
- `Plugins:Folder` changes where they are found. The default is `plugins`, beside the application.
- If any plugin can't be loaded, `AddPlugins` throws a `PluginException` that lists every problem.
- `PluginCatalogue` is available as a service, and lists what is running as `IPlugin`.

To ship plugins with the application, add this to the end of its project. Building and publishing then put each plugin
in `plugins/{Name}`:

```xml
<ItemGroup>
	<Plugin Include="..\My.Lighting\My.Lighting.csproj" Name="Lighting" />
</ItemGroup>
<Import Project="..\..\Library.Plugins\Library.Plugins\Plugins.targets" />
```

A plugin can also be compiled in, for tests or for a platform that can't load code from disk. It still has to be listed:

```csharp
builder.AddPlugins(options => options.AddBuiltIn<LightingPlugin>("Lighting"));
```

## Using a plugin more than once

Give each use its own name, and say which plugin it is an instance of:

```json
{
	"Plugins": {
		"Load": [ "Mqtt" ],
		"Instances": {
			"House": {
				"Plugin": "Mqtt",
				"Settings": { "Host": "house.example" }
			},
			"Garage": {
				"Plugin": "Mqtt",
				"Settings": { "Host": "garage.example", "Port": 8883 }
			}
		}
	}
}
```

- Each instance starts from the plugin's own defaults, and has only its own settings on top.
- `Plugin` can be left out when the instance has the plugin's own name.
- A plugin with no instances runs once, under its own name. Once it has any, only those run.
- Instances of one plugin are created in name order, because .NET doesn't keep the order of a settings section.

The plugin has to register its options and services under `InstanceName`, or its instances replace each other's:

```csharp
public MqttPlugin(PluginBuilderContext context)
	: base(context)
{
	Services.Configure<MqttSettings>(InstanceName, Settings);
	Services.AddKeyedSingleton<IBroker>(InstanceName, (services, _) =>
		new Broker(services.GetRequiredService<IOptionsMonitor<MqttSettings>>().Get(InstanceName)));
}
```

The rest of the application asks for the one it wants by name:

```csharp
public sealed class GarageDoor([FromKeyedServices("Garage")] IBroker broker)
```

## Logging

`Logger` writes to the application's log under `Plugins.{InstanceName}`, so the log shows which instance is speaking, and
the application can set the level for each one:

```json
{ "Logging": { "LogLevel": { "Plugins": "Warning", "Plugins.Garage": "Debug" } } }
```

It can be used in the plugin's constructor. The application has no logging that early, so messages are held and written
when it starts, with that time on them. If it never starts, they are lost, but the `PluginException` still lists every
problem.

Pass `Logger` to the plugin's own services when it can be used more than once. Otherwise they can ask for `ILogger<T>` as
usual.

## Settings

A plugin's own `appsettings.json` holds its defaults, written as if it were the only application:

```json
{ "HoldSeconds": 60 }
```

Later entries win, one value at a time:

1. the plugin's `appsettings.json`
2. the plugin's `appsettings.{Environment}.json`
3. everything the application has at `Plugins:Instances:{InstanceName}:Settings`, in its usual order: `appsettings.json`,
   environment variables (`Plugins__Instances__Lighting__Settings__HoldSeconds`), command line

A plugin's files can only set that plugin's own settings. They are read once, at start-up. As everywhere in .NET, lists
are merged by position, so an override with fewer items keeps the rest of the original list.

## Dependencies

Each plugin has its own dependencies, so two can use different versions of the same package. Where the application
already has an assembly that is new enough, the plugin uses the application's copy, so that shared types match.

Plugins can't share types with each other directly. Put a shared contract in a project that the application references.

**Plugins are not sandboxed.** They run with all the application's rights, so only let administrators write to the folder.

## Using it in another project

There is no NuGet package. Clone this repository beside the other one and use a project reference, as above.
