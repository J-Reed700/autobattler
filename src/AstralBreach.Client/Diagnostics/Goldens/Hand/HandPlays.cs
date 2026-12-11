using AstralBreach.Client.Diagnostics.Goldens.Widgets;

namespace AstralBreach.Client.Diagnostics.Goldens.Hand;

/// <summary>
/// The payment battle's cards played the way the hand sees plays: each new hand dealt after a play, first with the
/// played card under the pointer, then with another card selected, until no Energy is left to pay for any card.
/// </summary>
internal sealed class HandPlays
{
    private readonly HandStage _stage;
    private readonly WidgetBattle _battle;

    public HandPlays(HandStage stage, WidgetBattle battle)
    {
        _stage = stage;
        _battle = battle;
    }

    public IEnumerable<GoldenCue> Play() => WidgetCues.InTurn(
        () => PointAt("card_forge_stoke_bellows", "the bellows card hovered"),
        () => Played("card_forge_stoke_bellows", "the bellows card played under the pointer, its Ember paying the hammer's"),
        () => PointAt("card_hammer_of_dawn", "the hammer hovered"),
        () => _stage.Pointer.Click("the hammer clicked"),
        MovedAway,
        () => Played("card_aegis_bulwark", "the bulwark played while the hammer is selected"),
        () => Played("card_astral_nova", "the nova played, spending every Energy point"),
        () => new HandPointing(_stage).EachCard("the payment battle's hand, out of Energy", _battle.Hand));

    private IEnumerable<GoldenCue> PointAt(string cardId, string label)
    {
        _stage.PointAt(_battle.Card(cardId));
        return WidgetCues.Settle(label);
    }

    private IEnumerable<GoldenCue> MovedAway()
    {
        _stage.Pointer.MoveTo(_stage.AboveTheDock);
        return WidgetCues.Settle("the hammer selected, the pointer gone");
    }

    private IEnumerable<GoldenCue> Played(string cardId, string label)
    {
        _battle.Play(cardId);
        _stage.Owner.Deal(_battle.Hand);
        return WidgetCues.Settle(label);
    }
}
