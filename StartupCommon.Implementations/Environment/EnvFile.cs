using CSharpFunctionalExtensions;

using StartupCommon.Interfaces.Environment;
using StartupCommon.Interfaces.ErrorTypes;

using Path = System.IO.Path;

namespace StartupCommon.Implementations.Environment;



/// <inheritdoc cref="IEnvFile"/>
public class EnvFile : IEnvFile
{
    private const string envFileName = ".env";

    /// <inheritdoc/>
    public Result<string, EnvFileError> FilePath()
    {
        try
        {
            string envDirectory = AppDomain.CurrentDomain.BaseDirectory;

            string envFilePath = Path.Combine(envDirectory, envFileName);

            return envFilePath;
        }
        catch (Exception envFilePathException)
        {
            var envFilePathError = new EnvFileError
            {
                Message = $"Error determining file path for {envFileName}",

                Exception = envFilePathException
            };

            return envFilePathError;
        }
    }
}
