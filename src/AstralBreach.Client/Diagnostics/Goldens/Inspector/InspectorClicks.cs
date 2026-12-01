using AstralBreach.Client.Diagnostics.Goldens.Rooms;
using AstralBreach.Client.Diagnostics.Goldens.Widgets;
using Godot;

namespace AstralBreach.Client.Diagnostics.Goldens.Inspector;

/// <summary>
/// The pointer's work on the inspector: the wheel scrolling its dossier, clicks on its keyword badges, and clicks on
/// its dossier where no badge lies. A badge below the fold is scrolled into view first, as a player scrolls to it, and checkpointed there.
/// The room pointer clicks, checking each badge is what it lands on; the widget pointer only leaves, before a badge's
/// tooltip would show.
/// </summary>
internal sealed class InspectorClicks
{
    private readonly InspectorDock _dock;
    private readonly RoomPointer _pointer;
    private readonly PointerSteps _steps;
    private readonly WidgetPointer _leaving;

    public InspectorClicks(InspectorDock dock, RoomPointer pointer, WidgetPointer leaving)
    {
        _dock = dock;
        _pointer = pointer;
        _steps = new PointerSteps(pointer);
        _leaving = leaving;
    }

    private ScrollContainer Scroll => _dock.Inspector.FindChildren("*", nameof(ScrollContainer), recursive: true, owned: false)
        .OfType<ScrollContainer>()
        .Single();

    /// <summary>A click on the first badge reading <paramref name="text"/>, scrolled into view, then the pointer leaving.</summary>
    /// <exception cref="InvalidOperationException">No badge reads <paramref name="text"/>.</exception>
    public IEnumerable<GoldenCue> Badge(string text, string state)
    {
        Button badge = _dock.Inspector.FindChildren("*", nameof(Button), recursive: true, owned: false)
            .OfType<Button>()
            .FirstOrDefault(b => b.Text == text)
            ?? throw new InvalidOperationException($"The inspector shows no badge reading '{text}' for {state}.");
        foreach (GoldenCue cue in _steps.Reveal(Scroll, badge, $"{state}: {text} scrolled into view"))
        {
            yield return cue;
        }

        // The room pointer moves onto a badge as the click is asked for, so it is asked for once the badge shows.
        foreach (GoldenCue cue in _pointer.Click(badge))
        {
            yield return cue;
        }

        _leaving.MoveTo(_dock.Away);
        yield return GoldenCue.Checkpoint($"{state}: {text} clicked, the pointer gone");
    }

    /// <summary>
    /// The pointer over the dossier's top, a click there, the wheel turned down and up over it, then the pointer
    /// leaving: none of which lands on a badge.
    /// </summary>
    public IEnumerable<GoldenCue> Dossier(string state)
    {
        Vector2 top = _dock.Inspector.GetGlobalRect().Position + new Vector2(150.0f, 6.0f);
        foreach (GoldenCue cue in _pointer.ClickAt(top))
        {
            yield return cue;
        }

        yield return GoldenCue.Checkpoint($"{state}: the dossier's top clicked");
        foreach (GoldenCue cue in _pointer.Wheel(Scroll, MouseButton.WheelDown))
        {
            yield return cue;
        }

        foreach (GoldenCue cue in _pointer.Wheel(Scroll, MouseButton.WheelUp))
        {
            yield return cue;
        }

        _leaving.MoveTo(_dock.Away);
        yield return GoldenCue.Checkpoint($"{state}: the wheel turned down and up, the pointer gone");
    }
}
