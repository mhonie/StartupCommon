using CSharpFunctionalExtensions;
using Microsoft.Extensions.Configuration;

using StartupCommon.Interfaces.ErrorTypes;

namespace StartupCommon.Interfaces.Configuration;


/// <summary>
/// Builds and caches configuration from the required base and environment-specific JSON files.
/// </summary>
public interface IConfigLoader
{
    /// <summary>Loads the files in order so environment-specific keys override base keys.</summary>
    Result<IConfiguration, ConfigError> Load();
}
