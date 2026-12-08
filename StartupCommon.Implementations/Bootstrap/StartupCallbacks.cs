using CSharpFunctionalExtensions;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Serilog;

using StartupCommon.Interfaces.Arguments;
using StartupCommon.Interfaces.Bootstrap;
using StartupCommon.Interfaces.Configuration;
using StartupCommon.Interfaces.Environment;
using StartupCommon.Interfaces.ErrorTypes;
using StartupCommon.Interfaces.Logging;

using StartupCommon.Implementations.Configuration;

namespace StartupCommon.Implementations.Bootstrap;


/// <summary>
/// Provides factories for configuration and logging services during startup.
/// </summary>
/// <param name="commandLineArgs">Arguments passed in from the command line at startup.</param>
public class StartupCallbacks<TArguments>(string[] commandLineArgs) : IStartupCallbacks<TArguments>

    where TArguments : CommandLineArgs
{
    /// <inheritdoc />
    public Func<IServiceProvider, TArguments> ParsedArguments
    (
        StartupErrorTracker startupErrorTracker
    )
    {
        return serviceProvider =>
        {
            var argsParser = serviceProvider.GetRequiredService<IArgsParser<TArguments>>();

            (_, bool parsingFailure, var parsedArguments, var argsError) =

                argsParser.Parse(commandLineArgs);

            if (!parsingFailure)

                return parsedArguments;

            var initError = new InitializationError { ArgumentError = argsError };

            var startupError = new StartupError { InitializationError = initError };

            startupErrorTracker.StartupError = startupError;

            throw new Exception(argsError.Message);
        };
    }

    /// <inheritdoc />
    public Func<IServiceProvider, IConfigFile> ConfigFile
    (
        StartupErrorTracker startupErrorTracker
    )
    {
        return serviceProvider =>
        {
            var envLoader = serviceProvider.GetRequiredService<IEnvLoader>();

            var loadResult = envLoader.Load();

            if (loadResult.IsFailure)
            {
                {
                    var initError = new InitializationError { EnvFileError = loadResult.Error };

                    var startupError = new StartupError { InitializationError = initError };

                    startupErrorTracker.StartupError = startupError;

                    throw new Exception(loadResult.Error.Message);
                }
            }

            var envReader = serviceProvider.GetRequiredService<IEnvReader>();

            var parsedArgs = serviceProvider.GetRequiredService<TArguments>();

            string environmentVariable = parsedArgs.EnvironmentVariable;

            (_, bool envNameFailure, string environmentName, var envNameError)

                = envReader.ReadValue(environmentVariable);

            if (!envNameFailure)
            {
                var configFile = new ConfigFile(environmentName);

                return configFile;
            }
            {
                var initError = new InitializationError { EnvFileError = envNameError };

                var startupError = new StartupError { InitializationError = initError };

                startupErrorTracker.StartupError = startupError;

                throw new Exception(envNameError.Message);
            }
        };
    }

    /// <inheritdoc />
    public Func<IServiceProvider, IConfiguration> Configuration
    (
        StartupErrorTracker startupErrorTracker
    )
    {
        return serviceProvider =>
        {
            var configLoader = serviceProvider.GetRequiredService<IConfigLoader>();

            (_, bool configurationFailure, var configuration, var configurationError)

                = configLoader.Load();

            if (!configurationFailure) return configuration;

            var initError = new InitializationError { ConfigError = configurationError };

            var startupError = new StartupError { InitializationError = initError };

            startupErrorTracker.StartupError = startupError;

            throw new Exception(configurationError.Message);
        };
    }

    /// <inheritdoc />
    public Func<IServiceProvider, ILogger> Serilogger
    (
        StartupErrorTracker startupErrorTracker
    )
    {
        return serviceProvider =>
        {
            var serilogInstance = serviceProvider.GetRequiredService<ISerilogInstance>();

            (bool _, bool seriloggerFailure, ILogger serilogger, var seriloggerError)

                = serilogInstance.Get();

            if (!seriloggerFailure) return serilogger;

            var initError = new InitializationError { LoggerError = seriloggerError };

            var startupError = new StartupError { InitializationError = initError };

            startupErrorTracker.StartupError = startupError;

            throw new Exception(seriloggerError.Message);
        };
    }
}