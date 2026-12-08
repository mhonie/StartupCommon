using CSharpFunctionalExtensions;
using Microsoft.Extensions.Configuration;

using StartupCommon.Interfaces.Configuration;
using StartupCommon.Interfaces.Environment;
using StartupCommon.Interfaces.ErrorTypes;
using StartupCommon.Interfaces.Logging;

using StartupCommon.CodeExample.Models;

using ILogger = Serilog.ILogger;

using static CSharpFunctionalExtensions.Result;

namespace StartupCommon.CodeExample.Pipelines;


internal interface ITestPipeline
{
    Result<OutputModel, InitializationError> Run(string environmentVariable);
}

public class TestPipeline
(
    IEnvReader envReader,

    IConfigLoader configLoader,

    ISerilogInstance loggerInstance
) 
    : ITestPipeline
{
    private Result<string, EnvFileError> EnvironmentTest(string environmentVariable)
    {
         (_, bool envFileFailure, string? environmentName, var envFileError) =

            envReader.ReadValue(environmentVariable);

        if (envFileFailure)

            return envFileError;

        return environmentName;
    }

    private Result<IConfiguration, ConfigError> ConfigurationTest()
    {
        (_, bool configFailure, var configuration, var configError) = configLoader.Load();

        if (configFailure)

            return configError;

        return Success<IConfiguration, ConfigError>(configuration);
    }

    private Result<ILogger, LoggerError> LoggerTest()
    {
        (_, bool loggerFailure, var serilogger, var loggerError) = loggerInstance.Get();

        if (loggerFailure)

            return loggerError;

        return Success<ILogger, LoggerError>(serilogger);
    }

    public Result<OutputModel, InitializationError> Run(string environmentVariable)
    {
        (_, bool envTestFailure, string environmentName, var envFileError) =

            EnvironmentTest(environmentVariable);

        if (envTestFailure)

            return new InitializationError { EnvFileError = envFileError };

        (_, bool configFailure, IConfiguration configuration, var configError) =

            ConfigurationTest();

        if (configFailure)

            return new InitializationError { ConfigError = configError };

        (_, bool loggerFailure, ILogger serilogger, var loggerError) =

            LoggerTest();

        if (loggerFailure)

            return new InitializationError { LoggerError = loggerError };

        var outputModel = new OutputModel
        {
            EnvironmentName = environmentName,

            Configuration = configuration,

            Serilogger = serilogger,
        };

        return Success<OutputModel, InitializationError>(outputModel);
    }
}