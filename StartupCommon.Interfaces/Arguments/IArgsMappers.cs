namespace StartupCommon.Interfaces.Arguments;


/// <summary>
/// Maps parsed named arguments to a common output type.
/// </summary>
/// <typeparam name="TNamed">The parsed named arguments type.</typeparam>
/// <typeparam name="TArguments">The mapped arguments type.</typeparam>
public interface INamedArgsMapper<in TNamed, out TArguments>
{
    /// <summary>
    /// Maps parsed named arguments to the output type.
    /// </summary>
    TArguments MapNamed(TNamed namedArguments);
}

/// <summary>
/// Maps and positional arguments to a common output type.
/// </summary>
/// <typeparam name="TPositional">The parsed positional arguments type.</typeparam>
/// <typeparam name="TArguments">The mapped arguments type.</typeparam>
public interface IPositionalArgsMapper<in TPositional, out TArguments>
{
    /// <summary>
    /// Maps parsed positional arguments to the output type.
    /// </summary>
    TArguments MapPositional(TPositional positionalArgs);
}