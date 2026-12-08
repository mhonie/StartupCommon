using Destructurama.Attributed;
using System.Text.Json.Serialization;

namespace StartupCommon.Interfaces.ErrorTypes;


/// <summary>Collects errors from configuration, environment and logger initialization.</summary>
public class InitializationError
{
    /// <summary>Identifies an command line arg parsing error.</summary>
    public ArgumentError? ArgumentError { get; init; }

    /// <summary>Identifies a failure while loading configuration.</summary>
    public ConfigError? ConfigError { get; init; }

    /// <summary>Identifies a failure resolving a file or reading an environment variable.</summary>
    public EnvFileError? EnvFileError { get; init; }

    /// <summary>Identifies a failure while creating the logger.</summary>
    public LoggerError? LoggerError { get; init; }

    /// <summary>Gets the underlying exception, when available.</summary>
    [JsonIgnore]
    [NotLogged]
    public Exception? Exception
    {
        get
        {
            Exception? startupException = EnvFileError?.Exception

                    ?? ConfigError?.Exception

                    ?? LoggerError?.Exception;

            return startupException;
        }
    }
}

/// <summary>Collects initialization and dependency registration errors.</summary>
public class StartupError
{
    /// <summary>Collects errors from configuration, environment and logger initialization.</summary>
    public InitializationError? InitializationError { get; init; }

    /// <summary>Identifies a dependency registration failure.</summary>
    public InjectionError? InjectionError { get; init; }

    /// <summary>Gets the underlying exception, when available.</summary>
    [JsonIgnore]
    [NotLogged]
    public Exception? Exception
    {
        get
        {
            Exception? startupException = null;

            if (InitializationError is not null)
            
                startupException = InitializationError.Exception;

            if (InjectionError?.Exception is not null)

                startupException = InjectionError.Exception;

            return startupException;
        }
    }
}

/// <summary>Holds the current startup failure for the host.</summary>
public class StartupErrorTracker
{
    /// <summary>Collects initialization and dependency registration errors.</summary>
    public StartupError? StartupError { get; set; }
}
