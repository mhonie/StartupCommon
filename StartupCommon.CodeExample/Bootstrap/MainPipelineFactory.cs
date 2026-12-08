using CSharpFunctionalExtensions;
using Microsoft.Extensions.DependencyInjection;

using StartupCommon.Interfaces.Arguments;
using StartupCommon.Interfaces.Bootstrap;
using StartupCommon.Interfaces.ErrorTypes;

using StartupCommon.Implementations.Arguments;

using StartupCommon.CodeExample.Arguments;
using StartupCommon.CodeExample.Pipelines;
using StartupCommon.CodeExample.Printing;

namespace StartupCommon.CodeExample.Bootstrap;


internal interface IMainPipelineFactory
{
    Result<IMainPipeline, StartupError> Create();
}

internal class MainPipelineFactory
(
    IStartupRegistrations<ParsedArgs> startupRegistrations, 
    
    IMainPipelineCallbacks mainPipelineCallbacks
) :
    IMainPipelineFactory
{
    public required StartupErrorTracker StartupErrorTracker { get; init; }

    public Result<IMainPipeline, StartupError> Create()
    {
        try
        {
            var serviceCollection = new ServiceCollection();

			serviceCollection.AddSingleton<INamedArgsMapper<NamedArgs, ParsedArgs>, NamedArgsMapper>();

            serviceCollection.AddSingleton<IArgsParser<ParsedArgs>, NamedArgsParser<NamedArgs, ParsedArgs>>();

            startupRegistrations.AddStartupCommon(serviceCollection);

            serviceCollection.AddSingleton<IPipelinePrinter, PipelinePrinter>();

            serviceCollection.AddSingleton<ITestPipeline, TestPipeline>();

            var mainPipelineFactory = mainPipelineCallbacks.MainPipeline();

            serviceCollection.AddSingleton(mainPipelineFactory);

            var serviceProvider = serviceCollection.BuildServiceProvider();

            var mainPipeline = serviceProvider.GetRequiredService<IMainPipeline>();

            return Result.Success<IMainPipeline, StartupError>(mainPipeline);
        }
        catch (Exception startupException)
        {
            var startupError = StartupErrorTracker.StartupError ?? new StartupError
            {
                InjectionError = new InjectionError
                {
                    Message = "Error building web application",

                    Exception = startupException
                }
            };

            return startupError;
        }
    }
}