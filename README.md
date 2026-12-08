# StartupCommon

StartupCommon provides .NET 8 libraries for command-line parsing, environment loading, JSON configuration, and Serilog initialization. It also includes Windows Event Log and JSON formatting helpers.

| Project | Purpose |
| --- | --- |
| [StartupCommon.Interfaces](StartupCommon.Interfaces/README.md) | Startup interfaces and shared types |
| [StartupCommon.Implementations](StartupCommon.Implementations/README.md) | Default implementations and startup helpers |
| `StartupCommon.CodeExample` | Console example that registers startup services and runs a logging pipeline |
| `StartupCommon.UnitTests` | Tests for environment loading, configuration, and logging |

## Run the example

From the folder containing `StartupCommon.sln`:

```powershell
dotnet run --project .\StartupCommon.CodeExample\StartupCommon.CodeExample.csproj --no-launch-profile -- --environmentVariable environmentName --logMessage "this-is-a-test"
```

`--environmentVariable` supplies the name of the variable to read. The example's `.env` defines `environmentName=Development`, which selects the development settings file. StartupCommon loads the base JSON file first, then applies the environment-specific settings. Both JSON files are required. The startup loaders look for these files beside the application binaries. The example copies them and `.env` to its build output.

On case-sensitive file systems, use the filename casing expected by `ConfigFile`: `appsettings.json` and `appsettings.Development.json`. The example currently spells these files `appSettings*.json`. If you rename them, update the example project's copy entries as well.

## Register startup services

Use the application's parsed argument type consistently when registering the parser and the startup services. In the example, `ParsedArguments` derives from `CommandLineArgs` and adds `LogMessage`. The mapper constructs that type from the command-line options.

The following is the registration pattern from the example. `args` comes from the console entry point.

```csharp
var startupErrorTracker = new StartupErrorTracker();

var startupCallbacks = new StartupCallbacks<ParsedArguments>(args);

var startupRegistrations = new StartupRegistrations<ParsedArguments>(startupCallbacks)
{
    StartupErrorTracker = startupErrorTracker
};

var services = new ServiceCollection();

services.AddSingleton<INamedArgsMapper<NamedArguments, ParsedArguments>, NamedArgsMapper>();

services.AddSingleton<IArgsParser<ParsedArguments>, NamedArgsParser<NamedArguments, ParsedArguments>>();

startupRegistrations.AddStartupCommon(services);
```

`AddStartupCommon` registers the parsed arguments, environment services, `IConfiguration`, and the Serilog logger as singletons. The factories run when the services are resolved. Startup failures from the callbacks are recorded in `StartupErrorTracker`.

See `StartupCommon.CodeExample/Program.cs` and `StartupCommon.CodeExample/Bootstrap/MainPipelineFactory.cs` for the complete example, including startup error handling. The factory also shows the alternative positional parser registration. Install the Serilog sink packages used by your application's configuration. The example references the console and file sinks.

## Build and test

```powershell
dotnet build .\StartupCommon.sln -c Release
dotnet test .\StartupCommon.sln -c Release
```

## Pack and publish

Run these commands from the solution folder. Use the same version for both packages and publish Interfaces first because Implementations depends on it. Each package includes its own README.

```powershell
dotnet pack .\StartupCommon.Interfaces\StartupCommon.Interfaces.csproj -c Release -p:Version=1.0.8 -o .\artifacts
dotnet pack .\StartupCommon.Implementations\StartupCommon.Implementations.csproj -c Release -p:Version=1.0.8 -o .\artifacts

nuget.exe push .\artifacts\StartupCommon.Interfaces.1.0.8.nupkg -Source StartupCommon -ApiKey AZ
nuget.exe push .\artifacts\StartupCommon.Implementations.1.0.8.nupkg -Source StartupCommon -ApiKey AZ
```

`StartupCommon` is the Azure Artifacts source configured in `nuget.config`. Run the push commands with an account that has publish permissions on that feed. Azure Artifacts accepts `AZ` as the required API-key argument and uses your feed credentials for authentication.
