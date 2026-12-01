using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Diagnostics.Goldens.Widgets;
using AstralBreach.Client.Scenes.UI;
using Godot;

namespace AstralBreach.Client.Diagnostics.Goldens.HandCard;

/// <summary>
/// The lone card's scenario: pointed at and pressed before it has a card, then every kind of card, then hovered,
/// right-clicked, clicked, selected and released by the pointer and by its owner, with its scale and lift written as
/// they move.
/// </summary>
internal sealed class HandCardScenario
{
    // Beyond the card, up and to the left of it, where the pointer has left it.
    private static readonly Vector2 AwayOffset = new(-60.0f, -60.0f);

    private readonly CardWidget _card;
    private readonly WidgetPointer _pointer;
    private readonly HandCardKinds _kinds;

    public HandCardScenario(CardWidget card, WidgetPointer pointer, HandCardKinds kinds)
    {
        _card = card;
        _pointer = pointer;
        _kinds = kinds;
    }

    public IEnumerable<GoldenCue> Play()
    {
        yield return GoldenCue.Checkpoint("built, no card");
        foreach (GoldenCue cue in WithoutACard().Concat(EveryKind()).Concat(Handled()))
        {
            yield return cue;
        }
    }

    private Vector2 Centre => _card.GetGlobalTransform() * (_card.Size * 0.5f);

    private Vector2 Away => _card.GlobalPosition + AwayOffset;

    private IEnumerable<GoldenCue> WithoutACard()
    {
        _pointer.MoveTo(Centre);
        foreach (GoldenCue cue in WidgetCues.Settle("pointed at before it has a card").Concat(_pointer.Click("pressed before it has a card")))
        {
            yield return cue;
        }

        _pointer.MoveTo(Away);
        foreach (GoldenCue cue in WidgetCues.Settle("the pointer left"))
        {
            yield return cue;
        }
    }

    private IEnumerable<GoldenCue> EveryKind()
    {
        CardSnapshot? last = null;
        foreach ((string label, CardSnapshot card) in _kinds.All())
        {
            _card.SetCard(card, isSelected: false);
            last = card;
            yield return GoldenCue.Checkpoint(label);
        }

        // The same card again changes nothing.
        _card.SetCard(last!, isSelected: false);
        yield return GoldenCue.Checkpoint("the last card set again");
    }

    private IEnumerable<GoldenCue> Handled()
    {
        foreach (GoldenCue cue in Hovered().Concat(SelectedByOwner()).Concat(Left()))
        {
            yield return cue;
        }
    }

    // A right click selects nothing; the left click that follows selects the card.
    private IEnumerable<GoldenCue> Hovered()
    {
        _pointer.MoveTo(Centre);
        foreach (GoldenCue cue in WidgetCues.Settle("hovered")
            .Concat(_pointer.Click("right-clicked", MouseButton.Right))
            .Concat(_pointer.Click("clicked")))
        {
            yield return cue;
        }
    }

    // What an owner answering CardSelected does: it selects the card, and may set the hover it tracks itself.
    private IEnumerable<GoldenCue> SelectedByOwner()
    {
        _card.IsSelected = true;
        foreach (GoldenCue cue in WidgetCues.Settle("selected by its owner while hovered"))
        {
            yield return cue;
        }

        _card.IsSelected = true;
        yield return GoldenCue.Checkpoint("selected again, unchanged");
        _card.IsHovered = false;
        yield return GoldenCue.Checkpoint("hover cleared by its owner");
        _card.IsHovered = false;
        yield return GoldenCue.Checkpoint("hover cleared again, unchanged");
        _card.IsHovered = true;
        yield return GoldenCue.Checkpoint("hover set by its owner");
    }

    private IEnumerable<GoldenCue> Left()
    {
        _pointer.MoveTo(Away);
        foreach (GoldenCue cue in WidgetCues.Settle("the pointer left a selected card"))
        {
            yield return cue;
        }

        _card.IsSelected = false;
        foreach (GoldenCue cue in WidgetCues.Settle("deselected by its owner"))
        {
            yield return cue;
        }

        _card.SetCard(_card.Card!, isSelected: true);
        foreach (GoldenCue cue in WidgetCues.Settle("set again as selected"))
        {
            yield return cue;
        }
    }
}
