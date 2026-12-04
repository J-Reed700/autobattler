using System.Globalization;

namespace AstralBreach.Client.Diagnostics.Goldens;

/// <summary>
/// Writes the events a view raises into its golden, in order and where they fire, with every argument in canonical
/// text (reals at <see cref="VariantText.Decimals"/> places). A scene subscribes through the view's own public events,
/// exactly as the view's owner does, for example <c>view.HexClicked += events.Of&lt;HexCoord&gt;(nameof(view.HexClicked))</c>,
/// so recording what a view tells its owner needs nothing from the view.
/// </summary>
internal sealed class GoldenEvents
{
    private readonly GoldenRecording _recording;

    public GoldenEvents(GoldenRecording recording)
    {
        ArgumentNullException.ThrowIfNull(recording);
        _recording = recording;
    }

    public Action Of(string eventName) => () => Write(eventName);

    public Action<T> Of<T>(string eventName) => arg => Write(eventName, arg);

    public Action<T1, T2> Of<T1, T2>(string eventName) => (arg1, arg2) => Write(eventName, arg1, arg2);

    public Action<T1, T2, T3> Of<T1, T2, T3>(string eventName) =>
        (arg1, arg2, arg3) => Write(eventName, arg1, arg2, arg3);

    public Action<T1, T2, T3, T4> Of<T1, T2, T3, T4>(string eventName) =>
        (arg1, arg2, arg3, arg4) => Write(eventName, arg1, arg2, arg3, arg4);

    /// <summary>The canonical text of one event argument.</summary>
    private static string Argument(object? value) => value switch
    {
        null => "null",
        float real => VariantText.Real(real),
        double real => VariantText.Real(real),
        string text => VariantText.Text(text),
        IFormattable formattable => formattable.ToString(null, CultureInfo.InvariantCulture),
        _ => value.ToString() ?? "null",
    };

    private void Write(string eventName, params object?[] args) =>
        _recording.Event($"{eventName}({string.Join(", ", args.Select(Argument))})");
}
