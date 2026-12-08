using CSharpFunctionalExtensions;

using StartupCommon.Interfaces.ErrorTypes;

namespace StartupCommon.Interfaces.Arguments;

/// <summary>
/// Parses command-line arguments into a typed result.
/// </summary>
/// <typeparam name="TArguments">The mapped arguments type.</typeparam>
public interface IArgsParser<TArguments>
{
    /// <summary>
    /// Returns the mapped arguments or an argument error.
    /// </summary>
    Result<TArguments, ArgumentError> Parse(string[] commandLineArgs);
}
