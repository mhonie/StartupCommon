using StartupCommon.Interfaces.Arguments;

namespace StartupCommon.CodeExample.Arguments;


internal class NamedArgsMapper : INamedArgsMapper<NamedArgs, ParsedArgs>
{
    public ParsedArgs MapNamed(NamedArgs namedArgs)
    {
        return new ParsedArgs
        {
            EnvironmentVariable = namedArgs.EnvironmentVariable,

            LogMessage = namedArgs.LogMessage
        };
    }
}

internal class PositionalArgsMapper : IPositionalArgsMapper<PositionalArgs, ParsedArgs>
{
    public ParsedArgs MapPositional(PositionalArgs positionalArgs)
    {
        return new ParsedArgs
        {
            EnvironmentVariable = positionalArgs.EnvironmentVariable,

            LogMessage = positionalArgs.LogMessage
        };
    }
}