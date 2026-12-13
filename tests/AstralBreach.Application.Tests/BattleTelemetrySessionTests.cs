using AstralBreach.Application.Commands;
using AstralBreach.Application.Services;
using AstralBreach.Application.Snapshots.Telemetry;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using AstralBreach.Infrastructure.Catalogs;
using AstralBreach.TestSupport;

namespace AstralBreach.Application.Tests;

public sealed class BattleTelemetrySessionTests
{
    [Fact]
    public void GetTelemetrySummarizesLiveCombatAndLeavesBattleStateHashUnchanged()
    {
        JsonContentCatalog catalog = ShippedContent.Catalog;
        CommanderDefinition commander = catalog.Commanders.Values.OrderBy(c => c.Id.Value, StringComparer.Ordinal).First();
        EncounterDefinition encounter = catalog.Encounters.Values.OrderBy(e => e.Id.Value, StringComparer.Ordinal).First(e => e.Tier == EncounterTier.Skirmish);

        BattleSession session = TestHelpers.CreateBattle(catalog, new BattleSetupConfig(
            new BattleEncounterSetup(encounter.Id, ActNumber: 1, FloorIndex: 0, BreachDepth: 0, SectorModifier.None),
            new BattleCommanderSetup(commander.UnitDefId, CurrentHp: 100, RunMaxHp: null, EquippedItemIds: []),
            commander.StartingKit.DeckCardIds.Select(BattleDeckCard.Unmodified).ToList(),
            [commander.StartingKit.RelicId],
            BattleModeKind.TacticalClash,
            BattlePacing.StandardPulseDurationTicks,
            Seed: 17UL));

        session.Execute(new StartClashPulseCommand());
        session.Execute(new AdvanceTicksCommand(BattlePacing.StandardPulseDurationTicks));

        ulong hashBefore = session.ComputeStateHash();
        BattleTelemetrySnapshot first = session.GetTelemetry();
        BattleTelemetrySnapshot second = session.GetTelemetry();

        Assert.NotEmpty(first.Units);
        Assert.NotEmpty(first.Pulses);
        Assert.True(first.Pulses.Sum(static p => p.PlayerEffectiveDamage + p.EnemyEffectiveDamage) > 0);
        Assert.Equal(first.PlayerTotals, second.PlayerTotals);
        Assert.Equal(hashBefore, session.ComputeStateHash());
    }
}
