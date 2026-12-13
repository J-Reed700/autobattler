using AstralBreach.Application.Services;
using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using AstralBreach.Infrastructure.Catalogs;
using AstralBreach.TestSupport;

namespace AstralBreach.Application.Tests;

public sealed class BattlePreviewSessionTests
{
    [Fact]
    public void PreviewCardPlayReturnsForecastAndLeavesBattleStateHashUnchanged()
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
            Seed: 42UL));

        ulong hashBefore = session.ComputeStateHash();
        BattleSnapshot snapshot = session.GetSnapshot();
        CardSnapshot deployCard = snapshot.Deck.Hand.First(c => c.Payload.DeployUnitDefId.HasValue);
        HexCoord openDeployHex = session.Board.Hexes.First(session.IsValidPlayerDeployHex);

        CardPlayPreviewSnapshot? preview = session.PreviewCardPlay(deployCard.InstanceId, openDeployHex);

        Assert.NotNull(preview);
        Assert.Equal(openDeployHex, preview.TargetHex);
        Assert.NotEmpty(preview.ReachHexes);
        Assert.Equal(hashBefore, session.ComputeStateHash());
    }
}
