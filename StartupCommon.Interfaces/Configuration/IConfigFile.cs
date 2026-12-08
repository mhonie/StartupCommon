namespace StartupCommon.Interfaces.Configuration;


/// <summary>
/// File system information about the <c>appsettings.[Environment].json</c> files
/// </summary>
public interface IConfigFile
{
    /// <summary>Gets the base directory used to resolve both files.</summary>
    string Directory { get; }

    /// <summary>Gets the base JSON filename.</summary>
    string DefaultFileName { get; }

    /// <summary>Gets the environment-specific JSON filename.</summary>
    string FileName { get; }
}
