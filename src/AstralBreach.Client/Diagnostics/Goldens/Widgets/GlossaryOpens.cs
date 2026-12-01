using AstralBreach.Client.Presentation;

namespace AstralBreach.Client.Diagnostics.Goldens.Widgets;

/// <summary>
/// Writes into a golden every keyword the glossary is asked to open while the scene plays, wherever the ask came
/// from. It listens to <see cref="GlossaryHub.KeywordOpened"/> the way the glossary overlay does, and only listens.
/// </summary>
internal sealed class GlossaryOpens : IDisposable
{
    private readonly GoldenRecording _recording;

    public GlossaryOpens(GoldenRecording recording)
    {
        ArgumentNullException.ThrowIfNull(recording);
        _recording = recording;
        GlossaryHub.KeywordOpened += Write;
    }

    public void Dispose() => GlossaryHub.KeywordOpened -= Write;

    private void Write(string keywordId) => _recording.Event($"{nameof(GlossaryHub)}.{nameof(GlossaryHub.Open)}({VariantText.Text(keywordId)})");
}
