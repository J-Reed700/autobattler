using Godot;

namespace AstralBreach.Client.Diagnostics.Goldens.CombatLog;

/// <summary>
/// The pointer's clicks on the log: on its filter buttons, on its title, which lets the click through, and on its
/// text. Each click moves onto its target a frame before the press and leaves it as the release is written, long
/// before a button's tooltip would show.
/// </summary>
internal sealed class CombatLogClicks
{
    private readonly CombatLogStage _stage;

    public CombatLogClicks(CombatLogStage stage)
    {
        _stage = stage;
    }

    /// <summary>A click on the filter button reading <paramref name="text"/>.</summary>
    public IEnumerable<GoldenCue> Filter(string text, string when) =>
        At(() => _stage.CentreOfButton(text), $"{text} clicked {when}");

    /// <summary>A click on the log's title.</summary>
    public IEnumerable<GoldenCue> Title() => At(() => _stage.CentreOfTitle, "the title clicked");

    /// <summary>A click on the log's text.</summary>
    public IEnumerable<GoldenCue> Text() => At(() => _stage.Text.GetGlobalRect().GetCenter(), "the text clicked");

    private IEnumerable<GoldenCue> At(Func<Vector2> point, string label)
    {
        _stage.Pointer.MoveTo(point());
        yield return GoldenCue.Wait(1);
        foreach (GoldenCue cue in _stage.Pointer.Click(label))
        {
            yield return cue;
        }

        _stage.Pointer.MoveTo(_stage.Away);
        yield return GoldenCue.Checkpoint($"{label}: released, the pointer gone");
    }
}
