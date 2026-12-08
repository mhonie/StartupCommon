using StartupCommon.Interfaces.Arguments;

namespace StartupCommon.Implementations.Arguments;

/// <summary>
/// Parses named command-line arguments.
/// </summary>
public class NamedArgsParser<TNamed, TArguments>
(
    INamedArgsMapper<TNamed, TArguments> namedArgsMapper
)
    : ArgsParserBase<TNamed, TArguments>("HELP TEXT FOR NAMED ARGUMENTS")
{
    /// <inheritdoc />
    protected override TArguments Map(TNamed arguments)
    {
        return namedArgsMapper.MapNamed(arguments);
    }
}

/// <summary>
/// Parses positional command-line arguments.
/// </summary>
public class PositionalArgsParser<TPositional, TArguments>
(
    IPositionalArgsMapper<TPositional, TArguments> positionalArgsMapper
)
    : ArgsParserBase<TPositional, TArguments>("HELP TEXT FOR POSITIONAL ARGUMENTS")
{
    /// <inheritdoc />
    protected override TArguments Map(TPositional arguments)
    {
        return positionalArgsMapper.MapPositional(arguments);
    }
}