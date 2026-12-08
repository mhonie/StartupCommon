using CSharpFunctionalExtensions;

using StartupCommon.CodeExample.Arguments;
using StartupCommon.CodeExample.ErrorTypes;
using StartupCommon.CodeExample.Models;
using StartupCommon.CodeExample.Printing;

namespace StartupCommon.CodeExample.Pipelines;

public interface IMainPipeline
{
    UnitResult<PipelineError> Run();
}

internal class MainPipeline(ITestPipeline testPipeline, IPipelinePrinter startupPrinter) : IMainPipeline
{
    public required ParsedArgs ParsedArgs { get; init; }

    private static UnitResult<OutputError> CheckOutput(OutputModel outputModel)
    {
        if (outputModel.EnvironmentName is null)
        {
            var environmentError = new OutputError
            {
                Message = "Environment name should not be null"
            };

            return UnitResult.Failure(environmentError);
        }

        if (outputModel.Configuration is null)
        {
            var configurationError = new OutputError
            {
                Message = "Configuration should not be null"
            };

            return UnitResult.Failure(configurationError);
        }

        if (outputModel.Serilogger is null)
        {
            var loggerError = new OutputError
            {
                Message = "Serilog object should not be null"
            };

            return UnitResult.Failure(loggerError);
        }

        return UnitResult.Success<OutputError>();
    }

    public UnitResult<PipelineError> Run()
    {
        string environmentVariable = ParsedArgs.EnvironmentVariable;

        (_, bool initFailure, var outputModel, var initError) =

            testPipeline.Run(environmentVariable);

        if (initFailure)
        {
            startupPrinter.PrintInitError(initError);

            return new PipelineError { InitializationError = initError };
        }

        var outputResult = CheckOutput(outputModel);

        if (outputResult.IsFailure)
        {
            startupPrinter.PrintOutputError(outputResult.Error);

            return new PipelineError { OutputError = outputResult.Error };
        }

        string logMessage = ParsedArgs.LogMessage;

        startupPrinter.PrintResults(outputModel, logMessage);

        return UnitResult.Success<PipelineError>();
    }
}