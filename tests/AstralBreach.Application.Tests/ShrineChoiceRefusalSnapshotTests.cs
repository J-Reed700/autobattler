using AstralBreach.Application.Ports;
using AstralBreach.Application.Services;
using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;
using AstralBreach.Infrastructure.Catalogs;
using AstralBreach.Infrastructure.Persistence;
using AstralBreach.TestSupport;

namespace AstralBreach.Application.Tests;

/// <summary>
/// The run snapshot carries each open shrine choice's Domain refusal from <see cref="RunAggregate.OpenShrineChoices"/>
/// through <see cref="RunSnapshotBuilder"/>, without any screen or test helper re-deriving eligibility.
/// </summary>
public sealed class ShrineChoiceRefusalSnapshotTests
{
    private const ulong Seed = 0x5EED2002UL;
    private static readonly AnomalyEventDefId SlagCrucible = new("evt_slag_crucible");
    private static readonly AnomalyEventDefId AbyssalBloom = new("evt_abyssal_bloom");

    private readonly JsonContentCatalog _catalog = ShippedContent.Catalog;
    private readonly InMemoryRunRepository _repository = new();

    [Fact]
    public void SnapshotRefusesPureUpgradeChoiceWhenEveryDeckCardIsUpgraded()
    {
        RunSession shrine = EnterShrine(SlagCrucible, salvage: 100, upgradeWholeDeck: true);

        AnomalyEventSnapshot active = Assert.IsType<AnomalyEventSnapshot>(shrine.GetSnapshot().PhaseState.ActiveEvent);
        Assert.Equal(SlagCrucible, active.Definition.Id);
        Assert.Equal(ShrineChoiceRefusal.CardAlreadyUpgraded, active.Choices[0].Refusal);
        Assert.False(active.Choices[0].CanChoose);
        Assert.Null(active.Choices[1].Refusal);
        Assert.True(active.Choices[1].CanChoose);
    }

    [Fact]
    public void SnapshotRefusesSalvageChoiceWhenRunHoldsTooLittleSalvage()
    {
        RunSession shrine = EnterShrine(AbyssalBloom, salvage: 40, upgradeWholeDeck: false);

        AnomalyEventSnapshot active = Assert.IsType<AnomalyEventSnapshot>(shrine.GetSnapshot().PhaseState.ActiveEvent);
        Assert.Equal(AbyssalBloom, active.Definition.Id);
        Assert.Equal(ShrineChoiceRefusal.InsufficientSalvage, active.Choices[0].Refusal);
        Assert.False(active.Choices[0].CanChoose);
        Assert.Null(active.Choices[1].Refusal);
        Assert.True(active.Choices[1].CanChoose);
    }

    private RunSession EnterShrine(AnomalyEventDefId eventId, int salvage, bool upgradeWholeDeck)
    {
        TestHelpers.StartRun(
            new NewRunRequest(new CommanderDefId("vaelis"), BattleModeKind.TacticalClash, Seed, BreachDepth: 0),
            _catalog,
            new BattleFactory(_catalog),
            _repository);
        SavedRun saved = TestHelpers.LoadSavedRun(_repository);
        MapNode room = saved.Map.Nodes.First(static node => node.NodeType == MapNodeType.AnomalyShrine);
        MapNode[] updatedNodes = [.. saved.Map.Nodes.Select(node => node.Id == room.Id ? node with { EventId = eventId } : node)];
        _repository.Save(saved with { Map = new ActMap(saved.Map.ActNumber, saved.Map.TotalFloors, saved.Map.LanesPerFloor, updatedNodes, saved.Map.BossNodeId) });

        TestHelpers.SaveRunEnteringRoom(_repository, MapNodeType.AnomalyShrine, (memento, _) => memento with
        {
            Position = memento.Position with
            {
                Phase = RunPhase.AnomalyShrine,
                Room = memento.Position.Room with { ActiveEventId = eventId }
            },
            Resources = memento.Resources with { Salvage = salvage },
            Deck = upgradeWholeDeck
                ? memento.Deck with
                {
                    Cards = [.. memento.Deck.Cards.Select(static card => card with { UpgradeLevel = CardUpgradeLevel.Upgraded })]
                }
                : memento.Deck
        });

        SaveLoadResult<RunSession> resumed = SavedRunResumer.Resume(
            _catalog,
            new BattleFactory(_catalog),
            _repository,
            TestHelpers.NewPlayer(_catalog));
        Assert.True(resumed.IsLoaded, resumed.Diagnostic);
        return resumed.Value;
    }
}
