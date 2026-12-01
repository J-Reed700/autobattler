using AstralBreach.Client.Diagnostics.Goldens.Rooms;
using AstralBreach.Client.Diagnostics.Goldens.Widgets;
using AstralBreach.Client.Presentation.Glossary;
using AstralBreach.Client.Scenes.UI;
using Godot;

namespace AstralBreach.Client.Diagnostics.Goldens.GlossaryStack;

/// <summary>
/// The overlay's scenario: built hidden, then every keyword of the glossary opened alone on a closed overlay, then
/// keywords stacked past the visible limit and popped by Escape, a right click and a click on the scrim, closed all at
/// once, a related chip and a breadcrumb pill clicked, asked for with an id the glossary doesn't know and by titles and aliases, and a text of keywords written the
/// ways the glossary links them.
/// </summary>
internal sealed class GlossaryStackScenario
{
    // The points a click lands on the scrim at, away from the cards the stack draws in the middle of the window.
    private static readonly Vector2 ScrimPoint = new(24.0f, 24.0f);

    private readonly GlossaryStackOverlay _overlay;
    private readonly GlossaryRichText _text;
    private readonly RoomPointer _pointer;

    public GlossaryStackScenario(GlossaryStackOverlay overlay, GlossaryRichText text, RoomPointer pointer)
    {
        _overlay = overlay;
        _text = text;
        _pointer = pointer;
    }

    public IEnumerable<GoldenCue> Play() => WidgetCues.InTurn(Built, EachKeyword, Stacked, Popped, Followed, Unknown, Names, Linked);

    private static IEnumerable<GoldenCue> Built()
    {
        yield return GoldenCue.Checkpoint("built: the overlay hidden");
    }

    private IEnumerable<GoldenCue> EachKeyword()
    {
        foreach (GlossaryEntry entry in GlossaryCatalog.Entries)
        {
            _overlay.CloseAll();
            GlossaryRequests.Open(_overlay, entry.Id);
            foreach (GoldenCue cue in WidgetCues.Settle($"{entry.Id} opened on a closed overlay"))
            {
                yield return cue;
            }
        }
    }

    private IEnumerable<GoldenCue> Stacked()
    {
        _overlay.CloseAll();
        string[] chain = ["freeze", "plasma_burn", "rift_bleed", "shield", "armor", "thorns"];
        foreach (string id in chain)
        {
            GlossaryRequests.Open(_overlay, id);
            foreach (GoldenCue cue in WidgetCues.Settle($"{id} stacked"))
            {
                yield return cue;
            }
        }

        GlossaryRequests.Open(_overlay, "armor");
        yield return GoldenCue.Checkpoint("armor asked for again, already on the stack");
    }

    private IEnumerable<GoldenCue> Popped()
    {
        foreach (GoldenCue cue in _pointer.Key(Key.Escape))
        {
            yield return cue;
        }

        yield return GoldenCue.Checkpoint("Escape: the top card popped");
        foreach (GoldenCue cue in _pointer.ClickAt(ScrimPoint, MouseButton.Right))
        {
            yield return cue;
        }

        yield return GoldenCue.Checkpoint("a right click on the scrim: the top card popped");
        foreach (GoldenCue cue in _pointer.ClickAt(ScrimPoint))
        {
            yield return cue;
        }

        yield return GoldenCue.Checkpoint("a click on the scrim: the top card popped");
        _overlay.CloseAll();
        yield return GoldenCue.Checkpoint("closed all at once");
    }

    // A real press and release on a related chip opens its entry on top, and on a breadcrumb pill pops back to its
    // entry; the sentinel records any click that no control handled, so a control that took nothing shows.
    private IEnumerable<GoldenCue> Followed()
    {
        _overlay.CloseAll();
        GlossaryRequests.Open(_overlay, "freeze");
        foreach (GoldenCue cue in WidgetCues.Settle("freeze opened for its related chips"))
        {
            yield return cue;
        }

        GlossaryEntry freeze = GlossaryLookup.FindById("freeze")!;
        GlossaryEntry related = GlossaryLookup.FindById(freeze.RelatedIds[0])!;
        foreach (GoldenCue cue in _pointer.Click(ButtonTitled(related.Title, inBreadcrumbs: false)))
        {
            yield return cue;
        }

        foreach (GoldenCue cue in WidgetCues.Settle($"the related chip {related.Id} clicked: it opens on top"))
        {
            yield return cue;
        }

        foreach (GoldenCue cue in _pointer.Click(ButtonTitled(freeze.Title, inBreadcrumbs: true)))
        {
            yield return cue;
        }

        foreach (GoldenCue cue in WidgetCues.Settle("the freeze breadcrumb clicked: back to freeze"))
        {
            yield return cue;
        }
    }

    private Button ButtonTitled(string title, bool inBreadcrumbs)
    {
        foreach (Node node in _overlay.FindChildren("*", "Button", recursive: true, owned: false))
        {
            if (node is Button { Disabled: false } button && button.Text == title && (button.GetParent() is not HFlowContainer) == inBreadcrumbs)
            {
                return button;
            }
        }

        throw new InvalidOperationException($"No enabled button titled '{title}' {(inBreadcrumbs ? "in the breadcrumbs" : "among the related chips")}.");
    }

    private IEnumerable<GoldenCue> Unknown()
    {
        GlossaryRequests.Open(_overlay, "no_such_keyword");
        yield return GoldenCue.Checkpoint("an id the glossary doesn't know: nothing opens");
        GlossaryRequests.Open(_overlay, "freeze");
        yield return GoldenCue.Checkpoint("freeze opened after it");
    }

    private IEnumerable<GoldenCue> Names()
    {
        _overlay.CloseAll();
        foreach (string name in new[] { "Frozen", "Plasma Burn", "plasma burn", " Rift Bleed ", "Flux" })
        {
            GlossaryRequests.Open(_overlay, name);
            foreach (GoldenCue cue in WidgetCues.Settle($"'{name}' asked for by its title or alias"))
            {
                yield return cue;
            }
        }
    }

    private IEnumerable<GoldenCue> Linked()
    {
        _overlay.CloseAll();
        _text.SetGlossaryText(
            "Frozen units take Plasma Burn, Plasma-Burn and Plasma   Burn while Overloaded, with a Rift Bleed, stasis, "
            + "Taunt, crit, Armor & <Shield> and [b]stars[/b] besides, then [tail] text.");
        yield return GoldenCue.Checkpoint("a text of keywords linked");
        _text.SetGlossaryText("Armor and Shield and armor again", excludeKeywordId: "armor");
        yield return GoldenCue.Checkpoint("the same keyword left unlinked in its own entry");
    }
}
