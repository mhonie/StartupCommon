using Destructurama.Attributed;
using Newtonsoft.Json;

namespace StartupCommon.Interfaces.ErrorTypes;


/// <summary>Provides a diagnostic message and optional cause.</summary>
public abstract class GenericError
{
    /// <summary>Gets the diagnostic message.</summary>
    public required string Message { get; init; }

    /// <summary>Gets the underlying exception, when available.</summary>
    [JsonIgnore]
    [NotLogged]
    public Exception? Exception { get; init; }
}

/// <summary>Identifies an command line arg parsing error.</summary>
public class ArgumentError : GenericError
{
    /// <summary>The command line arguments.</summary>
    public string[]? Arguments { get; init; }


    /// <summary>Tells us how to use command line arguments.</summary>
    [JsonIgnore]
    [NotLogged]
    public string? HelpText { get; init; }
}

/// <summary>Identifies a dependency registration failure.</summary>
public class InjectionError : GenericError;

/// <summary>Identifies a failure while creating the logger.</summary>
public class LoggerError : GenericError;

/// <summary>Identifies a failure resolving a file or reading an environment variable.</summary>
public class EnvFileError : GenericError
{
    /// <summary>Gets the affected environment file path, when known.</summary>
    public string? FilePath { get; init; }

    /// <summary>Gets the affected variable name, when known.</summary>
    public string? VariableName { get; init; }
}

/// <summary>Identifies a failure while loading configuration.</summary>
public class ConfigError : GenericError
{
    /// <summary>Gets the affected configuration filename, when known.</summary>
    public string? FileName { get; init; }
}
