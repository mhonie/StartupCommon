using Microsoft.Extensions.Configuration;
using Serilog;

namespace StartupCommon.CodeExample.Models;


public class OutputModel
{
    public required string? EnvironmentName { get; init; }

    public required IConfiguration? Configuration { get; init; }

    public required ILogger? Serilogger { get; init; }
}