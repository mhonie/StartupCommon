using CSharpFunctionalExtensions;
using DotNetEnv;
using Serilog;

using StartupCommon.Interfaces.ErrorTypes;

using StartupCommon.Implementations.Logging;

using IEnvReader = StartupCommon.Interfaces.Environment.IEnvReader;

namespace StartupCommon.Implementations.Environment;


/// <inheritdoc cref="IEnvReader"/>
public class EnvReader : EventViewerLogger, IEnvReader
{
    /// <inheritdoc/>
    public ILogger? Serilogger { get; set; }

    private void ReadingEnvironmentVariable(string variableName)
    {
        if (Serilogger is not null)

            Serilogger.Information("Reading the value of {VariableName}...\n", variableName);

        else
            
            LogInformation($"Reading the value of {variableName}...\n");
    }

    private void ErrorReadingEnvVariable(EnvFileError envFileError)
    {
        if (Serilogger is not null)
        {
            string envFileErrorJson = ToJson(envFileError);

            Serilogger.Error
            (
                envFileError.Exception,

                "Error getting environment variable\n\n{envFileError}\n",

                envFileErrorJson
            );
        }
        else
        {
            if (envFileError.Exception is not null)

                LogError(envFileError.Exception.ToString());

            string envFileErrorJson = ToJson(envFileError);

            var errorGettingEnvVariable =

                $"Error getting environment variable\n\n{envFileErrorJson}\n";

            LogError(errorGettingEnvVariable);
        }
    }

    /// <inheritdoc/>
    public Result<string, EnvFileError> ReadValue(string variableName)
    {
        try
        {
            ReadingEnvironmentVariable(variableName);

            string? variableValue =

                System.Environment.GetEnvironmentVariable(variableName)

                ?? Env.GetString(variableName);

            if (!string.IsNullOrEmpty(variableValue))

                return variableValue;

            var envVariableError = new EnvFileError
            {
                Message = "Environment variable not set",

                VariableName = variableName
            };

            ErrorReadingEnvVariable(envVariableError);

            return envVariableError;
        }
        catch (Exception envVariableException)
        {
            var envVariableError = new EnvFileError
            {
                Message = "Error getting environment variable",

                VariableName = variableName,

                Exception = envVariableException
            };

            ErrorReadingEnvVariable(envVariableError);

            return envVariableError;
        }
    }
}
