using AstralBreach.Application.Services;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;
using AstralBreach.Infrastructure.Catalogs;
using AstralBreach.TestSupport;

namespace AstralBreach.Application.Tests;

/// <summary>A battle is set in the run as it is played: the factory refuses an act, a depth or a floor no run reaches.</summary>
public sealed class BattleSectorRefusalTests
{
    [Theory]
    [InlineData(RunActs.First - 1)]
    [InlineData(RunActs.Total + 1)]
    public void TheFactoryRefusesAnActNoRunIsPlayedIn(int actNumber)
    {
        ArgumentOutOfRangeException refusal = Assert.Throws<ArgumentOutOfRangeException>(() => Create(actNumber, 0, 0));

        Assert.Contains(RunActs.PlayedRange, refusal.Message, StringComparison.Ordinal);
        Assert.Equal(actNumber, refusal.ActualValue);
    }

    [Theory]
    [InlineData(BreachDepthModifiers.MinBreachDepth - 1)]
    [InlineData(BreachDepthModifiers.MaxBreachDepth + 1)]
    public void TheFactoryRefusesADepthNoRunIsPlayedAt(int breachDepth)
    {
        ArgumentOutOfRangeException refusal = Assert.Throws<ArgumentOutOfRangeException>(() => Create(RunActs.First, 0, breachDepth));

        Assert.Contains(BreachDepthModifiers.PlayedRange, refusal.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void TheFactoryRefusesAFloorBelowZero()
    {
        ArgumentOutOfRangeException refusal = Assert.Throws<ArgumentOutOfRangeException>(() => Create(RunActs.First, -1, 0));

        Assert.Equal(-1, refusal.ActualValue);
    }

    private static BattleSession Create(int actNumber, int floorIndex, int breachDepth)
    {
        JsonContentCatalog catalog = ShippedContent.Catalog;
        EncounterDefinition encounter = catalog.Encounters.Values.OrderBy(e => e.Id.Value, StringComparer.Ordinal).First();
        CommanderDefinition commander = catalog.Commanders.Values.OrderBy(c => c.Id.Value, StringComparer.Ordinal).First();
        return TestHelpers.CreateBattle(catalog, new BattleSetupConfig(
            new BattleEncounterSetup(encounter.Id, actNumber, floorIndex, breachDepth, SectorModifier.None),
            new BattleCommanderSetup(commander.UnitDefId, CurrentHp: 50, RunMaxHp: null, EquippedItemIds: []),
            commander.StartingKit.DeckCardIds.Select(BattleDeckCard.Unmodified).ToList(),
            [commander.StartingKit.RelicId],
            BattleModeKind.TacticalClash,
            BattlePacing.StandardPulseDurationTicks,
            Seed: 1UL));
    }
}
