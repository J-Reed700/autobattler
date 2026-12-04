using AstralBreach.Client.Presentation.Glossary;
using Godot;

namespace AstralBreach.Client.Diagnostics;

/// <summary>
/// From the act map, opens and closes the deck viewer and the glossary overlay. Both close with Esc through
/// Godot's input pipeline, the same way a player dismisses them.
/// </summary>
public sealed class OverlayStep
{
    private readonly SmokeContext _ctx;

    public OverlayStep(SmokeContext ctx)
    {
        _ctx = ctx ?? throw new ArgumentNullException(nameof(ctx));
    }

    public async Task RunAsync()
    {
        SmokeContext.Require(_ctx.Screens.Current == PrimaryScreen.ActMap, "overlays are opened from the act map");
        await ToggleDeckViewerAsync();
        await ToggleGlossaryAsync();
    }

    private async Task ToggleDeckViewerAsync()
    {
        _ctx.Step("open the deck viewer from the act map");
        _ctx.Screens.ActMap.SmokeOpenDeck();
        await _ctx.WaitUntilAsync(() => _ctx.Screens.DeckViewer.Visible, "the deck viewer to open");
        await _ctx.ReachAsync(SmokeCheckpoint.DeckViewer, "deck-viewer");

        _ctx.Step("close the deck viewer with Esc");
        SmokeContext.PressKey(Key.Escape);
        await _ctx.WaitUntilAsync(() => !_ctx.Screens.DeckViewer.Visible, "the deck viewer to close");
    }

    private async Task ToggleGlossaryAsync()
    {
        // A click on any glossary link in rich text raises this request, which the app answers.
        GlossaryEntry entry = GlossaryCatalog.Entries.Length > 0
            ? GlossaryCatalog.Entries[0]
            : throw new SmokeTestFailure("the keyword glossary has no entries to open");
        _ctx.Step($"open the glossary on '{entry.Id}'");
        GlossaryRequests.Open(_ctx.Screens.ActMap, entry.Id);
        await _ctx.WaitUntilAsync(() => _ctx.Screens.Glossary.Visible, "the glossary overlay to open");
        await _ctx.ReachAsync(SmokeCheckpoint.Glossary, "glossary");

        _ctx.Step("close the glossary with Esc");
        SmokeContext.PressKey(Key.Escape);
        await _ctx.WaitUntilAsync(() => !_ctx.Screens.Glossary.Visible, "the glossary overlay to close");
    }
}
