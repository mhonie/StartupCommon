using Microsoft.Extensions.Configuration;
using Serilog;

using StartupCommon.Interfaces.Configuration;
using StartupCommon.Interfaces.ErrorTypes;

namespace StartupCommon.Interfaces.Bootstrap;


/// <summary>
/// Defines startup service factories that record initialization failures.
/// </summary>
public interface IStartupCallbacks<out TArguments>
{
    /// <summary>
    /// Creates a factory that parses the command line arguments.
    /// </summary>
    Func<IServiceProvider, TArguments> ParsedArguments
    (
        StartupErrorTracker startupErrorTracker
    );

    /// <summary>
    /// Creates a factory that loads the environment file and selects the configuration file.
    /// </summary>
    Func<IServiceProvider, IConfigFile> ConfigFile
    (
        StartupErrorTracker startupErrorTracker
    );

    /// <summary>
    /// Creates a factory that loads the application configuration.
    /// </summary>
    Func<IServiceProvider, IConfiguration> Configuration
    (
        StartupErrorTracker startupErrorTracker
    );

    /// <summary>
    /// Creates a factory that obtains the Serilog logger.
    /// </summary>
    Func<IServiceProvider, ILogger> Serilogger
    (
        StartupErrorTracker startupErrorTracker
    );
}
