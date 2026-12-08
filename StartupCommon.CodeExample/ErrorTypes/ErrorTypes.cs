using Destructurama.Attributed;
using Newtonsoft.Json;

using StartupCommon.Interfaces.ErrorTypes;

namespace StartupCommon.CodeExample.ErrorTypes;


public class OutputError : GenericError;

public class PipelineError
{
    public InitializationError? InitializationError { get; init; }

    public OutputError? OutputError { get; init; }

    [JsonIgnore]
    [NotLogged]
    public Exception? Exception
    {
        get
        {
            Exception? startupException = InitializationError?.Exception

                                          ?? OutputError?.Exception;

            return startupException;
        }
    }
}