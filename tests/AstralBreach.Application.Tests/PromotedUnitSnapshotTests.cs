using AstralBreach.Application.Commands;
using AstralBreach.Application.Services;
using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using AstralBreach.Infrastructure.Catalogs;
using AstralBreach.TestSupport;

namespace AstralBreach.Application.Tests;

/// <summary>
/// A unit's snapshot carries the range and haste it fights with, and the stats its tier gives it, as the Domain
/// promotes a unit of its definition. Each battle deploys a unit from a card, and promotes it with a second copy.
/// </summary>
public sealed class PromotedUnitSnapshotTests
{
    private static readonly HexCoord DeployHex = HexCoord.FromOffset(2, 2);

    private readonly JsonContentCatalog _catalog = ShippedContent.Catalog;

    [Fact]
    public void AVeteranSkirmisherStrikesWithItsVeteranRange()
    {
        UnitSnapshot battery = Veteran("card_flux_battery");

        Assert.Equal((MovementArchetype.Skirmisher, 2), (battery.Profile.MovementArchetype, battery.Loadout.Tier));
        Assert.Equal(4, battery.Stats.Strike.Range); // 3 + 1 (Veteran Skirmisher)
        Assert.Equal(0.99, battery.Stats.Strike.Haste, precision: 3); // 0.9 * 1.10
    }

    [Fact]
    public void AVeteranSwarmUnitStrikesAtItsVeteranHaste()
    {
        UnitSnapshot drone = Veteran("card_bone_drone");

        Assert.Equal((MovementArchetype.Swarm, 2), (drone.Profile.MovementArchetype, drone.Loadout.Tier));
        Assert.Equal(1, drone.Stats.Strike.Range);
        Assert.Equal(1.415, drone.Stats.Strike.Haste, precision: 3); // 1.15 * 1.10 + 0.15 (Veteran Swarm)
    }

    [Theory]
    [InlineData("card_flux_battery")]
    [InlineData("card_bone_drone")]
    public void AVeteransStrikeAndTierBaselineAreWhatPromotionGivesItsDefinition(string cardId)
    {
        UnitSnapshot veteran = Veteran(cardId);
        UnitStats promoted = PromotedOnce(veteran.Profile.DefId);

        Assert.Equal(new UnitStrikeSnapshot(promoted.Range, promoted.Offense.Haste), veteran.Stats.Strike);
        Assert.Equal(Baseline(promoted), veteran.Loadout.TierBaseline);
    }

    [Fact]
    public void AFreshUnitsTierBaselineIsItsDefinitionsStats()
    {
        BattleSession session = Battle("card_flux_battery");
        Play(session, session.GetSnapshot().Deck.Hand[0]);

        UnitSnapshot battery = OnDeployHex(session);

        Assert.Equal(1, battery.Loadout.Tier);
        Assert.Equal(Baseline(_catalog.GetUnit(battery.Profile.DefId).BaseStats), battery.Loadout.TierBaseline);
    }

    private static UnitTierBaselineSnapshot Baseline(UnitStats stats) =>
        new(stats.Offense.Attack, stats.Offense.Flux, stats.Armor, stats.Range, stats.Offense.Haste);

    private UnitStats PromotedOnce(UnitDefId unitId)
    {
        var unit = new Unit(new UnitId(1), _catalog.GetUnit(unitId), Faction.Player);
        unit.Promote();
        return unit.Stats;
    }

    private UnitSnapshot Veteran(string cardId)
    {
        BattleSession session = Battle(cardId);
        IReadOnlyList<CardSnapshot> hand = session.GetSnapshot().Deck.Hand;
        Play(session, hand[0]);
        Play(session, hand[1]);
        return OnDeployHex(session);
    }

    private BattleSession Battle(string cardId) => TestHelpers.CreateBattle(
        _catalog,
        TestHelpers.VaelisSetup(TestHelpers.SkirmishEncounterId).WithDeck(Enumerable.Repeat(new CardDefId(cardId), 6)));

    private static void Play(BattleSession session, CardSnapshot card) =>
        Assert.True(session.Execute(new PlayCardCommand(card.InstanceId, DeployHex)).Succeeded);

    private static UnitSnapshot OnDeployHex(BattleSession session) =>
        Assert.Single(session.GetSnapshot().Battlefield.Units, unit => unit.Position == DeployHex);
}
