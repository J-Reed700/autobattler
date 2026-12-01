using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Diagnostics.Goldens.Widgets;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Diagnostics.Goldens.Hand;

/// <summary>
/// What a hand does at its edges: a selection naming a card it doesn't hold, which BattleScreen never asks for but
/// the hand accepts, the pointer onto a card its owner selected, and a click inside the hand's rect beside every
/// card, which the hand lets through to the dock.
/// </summary>
internal sealed class HandEdges
{
    // The card the owner selects before the pointer comes onto it.
    private const int Chosen = 2;

    // No battle deals this many cards, so no hand holds this one.
    private static readonly CardInstanceId NotHeld = new(999);

    private readonly HandStage _stage;
    private readonly IReadOnlyList<CardSnapshot> _cards;

    public HandEdges(HandStage stage, IReadOnlyList<CardSnapshot> cards)
    {
        _stage = stage;
        _cards = cards;
    }

    public IEnumerable<GoldenCue> Play() => WidgetCues.InTurn(
        () => Selected(NotHeld, $"{NotHeld} selected, which the hand doesn't hold"),
        () => Selected(null, "the selection cleared"),
        () => Selected(_cards[Chosen].InstanceId, $"{_cards[Chosen].DefId.Value} selected by the owner"),
        PointedAtTheSelection,
        () => Away("the pointer left the selected card"),
        () => Selected(null, "the selection cleared again"),
        BesideTheCards,
        () => _stage.Pointer.Click("clicked beside the cards"),
        () => Away("the pointer left the hand"));

    private IEnumerable<GoldenCue> Selected(CardInstanceId? selected, string label)
    {
        _stage.Owner.Show(_cards, selected);
        return WidgetCues.Settle(label);
    }

    private IEnumerable<GoldenCue> PointedAtTheSelection()
    {
        _stage.PointAt(_cards[Chosen]);
        return WidgetCues.Settle("the pointer onto the selected card");
    }

    private IEnumerable<GoldenCue> BesideTheCards()
    {
        _stage.Pointer.MoveTo(_stage.BesideTheCards);
        return WidgetCues.Settle("the pointer beside the cards");
    }

    private IEnumerable<GoldenCue> Away(string label)
    {
        _stage.Pointer.MoveTo(_stage.AboveTheDock);
        return WidgetCues.Settle(label);
    }
}
