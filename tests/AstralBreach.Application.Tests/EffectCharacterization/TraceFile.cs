namespace AstralBreach.Application.Tests.EffectCharacterization;

/// <summary>
/// The full text of the runs behind the golden lines, written when <c>ASTRAL_EFFECT_TRACE_FILE</c> names a file.
/// With <c>ASTRAL_EFFECT_TRACE_FILTER</c> set, only the runs of the lines whose key starts with it are written,
/// so the trace of one line can be written at two commits and diffed.
/// </summary>
internal sealed class TraceFile : IDisposable
{
    private const string PathVariable = "ASTRAL_EFFECT_TRACE_FILE";
    private const string FilterVariable = "ASTRAL_EFFECT_TRACE_FILTER";

    private readonly TextWriter _writer;
    private readonly string _filter;

    private TraceFile(TextWriter writer, string filter)
    {
        _writer = writer;
        _filter = filter;
    }

    public static TraceFile FromEnvironment()
    {
        string? path = Environment.GetEnvironmentVariable(PathVariable);
        TextWriter writer = string.IsNullOrWhiteSpace(path) ? TextWriter.Null : new StreamWriter(path);
        return new TraceFile(writer, Environment.GetEnvironmentVariable(FilterVariable) ?? "");
    }

    /// <summary>Writes one run of the golden line with the given key, under a header naming the line and the run.</summary>
    public void Write(string key, string run, string text)
    {
        if (!key.StartsWith(_filter, StringComparison.Ordinal))
        {
            return;
        }

        _writer.WriteLine($"== {key} {run}");
        _writer.Write(text);
    }

    public void Dispose() => _writer.Dispose();
}
