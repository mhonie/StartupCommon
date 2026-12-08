# StartupCommon.Interfaces

This .NET 8 package contains the interfaces for command-line parsing, startup registration, environment loading, configuration, and logger creation. It also includes the argument and error types used by those interfaces.

Reference this package in projects that consume the contracts or provide their own implementations. The interfaces retain their existing `StartupCommon.*` namespaces.

## Pack and publish

Run from the solution folder. Use the same version when packing the companion package and publish this package first.

```powershell
dotnet pack .\StartupCommon.Interfaces\StartupCommon.Interfaces.csproj -c Release -p:Version=1.0.8 -o .\artifacts
nuget.exe push .\artifacts\StartupCommon.Interfaces.1.0.8.nupkg -Source StartupCommon -ApiKey AZ
```
