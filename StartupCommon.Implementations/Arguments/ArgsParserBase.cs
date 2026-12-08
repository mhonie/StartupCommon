using CommandLine;
using CommandLine.Text;
using CSharpFunctionalExtensions;

using StartupCommon.Interfaces.Arguments;
using StartupCommon.Interfaces.ErrorTypes;

namespace StartupCommon.Implementations.Arguments;

/// <summary>
/// Parses one argument format and returns mapped arguments or an error.
/// </summary>
/// <typeparam name="TInput">The argument type read by the parser.</typeparam>
/// <typeparam name="TArguments">The mapped arguments type.</typeparam>
/// <param name="helpHeading">The heading for the format's help text.</param>
public abstract class ArgsParserBase<TInput, TArguments>(string helpHeading) : IArgsParser<TArguments>
{
    private ArgumentError BuildArgumentError
    (
        ParserResult<TInput> parserResult,

        string[] commandLineArgs
    )
    {
        try
        {
            var helpText = HelpText.AutoBuild(parserResult, helpTextBuilder =>
            {
                helpTextBuilder.AdditionalNewLineAfterOption = false;

                return helpTextBuilder;
            });

            return new ArgumentError
            {
                Message = "Failed to parse command line arguments",

                Arguments = commandLineArgs,

                HelpText = $"{helpHeading}\n\n{helpText}\n"
            };
        }
        catch (Exception helpTextException)
        {
            return new ArgumentError
            {
                Message = "Failed to generate arguments help text",

                Arguments = commandLineArgs,

                Exception = helpTextException
            };
        }
    }

    /// <summary>
    /// Maps the parsed input to the output type.
    /// </summary>
    protected abstract TArguments Map(TInput arguments);

    /// <inheritdoc />
    public Result<TArguments, ArgumentError> Parse(string[] commandLineArgs)
    {
        try
        {
            var parser = new Parser(parserSettings => { parserSettings.HelpWriter = null; });

            var parserResult = parser.ParseArguments<TInput>(commandLineArgs);

            if (parserResult is Parsed<TInput> parsedArguments)

                return Map(parsedArguments.Value);

            return BuildArgumentError(parserResult, commandLineArgs);
        }
        catch (Exception argumentException)
        {
            return new ArgumentError
            {
                Message = "Failed to parse command line arguments",

                Arguments = commandLineArgs,

                Exception = argumentException
            };
        }
    }
}