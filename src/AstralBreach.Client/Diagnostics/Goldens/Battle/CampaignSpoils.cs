using AstralBreach.Client.Diagnostics.Goldens.Rooms;

namespace AstralBreach.Client.Diagnostics.Goldens.Battle;

/// <summary>
/// The campaign golden's spoils, claimed through the reward modal's own buttons. An elite offers a relic or a gear
/// module: choosing one forfeits the other, and a card drafted after the choice ends the spoils, while one drafted
/// before it leaves them open to continue. An apex elite offers both. A skirmish offers cards only, which may be
/// skipped. A skirmish's gear is claimed outright. Elites drop a cosmetic, which the Scrap Garrison's spoils wear and
/// take off again.
/// </summary>
internal sealed class CampaignSpoils
{
    private readonly BattleStage _stage;

    public CampaignSpoils(BattleStage stage)
    {
        _stage = stage;
    }

    private BattleInput In => _stage.Input;

    public IEnumerable<GoldenCue> Bastion() => RoomSteps.InOrder(
        () => In.HoverItself(_stage.SpoilColumn("CLAIM GEAR"), "the Scrapgate Bastion's spoils: hovering the gear"),
        () => In.HoverItself(_stage.OfferColumn(0), "the Scrapgate Bastion's spoils: hovering the first card"),
        () => In.HoverItself(_stage.OfferColumn(1), "the Scrapgate Bastion's spoils: hovering the second card"),
        () => In.Click(In.Button("CLAIM GEAR"), "the Scrapgate Bastion's spoils: the gear claimed"),
        () => In.Click(_stage.DraftButtonPreferring(card => card.Cost.IsXCost), "the Scrapgate Bastion's spoils: a card drafted, spoils done"));

    public IEnumerable<GoldenCue> Garrison() => RoomSteps.InOrder(
        () => In.Hover(In.Button("CHOOSE RELIC"), "the Scrap Garrison's spoils: hovering the relic's choice"),
        () => In.Click(In.Button("CHOOSE RELIC"), "the Scrap Garrison's spoils: the relic chosen, the gear forfeited"),
        () => In.Hover(In.Button("EQUIP ON HERO"), "the Scrap Garrison's spoils: hovering the cosmetic's toggle"),
        () => In.Click(In.Button("EQUIP ON HERO"), "the Scrap Garrison's spoils: the cosmetic worn"),
        () => In.Click(In.Button("EQUIPPED ✓"), "the Scrap Garrison's spoils: the cosmetic taken off"),
        () => In.Click(_stage.DraftButtonPreferring(card => card.Cost.IsXCost), "the Scrap Garrison's spoils: a card drafted, spoils done"));

    public IEnumerable<GoldenCue> Phalanx() => RoomSteps.InOrder(
        () => In.Click(In.Button("CHOOSE GEAR"), "the Iron Phalanx's spoils: the gear chosen, the relic forfeited"),
        () => In.Click(_stage.DraftButtonPreferring(card => card.Cost.IsXCost), "the Iron Phalanx's spoils: a card drafted, spoils done"));

    public IEnumerable<GoldenCue> Inquisition() => RoomSteps.InOrder(
        () => Opened("the Void Inquisition's spoils opened"),
        () => In.Click(In.Button("CLAIM RELIC"), "the Void Inquisition's spoils: the relic claimed"),
        () => In.Click(In.Button("CLAIM GEAR"), "the Void Inquisition's spoils: the gear claimed too"),
        () => In.Click(_stage.DraftButtonPreferring(card => card.Cost.Stars > 0 || card.Cost.IsXCost), "the Void Inquisition's spoils: a card drafted, spoils done"));

    public IEnumerable<GoldenCue> Choir() => RoomSteps.InOrder(
        () => Opened("the Void Choir's spoils opened"),
        () => In.Hover(In.Button("SKIP CARD & RETURN TO STAR-CHART"), "the Void Choir's spoils: hovering the skip"),
        () => In.Click(In.Button("SKIP CARD & RETURN TO STAR-CHART"), "the Void Choir's spoils: the draft skipped"));

    public IEnumerable<GoldenCue> Hunt() => RoomSteps.InOrder(
        () => Opened("the Rift Stalker Hunt's spoils opened"),
        () => In.Click(_stage.DraftButtonPreferring(card => card.Cost.IsXCost), "the Rift Stalker Hunt's spoils: a card drafted first"),
        () => In.HoverItself(_stage.OfferColumn(0), "the Rift Stalker Hunt's spoils: hovering a drafted offer, which stays unlit"),
        () => In.Click(In.Button("CHOOSE GEAR"), "the Rift Stalker Hunt's spoils: the gear chosen, the relic forfeited"),
        () => In.Hover(In.Button("CONTINUE TO STAR-CHART"), "the Rift Stalker Hunt's spoils: hovering the way on"),
        () => In.Click(In.Button("CONTINUE TO STAR-CHART"), "the Rift Stalker Hunt's spoils: continued to the star-chart"));

    // The reward of a battle played off screen, shown as GameApp's phase sync shows a run that is waiting on one.
    private IEnumerable<GoldenCue> Opened(string label)
    {
        _stage.Open();
        yield return GoldenCue.Checkpoint(label);
    }
}
