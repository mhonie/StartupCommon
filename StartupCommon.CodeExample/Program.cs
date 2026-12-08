using CSharpFunctionalExtensions;

using StartupCommon.Interfaces.ErrorTypes;

using StartupCommon.Implementations.Bootstrap;

using StartupCommon.CodeExample.Arguments;
using StartupCommon.CodeExample.Bootstrap;
using StartupCommon.CodeExample.Printing;


var startupErrorTracker = new StartupErrorTracker();

var startupCallbacks = new StartupCallbacks<ParsedArgs>(args);

var startupRegistrations = 
    
    new StartupRegistrations<ParsedArgs>(startupCallbacks)
    {
        StartupErrorTracker = startupErrorTracker
    };

var mainPipelineCallbacks = new MainPipelineCallbacks();

var pipelineFactory = new MainPipelineFactory
(
    startupRegistrations,

    mainPipelineCallbacks
)
{
    StartupErrorTracker = startupErrorTracker
};

(_, bool startupFailure, var mainPipeline, var startupError) = 
    
    pipelineFactory.Create();

if (startupFailure)
{
    var startupPrinter = new StartupPrinter();

    startupPrinter.Print(startupError);

    return 1;
}

var pipelineResult = mainPipeline.Run();

return pipelineResult.IsFailure ? 1 : 0;