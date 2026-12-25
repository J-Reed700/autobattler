using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;

namespace AstralBreach.Client.Tests.Scenes.UI;

/// <summary>
/// The run snapshots the screen tests are shown, built the way a run builds them: the forge rest and the gear slots come
/// from the Domain's own rules, so a rule that changes can't leave the fixtures describing another game.
/// </summary>
internal static class RunSnapshots
{
    /// <summary>The commander at <paramref name="currentHp"/> of <paramref name="maxHp"/>, carrying no gear.</summary>
    public static RunCommanderSnapshot Commander(CommanderDefinition commander, int currentHp, int maxHp)
    {
        int hpAfter = ForgeRest.HpAfter(currentHp, maxHp);
        return new(
            commander,
            currentHp,
            maxHp,
            EquippedItemIds: [],
            new ForgeRestSnapshot(ForgeRest.MaxHpPercent, ForgeRest.Heal(maxHp), hpAfter, hpAfter - currentHp));
    }

    /// <summary>What the run owns: the given deck, relics and stash, with as many gear slots a unit as the run gives.</summary>
    public static RunInventorySnapshot Inventory(
        int salvage,
        IReadOnlyList<RunCardSnapshot> deck,
        IReadOnlyList<RelicDefinition> relics,
        IReadOnlyList<ItemDefId> stash,
        int minimumDeckSize) =>
        new(salvage, deck, relics, stash, minimumDeckSize, RunLoadout.MaxItemsPerUnit);

    /// <summary>A run in act 1 of 3 with an empty map, in <paramref name="phase"/>, with <paramref name="phaseState"/> to show.</summary>
    public static RunSnapshot Run(
        RunPhase phase,
        RunCommanderSnapshot commander,
        RunInventorySnapshot inventory,
        RunPhaseStateSnapshot phaseState) => new(
        phase,
        new RunSettingsSnapshot(new RunId("run_test"), Seed: 1, BattleModeKind.TacticalClash, BreachDepth: 0),
        commander,
        new RunProgressSnapshot(ActNumber: 1, TotalActs: RunActs.Total, FloorsCleared: 0, BattlesWon: 0, ElitesDefeated: 0, LastOutcome: null, VictoryTier: RunVictoryTier.None),
        new ActMapSnapshot(ActNumber: 1, new ActMapLayoutSnapshot(TotalFloors: 1, LanesPerFloor: 1, BossFloor: 0, VaultFloor: null, ForgeFloor: null, []), Nodes: [], BossNodeId: new MapNodeId(1), new MapRouteSnapshot(CurrentNodeId: null, VisitedNodeIds: [], ReachableNodeIds: []), new BossPactSnapshot(CanAwaken: false, IsAwakened: false, TestPact.Terms)),
        inventory,
        phaseState);

    /// <summary>The cost a card is printed with: its energy, and no bonus on an X cost.</summary>
    public static EnergyCostSnapshot PrintedCost(CardDefinition card) => new(card.Cost.Energy, card.Cost.IsXCost, XBonus: 0);
}
