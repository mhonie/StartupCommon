using CSharpFunctionalExtensions;
using Destructurama;
using Microsoft.Extensions.Configuration;
using Serilog;
using Serilog.Settings.Configuration;

using StartupCommon.Interfaces.ErrorTypes;
using StartupCommon.Interfaces.Logging;

namespace StartupCommon.Implementations.Logging;


/// <inheritdoc cref="ISerilogInstance"/>
/// <param name="configuration">The host configuration containing the Serilog section.</param>
public class SerilogInstance(IConfiguration configuration) : EventViewerLogger, ISerilogInstance
{
    private ILogger? serilogger;

    private readonly ConfigurationReaderOptions SerilogConfigOptions = new()
    {
        SectionName = nameof(Serilog)
    };

    // Serialize initialization for callers sharing this instance.
    private readonly object factoryLock = new();

    private void CreatingSerilogger()
    {
        const string creatingLogger = "Creating Serilog logger...\n";

        LogInformation(creatingLogger);
    }

    private void ErrorCreatingSerilogger(LoggerError loggerError)
    {
        if (loggerError.Exception is not null)

            LogError(loggerError.Exception.ToString());

        string loggerErrorJson = ToJson(loggerError);

        var errorCreatingLogger = $"Error creating Serilog logger\n\n{loggerErrorJson}\n";

        LogError(errorCreatingLogger);
    }

    private Result<ILogger, LoggerError> Create()
    {
        try
        {
            CreatingSerilogger();

            ILogger newLogger = new LoggerConfiguration()

                .Destructure.UsingAttributes()

                .ReadFrom.Configuration(configuration, SerilogConfigOptions)

                .CreateLogger();

            return Result.Success<ILogger, LoggerError>(newLogger);
        }
        catch (Exception loggingException)
        {
            var loggerError = new LoggerError
            {
                Message = "Error creating base logger",

                Exception = loggingException
            };

            ErrorCreatingSerilogger(loggerError);

            return loggerError;
        }
    }

    /// <inheritdoc/>
    public Result<ILogger, LoggerError> Get()
    {
        if (serilogger is not null)

            return Result.Success<ILogger, LoggerError>(serilogger);

        lock (factoryLock)
        {
            if (serilogger is not null)

                return Result.Success<ILogger, LoggerError>(serilogger);

            (bool _, bool seriloggerFailure, var newLogger, var seriloggerError)

                = Create();

            if (seriloggerFailure)

                return seriloggerError;

            serilogger = newLogger;

            return Result.Success<ILogger, LoggerError>(serilogger);
        }
    }
}
