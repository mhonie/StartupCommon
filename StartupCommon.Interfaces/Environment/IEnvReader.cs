using CSharpFunctionalExtensions;
using Serilog;

using StartupCommon.Interfaces.ErrorTypes;

namespace StartupCommon.Interfaces.Environment;


/// <summary>
/// Reads process environment variables, including values loaded by <see cref="IEnvLoader"/>.
/// </summary>
public interface IEnvReader
{
    /// <summary>Sets the logger used in preference to Event Viewer.</summary>
    ILogger? Serilogger { set; }

    /// <summary>Returns a nonempty value or an error for an unset variable.</summary>
    /// <param name="variableName">The environment variable name.</param>
    Result<string, EnvFileError> ReadValue(string variableName);
}
