namespace AstralBreach.Gate.Cli;

/// <summary>Reads the gate's command line. Anything it does not recognise is a usage error, never ignored.</summary>
internal static class ArgumentParser
{
    public static GateRequest Parse(IReadOnlyList<string> arguments)
    {
        ArgumentNullException.ThrowIfNull(arguments);
        return arguments switch
        {
            [] => new ChangeRunRequest(),
            ["--full"] => new FullRunRequest(),
            ["--list"] => new ListRequest(),
            ["--explain", string path] => new ExplainRequest(path),
            ["--explain"] => new UsageError("--explain needs a path."),
            ["ab"] => new AbRequest(),
            ["-h" or "--help"] => new HelpRequest(),
            _ => new UsageError($"Unknown arguments: {string.Join(' ', arguments)}"),
        };
    }
}
