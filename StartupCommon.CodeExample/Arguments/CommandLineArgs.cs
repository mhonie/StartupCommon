using CommandLine;

using StartupCommon.Interfaces.Arguments;

namespace StartupCommon.CodeExample.Arguments;


internal class NamedArgs
{
    [Option("environmentVariable", Required = true, HelpText = "The environment variable for the environment name. For example `environmentName`")]
    public required string EnvironmentVariable { get; init; }

    [Option("logMessage", Required = true, HelpText = "A test message to put in the log file. For example, `this-is-a-test`")]
    public required string LogMessage { get; init; }
}

internal class PositionalArgs
{
    [Value(0, Required = true, HelpText = "The environment variable for the environment name. For example `this-is-a-test`")]
    public required string EnvironmentVariable { get; init; }

    [Value(1, Required = true, HelpText = "A test message to put in the log file. For example, `success`")]
    public required string LogMessage { get; init; }
}

public class ParsedArgs : CommandLineArgs
{
    public required string LogMessage { get; init; }
}