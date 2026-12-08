using CSharpFunctionalExtensions;
using DotNetEnv;

using StartupCommon.Interfaces.Environment;
using StartupCommon.Interfaces.ErrorTypes;

using StartupCommon.Implementations.Logging;

namespace StartupCommon.Implementations.Environment;


/// <inheritdoc cref="IEnvLoader"/>
/// <param name="envFile">The .env file location provider.</param>
public class EnvLoader(IEnvFile envFile) : EventViewerLogger, IEnvLoader
{
    private bool isEnvLoaded;

    private readonly Result<string, EnvFileError> envFilePathResult = envFile.FilePath();

    // Serialize initialization for callers sharing this instance.
    private readonly object loadLock = new();

    private void LoadingEnvFile()
    {
        LogInformation("Loading .env file...\n");
    }

    private void ErrorLoadingEnvFile(EnvFileError envFileError)
    {
        if (envFileError.Exception is not null)

            LogError(envFileError.Exception.ToString());

        string envFileErrorJson = ToJson(envFileError);

        var errorLoadingEnvFile = $"Error loading .env file\n\n{envFileErrorJson}\n";

        LogError(errorLoadingEnvFile);
    }

    /// <inheritdoc/>
    public UnitResult<EnvFileError> Load()
    {
        try
        {
            LoadingEnvFile();

            if (isEnvLoaded)

                return UnitResult.Success<EnvFileError>();

            if (envFilePathResult.IsFailure)
            {
                var envFileError = envFilePathResult.Error;

                ErrorLoadingEnvFile(envFileError);

                return envFileError;
            }

            lock (loadLock)
            {
                if (isEnvLoaded)

                    return UnitResult.Success<EnvFileError>();

                string envFilePath = envFilePathResult.Value;
                
                if (!File.Exists(envFilePath))
                {
                    var missingEnvFileError = new EnvFileError
                    {
                        Message = "The .env file was not found",

                        FilePath = envFilePath
                    };

                    ErrorLoadingEnvFile(missingEnvFileError);

                    return missingEnvFileError;
                }

                Env.Load(envFilePath);

                isEnvLoaded = true;

                return UnitResult.Success<EnvFileError>();
            }
        }
        catch (Exception loadEnvFileException)
        {
            var loadEnvFileError = new EnvFileError
            {
                Message = "Error loading .env file",

                Exception = loadEnvFileException
            };

            ErrorLoadingEnvFile(loadEnvFileError);

            return loadEnvFileError;
        }
    }
}
