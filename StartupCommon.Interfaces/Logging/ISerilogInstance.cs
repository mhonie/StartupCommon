using CSharpFunctionalExtensions;
using Serilog;

using StartupCommon.Interfaces.ErrorTypes;

namespace StartupCommon.Interfaces.Logging;


/// <summary>
/// Builds and caches a Serilog logger per factory instance.
/// </summary>
public interface ISerilogInstance
{

    /// <summary>A pre-registered Windows event source.</summary>
    string? EventSourceName { set; }

    /// <summary>Returns the logger or an error describing why construction failed.</summary>
    Result<ILogger, LoggerError> Get();
}
