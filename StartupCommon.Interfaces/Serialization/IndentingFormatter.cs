using Newtonsoft.Json;

namespace StartupCommon.Interfaces.Serialization;


/// <summary>
/// When an entire POCO is written out, write it out with nice indentations.
/// </summary>
public abstract class IndentingFormatter
{
    private readonly JsonSerializerSettings NullHandler = new()
    {
        NullValueHandling = NullValueHandling.Ignore
    };

    /// <summary>Serializes an object as indented JSON with null members omitted.</summary>
    /// <param name="value">The value to serialize.</param>
    protected string ToJson(object? value)
    {
        string prettyJson = JsonConvert.SerializeObject(value, Formatting.Indented, NullHandler);

        return prettyJson;
    }
}
