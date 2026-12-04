using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Diagnostics.Goldens.Widgets;

namespace AstralBreach.Client.Diagnostics.Goldens.Hand;

/// <summary>
/// A player looking over a hand: the pointer sweeps onto each card in turn and clicks it twice, which selects it and
/// clears the selection again, then leaves the hand, with every move written as it settles.
/// </summary>
internal sealed class HandPointing
{
    private readonly HandStage _stage;

    public HandPointing(HandStage stage)
    {
        _stage = stage;
    }

    public IEnumerable<GoldenCue> EachCard(string hand, IReadOnlyList<CardSnapshot> cards)
    {
        foreach (CardSnapshot card in cards)
        {
            foreach (GoldenCue cue in Card($"{hand}: {card.DefId.Value}", card))
            {
                yield return cue;
            }
        }

        _stage.Pointer.MoveTo(_stage.AboveTheDock);
        foreach (GoldenCue cue in WidgetCues.Settle($"{hand}: the pointer left the hand"))
        {
            yield return cue;
        }
    }

    // Each label after a click says what the owner selected, read once the click has been answered.
    private IEnumerable<GoldenCue> Card(string name, CardSnapshot card) => WidgetCues.InTurn(
        () => Hovered(name, card),
        () => _stage.Pointer.Click($"{name} clicked"),
        () => WidgetCues.Settle($"{name} clicked, {SelectionNow}"),
        () => _stage.Pointer.Click($"{name} clicked again"),
        () => WidgetCues.Settle($"{name} clicked again, {SelectionNow}"));

    private string SelectionNow => _stage.Owner.Selected is { } selected ? $"{selected} selected" : "no card selected";

    private IEnumerable<GoldenCue> Hovered(string name, CardSnapshot card)
    {
        _stage.PointAt(card);
        return WidgetCues.Settle($"{name} hovered");
    }
}
