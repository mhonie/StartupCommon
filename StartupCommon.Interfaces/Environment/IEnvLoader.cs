using CSharpFunctionalExtensions;

using StartupCommon.Interfaces.ErrorTypes;

namespace StartupCommon.Interfaces.Environment;


/// <summary>
/// Loads a .env file into the current process once per loader instance.
/// </summary>
public interface IEnvLoader
{
    /// <summary>Loads the file, overwriting existing process variables when keys match.</summary>
    UnitResult<EnvFileError> Load();
}
