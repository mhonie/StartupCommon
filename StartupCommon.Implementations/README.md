# StartupCommon.Implementations

This .NET 8 package provides the default StartupCommon implementations for command-line parsing, `.env` loading, JSON configuration, Serilog initialization, and dependency injection. It also provides Windows Event Log and JSON formatting helpers.

Reference this package in applications that use the default implementations. NuGet restores `StartupCommon.Interfaces` as a dependency. The public types retain their existing `StartupCommon.*` namespaces. When migrating an application from the original package, replace its `StartupCommon` package reference with `StartupCommon.Implementations` and rebuild.

The `StartupCommon.CodeExample` project in the solution shows how to register a parser and call `StartupRegistrations<TArguments>.AddStartupCommon`. Add any Serilog sink packages used by your application's configuration.

## Pack and publish

Run from the solution folder after publishing the same version of `StartupCommon.Interfaces`.

```powershell
dotnet pack .\StartupCommon.Implementations\StartupCommon.Implementations.csproj -c Release -p:Version=1.0.8 -o .\artifacts
nuget.exe push .\artifacts\StartupCommon.Implementations.1.0.8.nupkg -Source StartupCommon -ApiKey AZ
```
