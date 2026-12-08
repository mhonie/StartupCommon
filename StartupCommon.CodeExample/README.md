# StartupCommon.CodeExample

This .NET 8 console application demonstrates the StartupCommon startup flow. It registers a command-line parser, reads an environment selector, loads JSON configuration, and initializes Serilog.

## Run the example

From the folder containing `StartupCommon.sln`, run:

```powershell
dotnet run --project .\StartupCommon.CodeExample\StartupCommon.CodeExample.csproj --no-launch-profile -- --environmentVariable environmentName --logMessage "this-is-a-test"
```

| Argument | Purpose |
| --- | --- |
| `--environmentVariable` | Name of the variable to read. The supplied `.env` sets `environmentName=Development`. |
| `--logMessage` | Message passed to Serilog after startup succeeds. |

The project copies `.env` and both JSON settings files to its build output. The loader reads the base settings first and then applies the settings for the selected environment. On a case-sensitive file system, the output files must be named `appsettings.json` and `appsettings.Development.json`. If you rename the source files, match their casing in the project's copy entries.

On success, the example prints the environment name and configuration values, logs the supplied message, and exits with code `0`. A startup or pipeline failure exits with code `1`.

## Follow the code

- `Program.cs` creates the startup tracker and factory, then runs the pipeline.
- `Bootstrap/MainPipelineFactory.cs` registers the named parser, its mapper, and the shared startup services. It also shows the alternative positional parser registration.
- `Pipelines/TestPipeline.cs` reads the environment and configuration for the example output.
