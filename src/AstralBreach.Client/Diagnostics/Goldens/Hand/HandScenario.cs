using AstralBreach.Application.Ports;
using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Diagnostics.Goldens.Widgets;

namespace AstralBreach.Client.Diagnostics.Goldens.Hand;

/// <summary>
/// The hand golden's scenario: four seeded opening hands dealt and looked over card by card, the payment battle's
/// cards played until none is payable, the hand's edges, and every hand size in docks of three widths.
/// </summary>
internal sealed class HandScenario
{
    private readonly HandStage _stage;
    private readonly IContentCatalog _catalog;

    public HandScenario(HandStage stage, IContentCatalog catalog)
    {
        _stage = stage;
        _catalog = catalog;
    }

    public IEnumerable<GoldenCue> Play()
    {
        WidgetBattle payments = WidgetHands.Payments(_catalog);
        WidgetBattle heroes = WidgetHands.Heroes(_catalog);
        WidgetBattle loadouts = WidgetHands.Loadouts(_catalog);
        WidgetBattle armory = WidgetHands.Armory(_catalog);
        var pointing = new HandPointing(_stage);

        // The first hand is dealt in the frame the dock joins the scene, before its first layout, as GameApp binds a
        // battle before it shows BattleScreen: so the hand places its first cards while it has no size yet.
        return WidgetCues.InTurn(
            () => DealtBeforeLayout(payments.Hand, "the payment battle's opening hand, dealt before the dock's first layout"),
            () => pointing.EachCard("the payment battle's opening hand", payments.Hand),
            () => new HandPlays(_stage, payments).Play(),
            () => Dealt(heroes.Hand, "the hero battle's opening hand"),
            () => pointing.EachCard("the hero battle's opening hand", heroes.Hand),
            () => Dealt(loadouts.Hand, "the loadout battle's opening hand"),
            () => pointing.EachCard("the loadout battle's opening hand", loadouts.Hand),
            () => Dealt(armory.Hand, "the armory battle's opening hand"),
            () => pointing.EachCard("the armory battle's opening hand", armory.Hand),
            () => new HandEdges(_stage, armory.Hand).Play(),
            () => new HandSizes(_stage, [.. heroes.Hand, .. loadouts.Hand, .. armory.Hand]).Play());
    }

    private IEnumerable<GoldenCue> Dealt(IReadOnlyList<CardSnapshot> cards, string label)
    {
        _stage.Owner.Deal(cards);
        return WidgetCues.Settle(label);
    }

    // Written in full after its first frame too, where the cards stand as the hand placed them with no size.
    private IEnumerable<GoldenCue> DealtBeforeLayout(IReadOnlyList<CardSnapshot> cards, string label)
    {
        _stage.Owner.Deal(cards);
        return WidgetCues.Settle(label).Prepend(GoldenCue.Checkpoint($"{label}: the first frame"));
    }
}
