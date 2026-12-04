namespace AstralBreach.Client.Diagnostics.Goldens.Widgets;

/// <summary>
/// Writes into a golden every keyword the glossary is asked to open while the scene plays, wherever the ask came
/// from. The scene is the ancestor that answers the requests, as GameApp is in play, and hands each to this.
/// </summary>
internal sealed class GlossaryOpens
{
    private readonly GoldenRecording _recording;

    public GlossaryOpens(GoldenRecording recording)
    {
        ArgumentNullException.ThrowIfNull(recording);
        _recording = recording;
    }

    /// <summary>Records that the glossary was asked to open <paramref name="keywordId"/>.</summary>
    public void Write(string keywordId) => _recording.Event($"GlossaryRequested({VariantText.Text(keywordId)})");
}
