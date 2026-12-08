using CSharpFunctionalExtensions;

using StartupCommon.Interfaces.ErrorTypes;

namespace StartupCommon.Interfaces.Environment;


/// <summary>
/// File system information about the .env file.
/// </summary>
public interface IEnvFile
{
    /// <summary>Resolves the .env path without checking file existence.</summary>
    Result<string, EnvFileError> FilePath();
}
