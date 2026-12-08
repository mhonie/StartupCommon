using Newtonsoft.Json;

using StartupCommon.Interfaces.ErrorTypes;
using StartupCommon.Interfaces.Serialization;

namespace StartupCommon.CodeExample.Printing;


internal class StartupPrinter : IndentingFormatter
{
    public void Print(StartupError startupError)
    {
        var exception = startupError.Exception;
        ;
        if (startupError.Exception is not null)
        {
            Console.WriteLine(JsonConvert.SerializeObject(exception));

            Console.WriteLine();
        }

        Console.WriteLine(ToJson(startupError));

        Console.WriteLine();

        var initError = startupError.InitializationError;

        if (initError?.ArgumentError == null) return;

        var argumentError = initError.ArgumentError;

        Console.WriteLine(argumentError.HelpText);
    }
}