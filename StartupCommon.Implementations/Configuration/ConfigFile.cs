using StartupCommon.Interfaces.Configuration;

namespace StartupCommon.Implementations.Configuration;


/// <inheritdoc cref="IConfigFile"/>
/// <param name="environmentName">The filename segment in appsettings.{environmentName}.json.</param>
public class ConfigFile(string environmentName) : IConfigFile
{
    private const string fileNamePrefix = "appsettings";

    private const string fileExtension = "json";

    /// <inheritdoc/>
    public string Directory => AppDomain.CurrentDomain.BaseDirectory;

    /// <inheritdoc/>
    public string DefaultFileName => $"{fileNamePrefix}.{fileExtension}";

    /// <inheritdoc/>
    public string FileName => $"{fileNamePrefix}.{environmentName}.{fileExtension}";
}
