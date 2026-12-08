using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

using StartupCommon.Interfaces.Bootstrap;
using StartupCommon.Interfaces.Configuration;
using StartupCommon.Interfaces.Environment;
using StartupCommon.Interfaces.ErrorTypes;
using StartupCommon.Interfaces.Logging;

using StartupCommon.Implementations.Configuration;
using StartupCommon.Implementations.Environment;
using StartupCommon.Implementations.Logging;

namespace StartupCommon.Implementations.Bootstrap;


/// <inheritdoc />
/// <param name="startupCallbacks">Provides the startup service factories.</param>
public class StartupRegistrations<TArguments>(IStartupCallbacks<TArguments> startupCallbacks) 
    
    : IStartupRegistrations<TArguments> where TArguments : class
{
    /// <summary>Holds the current startup failure for the host.</summary>
    public required StartupErrorTracker StartupErrorTracker { get; init; }

    /// <inheritdoc />
    public IServiceCollection AddStartupCommon(IServiceCollection serviceCollection)
    {
        var parsedArgsFactory = startupCallbacks.ParsedArguments(StartupErrorTracker);

        serviceCollection.AddSingleton(parsedArgsFactory);

        serviceCollection.AddSingleton<IEnvFile, EnvFile>();

        serviceCollection.AddSingleton<IEnvLoader, EnvLoader>();

        serviceCollection.AddSingleton<IEnvReader, EnvReader>();

        var configFileFactory = startupCallbacks.ConfigFile(StartupErrorTracker);

        serviceCollection.AddSingleton(configFileFactory);

        serviceCollection.AddSingleton<IConfigurationBuilder, ConfigurationBuilder>();

        serviceCollection.AddSingleton<IConfigLoader, ConfigLoader>();

        var configurationFactory = startupCallbacks.Configuration(StartupErrorTracker);

        serviceCollection.AddSingleton(configurationFactory);

        serviceCollection.AddSingleton<ISerilogInstance, SerilogInstance>();

        var seriloggerFactory = startupCallbacks.Serilogger(StartupErrorTracker);

        serviceCollection.AddSingleton(seriloggerFactory);

        return serviceCollection;
    }
}