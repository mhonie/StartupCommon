using Microsoft.Extensions.DependencyInjection;

namespace StartupCommon.Interfaces.Bootstrap;


/// <summary>
/// Registers the shared startup serviceCollection.
/// </summary>
/// <typeparam name="TArguments">The parsed command-line arguments type.</typeparam>
public interface IStartupRegistrations<TArguments> where TArguments : class
{
    /// <summary>
    /// Adds the environment, configuration, and logging serviceCollection.
    /// </summary>
    IServiceCollection AddStartupCommon(IServiceCollection services);
}
