namespace StartupCommon.Interfaces.Arguments;

/// <summary>
/// Arguments passed in from the command line at startup
/// </summary>
public class CommandLineArgs
{
    /// <summary>
    /// The environment variable associated to the environment name
    /// </summary>
    public required string EnvironmentVariable { get; init; }
}