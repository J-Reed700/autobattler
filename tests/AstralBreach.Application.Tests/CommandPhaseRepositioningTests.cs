using AstralBreach.Application.Commands;
using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Battle;
using AstralBreach.Domain.Primitives;
using AstralBreach.TestSupport;

namespace AstralBreach.Application.Tests;

/// <summary>
/// Which units a player may reposition for free: those placed during the current Command phase, until a Clash Pulse
/// starts and locks them where they stand.
/// </summary>
public sealed class CommandPhaseRepositioningTests
{
    [Fact]
    public void UnitsDeployedThisCommandPhaseCanBeMovedAndSwappedBeforeClashStarts()
    {
        var deck = new List<CardDefId>
        {
            new("card_flux_battery"),
            new("card_flux_battery"),
            new("card_flux_battery"),
            new("card_hardlight_pylon"),
            new("card_hardlight_pylon"),
            new("card_hardlight_pylon")
        };
        var battle = new BattleDriver(TestHelpers.CreateBattle(
            ShippedContent.Catalog,
            TestHelpers.VaelisSetup(TestHelpers.SkirmishEncounterId).WithDeck(deck) with { Seed = 101UL }));

        Assert.False(BattleSnapshotLookup.PlayerCommander(battle.Snapshot()).Condition.CanReposition);

        HexCoord bannerHex = HexCoord.FromOffset(2, 2);
        (UnitId unitId, UnitId bannerId) = DeployUnitAndBannerBothRepositionable(battle, HexCoord.FromOffset(1, 1), bannerHex);
        double energyAfterDeploy = battle.Snapshot().Resources.Energy;

        // Move unit freely to another open starting-zone hex at 0 energy cost.
        HexCoord openHex = HexCoord.FromOffset(1, 4);
        Assert.True(battle.Reposition(unitId, openHex).Succeeded);
        Assert.Equal(energyAfterDeploy, battle.Snapshot().Resources.Energy);
        Assert.Equal(openHex, battle.Unit(unitId).Position);

        AssertTwoUnitsPlacedThisPhaseSwapPlaces(battle, unitId, bannerId, bannerHex, openHex);
        AssertRepositionRejectedOutsideTheZoneAndForBannerSelfWalk(battle, unitId, bannerId);
    }

    private static (UnitId UnitId, UnitId BannerId) DeployUnitAndBannerBothRepositionable(
        BattleDriver battle,
        HexCoord unitHex,
        HexCoord bannerHex)
    {
        BattleSnapshot initial = battle.Snapshot();
        CardSnapshot unitCard = BattleSnapshotLookup.HandCard(initial, new CardDefId("card_flux_battery"));
        CardSnapshot bannerCard = BattleSnapshotLookup.HandCard(initial, new CardDefId("card_hardlight_pylon"));

        CommandResult deployUnit = battle.Play(unitCard, unitHex);
        CommandResult deployBanner = battle.Play(bannerCard, bannerHex);
        Assert.True(deployUnit.Succeeded);
        Assert.True(deployBanner.Succeeded);

        UnitId unitId = deployUnit.AffectedUnitId!.Value;
        UnitId bannerId = deployBanner.AffectedUnitId!.Value;

        BattleSnapshot afterDeploy = battle.Snapshot();
        Assert.True(BattleSnapshotLookup.Unit(afterDeploy, unitId).Condition.CanReposition);
        Assert.True(BattleSnapshotLookup.Unit(afterDeploy, bannerId).Condition.CanReposition);
        return (unitId, bannerId);
    }

    private static void AssertTwoUnitsPlacedThisPhaseSwapPlaces(
        BattleDriver battle,
        UnitId unitId,
        UnitId bannerId,
        HexCoord bannerHex,
        HexCoord unitHexBeforeSwap)
    {
        // Swap two units that were both placed during this Command Phase.
        Assert.True(battle.Reposition(unitId, bannerHex).Succeeded);
        BattleSnapshot afterSwap = battle.Snapshot();
        Assert.Equal(bannerHex, BattleSnapshotLookup.Unit(afterSwap, unitId).Position);
        Assert.Equal(unitHexBeforeSwap, BattleSnapshotLookup.Unit(afterSwap, bannerId).Position);
    }

    private static void AssertRepositionRejectedOutsideTheZoneAndForBannerSelfWalk(
        BattleDriver battle,
        UnitId unitId,
        UnitId bannerId)
    {
        // Cannot move into enemy zone (outside player deploy zone).
        Assert.False(battle.Reposition(unitId, HexCoord.FromOffset(5, 2)).Succeeded);

        // A Banner cannot walk itself into neutral col 3 using its own adjacency aura.
        Assert.True(battle.Reposition(bannerId, HexCoord.FromOffset(2, 4)).Succeeded);
        Assert.False(battle.Reposition(bannerId, HexCoord.FromOffset(3, 4)).Succeeded);
    }

    [Fact]
    public void UnitsDeployedInPreviousRoundLockPositionOnceClashPulseStarts()
    {
        var deck = Enumerable.Repeat(new CardDefId("card_aegis_bulwark"), 8).ToList();
        var battle = new BattleDriver(TestHelpers.CreateBattle(
            ShippedContent.Catalog,
            TestHelpers.VaelisSetup(TestHelpers.SkirmishEncounterId).WithDeck(deck) with { Seed = 303UL }));

        CardSnapshot round1Card = battle.Snapshot().Deck.Hand[0];
        UnitId round1UnitId = battle.PlayForUnit(round1Card, HexCoord.FromOffset(1, 2));

        Assert.True(battle.Unit(round1UnitId).Condition.CanReposition);

        // Starting Clash Pulse locks all units placed in Round 1.
        battle.StartClashPulse();
        Assert.False(battle.Unit(round1UnitId).Condition.CanReposition);
        Assert.False(battle.Reposition(round1UnitId, HexCoord.FromOffset(1, 4)).Succeeded);

        // Advance through Pulse 1 back to Round 2 Command Phase.
        battle.Advance(BattleAggregate.DefaultPulseDurationTicks);
        BattleSnapshot round2Command = battle.Snapshot();
        Assert.Equal(BattleOutcome.InProgress, round2Command.Flow.Outcome);
        AssertRound1SurvivorStaysLockedWhileRound2UnitMoves(battle, round2Command, round1UnitId);
    }

    private static void AssertRound1SurvivorStaysLockedWhileRound2UnitMoves(
        BattleDriver battle,
        BattleSnapshot round2Command,
        UnitId round1UnitId)
    {
        Assert.Equal(BattlePhase.Command, round2Command.Flow.Phase);

        // Round-1 survivor stays locked, while a newly placed Round-2 unit can be repositioned.
        UnitSnapshot round1Survivor = battle.Unit(round1UnitId);
        Assert.False(round1Survivor.Condition.CanReposition);
        Assert.False(battle.Reposition(round1UnitId, HexCoord.FromOffset(0, 0)).Succeeded);

        CardSnapshot round2Card = round2Command.Deck.Hand[0];
        HexCoord round2Start = HexCoord.FromOffset(0, 0);
        HexCoord round2Dest = HexCoord.FromOffset(0, 5);
        UnitId round2UnitId = battle.PlayForUnit(round2Card, round2Start);

        Assert.True(battle.Unit(round2UnitId).Condition.CanReposition);
        Assert.True(battle.Reposition(round2UnitId, round2Dest).Succeeded);
        Assert.Equal(round2Dest, battle.Unit(round2UnitId).Position);
    }
}
