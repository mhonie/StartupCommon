using Microsoft.Extensions.DependencyInjection;

using StartupCommon.CodeExample.Arguments;
using StartupCommon.CodeExample.Pipelines;
using StartupCommon.CodeExample.Printing;

namespace StartupCommon.CodeExample.Bootstrap;


public interface IMainPipelineCallbacks
{
   Func<IServiceProvider, IMainPipeline> MainPipeline();
}

public class MainPipelineCallbacks : IMainPipelineCallbacks
{
    public Func<IServiceProvider, IMainPipeline> MainPipeline()
    {
        return serviceProvider =>
        {
            var testPipeline = serviceProvider.GetRequiredService<ITestPipeline>();

            var startupPrinter = serviceProvider.GetRequiredService<IPipelinePrinter>();

            var parsedArgs = serviceProvider.GetRequiredService<ParsedArgs>();

            var mainPipeline = new MainPipeline(testPipeline, startupPrinter)
            {
                ParsedArgs = parsedArgs
            };

            return mainPipeline;
        };
    }
}