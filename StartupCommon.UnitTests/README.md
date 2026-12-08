# StartupCommon.UnitTests

This .NET 8 project uses xUnit and Moq to test the StartupCommon implementations. It references `StartupCommon.Implementations` directly, so the tests run against the solution source.

## Run the tests

From the folder containing `StartupCommon.sln`, run:

```powershell
dotnet test .\StartupCommon.UnitTests\StartupCommon.UnitTests.csproj -c Release
```

To run only the configuration loader tests, use:

```powershell
dotnet test .\StartupCommon.UnitTests\StartupCommon.UnitTests.csproj -c Release --filter "FullyQualifiedName~ConfigLoaderTests"
```

In Visual Studio, open `StartupCommon.sln` and run the tests from Test Explorer.

## Coverage by area

| Test class | Area |
| --- | --- |
| `ConfigLoaderTests` | JSON configuration loading and error handling |
| `EnvLoaderTests` | Loading environment variables from a `.env` file |
| `EnvReaderTests` | Reading process environment variables |
| `SerilogInstanceTests` | Creating a Serilog logger from configuration |

The test project copies its JSON settings fixtures to the test output directory. To collect line coverage with the existing Coverlet collector, run:

```powershell
dotnet test .\StartupCommon.UnitTests\StartupCommon.UnitTests.csproj -c Release --collect "XPlat Code Coverage"
```
