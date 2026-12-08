using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;

using StartupCommon.Interfaces.ErrorTypes;
using StartupCommon.Interfaces.Serialization;

using StartupCommon.CodeExample.ErrorTypes;
using StartupCommon.CodeExample.Models;

namespace StartupCommon.CodeExample.Printing;


internal interface IPipelinePrinter
{
    void PrintInitError(InitializationError initError);

    void PrintOutputError(OutputError outputError);

    void PrintResults(OutputModel outputModel, string logMessage);
}

internal class PipelinePrinter : IndentingFormatter, IPipelinePrinter
{
    private static void PrintException(Exception? exception)
    {
        if (exception is null) return;

        Console.WriteLine(JsonConvert.SerializeObject(exception));

        Console.WriteLine();
    }

    public void PrintInitError(InitializationError initError)
    {
        var exception = initError.Exception;

        PrintException(exception);

        Console.Error.WriteLine
        (
            "Environment Config: {0}\n", ToJson(initError)
        );
    }

    public void PrintOutputError(OutputError outputError)
    {
        var exception = outputError.Exception;

        PrintException(exception);

        Console.Error.WriteLine
        (
            "Output Error: {0}\n", ToJson(outputError)
        );
    }

    public void PrintResults(OutputModel outputModel, string logMessage)
    {
        string? environmentName = outputModel.EnvironmentName;

        Console.WriteLine("Environment Name: {0}\n", environmentName);

        var configuration = outputModel.Configuration;

        var commonConfig = configuration?.GetSection(nameof(CommonConfig)).Get<CommonConfig>();

        Console.WriteLine("Common Config: {0}\n", ToJson(commonConfig));

        var envConfig = configuration?.GetSection(nameof(EnvironmentConfig)).Get<EnvironmentConfig>();

        Console.WriteLine("Environment Config: {0}\n", ToJson(envConfig));

        outputModel.Serilogger?.Information("{0}\n", logMessage);

        Console.WriteLine("everything works!!!");
    }
}