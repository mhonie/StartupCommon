using System.Diagnostics;

using StartupCommon.Interfaces.Serialization;

namespace StartupCommon.Implementations.Logging;


/// <summary>Writes optional startup diagnostics to an application-owned Windows event source.</summary>
public abstract class EventViewerLogger : IndentingFormatter
{
    /// <summary>A pre-registered Windows event source.</summary>
    public string? EventSourceName { get; set; } = "Application";

    private void LogEvent(string logMessage, bool isError)
    {
        if (!OperatingSystem.IsWindows())

            return;

        try
        {
            var errorType = isError ? EventLogEntryType.Error : EventLogEntryType.Information;

            // Avoid implicit source creation by EventLog.WriteEntry.
            if (EventLog.SourceExists(EventSourceName))

                EventLog.WriteEntry
                (
                    EventSourceName, 
                    
                    logMessage,

                    errorType
                );
        }
        catch (Exception)
        {
            // Event Viewer is best effort during startup.
        }
    }

    /// <summary>Attempts to write an informational startup event.</summary>
    /// <param name="logMessage">The diagnostic message.</param>
    protected void LogInformation(string logMessage) => LogEvent(logMessage, isError: false);

    /// <summary>Attempts to write a startup error event.</summary>
    /// <param name="logMessage">The diagnostic message.</param>
    protected void LogError(string logMessage) => LogEvent(logMessage, isError: true);
}
