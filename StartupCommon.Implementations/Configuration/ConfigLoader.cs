using CSharpFunctionalExtensions;
using Microsoft.Extensions.Configuration;

using StartupCommon.Interfaces.Configuration;
using StartupCommon.Interfaces.ErrorTypes;

using StartupCommon.Implementations.Logging;

namespace StartupCommon.Implementations.Configuration;


/// <inheritdoc cref="IConfigLoader"/>
/// <param name="configFile">The configuration directory and file names.</param>
/// <param name="configBuilder">The builder to which the JSON sources are added.</param>
public class ConfigLoader(IConfigFile configFile, IConfigurationBuilder configBuilder) 
    
    : EventViewerLogger, IConfigLoader
{
    private IConfiguration? configuration;

    private bool isLoaded;

    // Serialize initialization for callers sharing this instance.
    private readonly object loadLock = new();

    private void LoadingConfiguration()
    {
        LogInformation("Loading configuration...\n");
    }

    private void ErrorLoadingConfiguration(ConfigError configError)
    {
        if (configError.Exception is not null)

            LogError(configError.Exception.ToString());

        string configErrorJson = ToJson(configError);

        var errorLoadingConfig = $"Error loading configuration\n\n{configErrorJson}\n";

        LogError(errorLoadingConfig);
    }

    /// <inheritdoc/>
    public Result<IConfiguration, ConfigError> Load()
    {
        try
        {
            LoadingConfiguration();

            if (isLoaded)

                return Result.Success<IConfiguration, ConfigError>(configuration!);

            lock (loadLock)
            {
                if (isLoaded)

                    return Result.Success<IConfiguration, ConfigError>(configuration!);

                string configFileName = configFile.FileName;

                configuration = configBuilder

                    .SetBasePath(configFile.Directory)

                    .AddJsonFile(configFile.DefaultFileName, optional: false, reloadOnChange: false)

                    .AddJsonFile(configFileName, optional: false, reloadOnChange: false)

                    .Build();

                isLoaded = true;

                return Result.Success<IConfiguration, ConfigError>(configuration!);
            }
        }
        catch (Exception loadConfigException)
        {
            var loadConfigError = new ConfigError
            {
                Message = "Error loading config files",

                FileName = configFile.FileName,

                Exception = loadConfigException
            };

            ErrorLoadingConfiguration(loadConfigError);

            return loadConfigError;
        }
    }
}
