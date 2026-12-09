using System.Collections.Immutable;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;

namespace AstralBreach.Domain.Tests.Run.Restore;

/// <summary>
/// One case per clause in RunPhaseRules: the phase against the node the run is on, one case for each phase a node
/// type leads to; the room state each phase holds; the map's room outcome; and the shrine's event.
/// </summary>
public sealed class RunPhaseRulesTests
{
    private static readonly ImmutableArray<RestoreCase> Cases =
    [
        RestoreCase.OnMap("won run", "Saved run is in the Victory phase; a run that has ended deletes its save.",
            static () => RestoreFixture.Started().WithPosition(static position => position with { Phase = RunPhase.Victory })),
        RestoreCase.OnMap("lost run", "Saved run is in the Defeat phase; a run that has ended deletes its save.",
            static () => RestoreFixture.Started().WithPosition(static position => position with { Phase = RunPhase.Defeat })),
        RestoreCase.OnMap("back on the map from the boss", $"Saved run is back on the map from boss node {RestoreFixture.Map.BossNodeId}; beating the boss leaves the act.",
            static () => RestoreFixture.OnTheBoss().WithPosition(static position => position with { Phase = RunPhase.MapNavigation })),
        RestoreCase.OnMap("room phase on no node", "Saved run is in the ForgeCamp phase but on no map node.",
            static () => RestoreFixture.Started().WithPosition(static position => position with { Phase = RunPhase.ForgeCamp })),
        InPhaseOn("battle", RunPhase.InBattle, MapNodeType.ForgeCamp, RestoreFixture.AtForge),
        InPhaseOn("battle reward", RunPhase.BattleReward, MapNodeType.ForgeCamp, RestoreFixture.AtForge),
        RestoreCase.OnMap("battle reward on the boss", $"Saved run is in the BattleReward phase on Boss node {RestoreFixture.Map.BossNodeId}.",
            static () => RestoreFixture.OnTheBoss().WithPosition(static position => position with { Phase = RunPhase.BattleReward })),
        InPhaseOn("act transition", RunPhase.ActTransition, MapNodeType.Elite, RestoreFixture.InBattleOnElite),
        InPhaseOn("forge", RunPhase.ForgeCamp, MapNodeType.Skirmish, RestoreFixture.InBattle),
        InPhaseOn("Void Market", RunPhase.VoidMarket, MapNodeType.Skirmish, RestoreFixture.InBattle),
        InPhaseOn("shrine", RunPhase.AnomalyShrine, MapNodeType.Skirmish, RestoreFixture.InBattle),
        InPhaseOn("vault", RunPhase.TreasureVault, MapNodeType.Skirmish, RestoreFixture.InBattle),
        InPhaseOn("armory", RunPhase.ArmoryRelay, MapNodeType.Skirmish, RestoreFixture.InBattle),
        RestoreCase.OnMap("reward phase without its reward", "Saved run is in the BattleReward phase but holds no pending reward.",
            static () => RestoreFixture.AtReward().WithRoom(static room => room with { PendingReward = null })),
        RestoreCase.OnMap("Void Market phase without its shop", "Saved run is in the VoidMarket phase but holds no open Void Market.",
            static () => RestoreFixture.AtShop().WithRoom(static room => room with { Stops = room.Stops with { Shop = null } })),
        RestoreCase.OnMap("vault phase without its vault", "Saved run is in the TreasureVault phase but holds no open vault.",
            static () => RestoreFixture.AtVault().WithRoom(static room => room with { Stops = room.Stops with { Vault = null } })),
        RestoreCase.OnMap("armory phase without its armory", "Saved run is in the ArmoryRelay phase but holds no open armory.",
            static () => RestoreFixture.AtArmory().WithRoom(static room => room with { Stops = room.Stops with { Armory = null } })),
        RestoreCase.OnMap("forge camp phase without its forge", "Saved run is in the ForgeCamp phase but holds no open forge camp.",
            static () => RestoreFixture.AtForge().WithRoom(static room => room with { Stops = room.Stops with { Forge = null } })),
        RestoreCase.OnMap("transition phase without its transition", "Saved run is in the ActTransition phase but holds no pending transition.",
            static () => RestoreFixture.AtTransition().WithRoom(static room => room with { PendingActTransition = null })),
        RestoreCase.OnMap("reward held on the map", "Saved run is in the MapNavigation phase but holds the BattleReward phase's pending reward.",
            static () => RestoreFixture.BackOnTheMap().WithRoom(static room => room with { PendingReward = RestoreFixture.Reward })),
        RestoreCase.OnMap("shop held on the map", "Saved run is in the MapNavigation phase but holds the VoidMarket phase's open Void Market.",
            static () => RestoreFixture.BackOnTheMap().WithRoom(static room => room with { Stops = room.Stops with { Shop = RestoreFixture.Shop } })),
        RestoreCase.OnMap("vault held on the map", "Saved run is in the MapNavigation phase but holds the TreasureVault phase's open vault.",
            static () => RestoreFixture.BackOnTheMap().WithRoom(static room => room with { Stops = room.Stops with { Vault = RestoreFixture.Vault } })),
        RestoreCase.OnMap("armory held on the map", "Saved run is in the MapNavigation phase but holds the ArmoryRelay phase's open armory.",
            static () => RestoreFixture.BackOnTheMap().WithRoom(static room => room with { Stops = room.Stops with { Armory = RestoreFixture.Armory } })),
        RestoreCase.OnMap("forge camp held on the map", "Saved run is in the MapNavigation phase but holds the ForgeCamp phase's open forge camp.",
            static () => RestoreFixture.BackOnTheMap().WithRoom(static room => room with { Stops = room.Stops with { Forge = RestoreFixture.Forge } })),
        RestoreCase.OnMap("transition held on the map", "Saved run is in the MapNavigation phase but holds the ActTransition phase's pending transition.",
            static () => RestoreFixture.BackOnTheMap().WithRoom(static room => room with { PendingActTransition = RestoreFixture.Transition })),
        RestoreCase.OnMap("room outcome off the map", "Saved run is in the ForgeCamp phase but holds the last room's outcome, which only the map shows.",
            static () => RestoreFixture.AtForge().WithRoom(static room => room with { LastOutcome = RoomOutcome.Of(RoomOutcomeKind.VaultGear) })),
        RestoreCase.OnMap("room outcome with an amount its kind lacks", "Saved run holds a room outcome (",
            static () => RestoreFixture.BackOnTheMap().WithRoom(static room => room with { LastOutcome = RoomOutcome.Of(RoomOutcomeKind.VaultGear) with { Salvage = 4 } })),
        RestoreCase.OnMap("active event off the shrine", "Saved run is in the MapNavigation phase but holds an active event.",
            static () => RestoreFixture.BackOnTheMap().WithRoom(static room => room with { ActiveEventId = ShrineEvent })),
        RestoreCase.OnMap("shrine holding no event", "Saved run is at a shrine but holds no active event.",
            static () => RestoreFixture.AtShrine().WithRoom(static room => room with { ActiveEventId = null })),
        RestoreCase.OnMap("shrine holding another event", $"Saved run's active event '{OtherEvent}' is not the event on its shrine node, '{ShrineEvent}'.",
            static () => RestoreFixture.AtShrine().WithRoom(static room => room with { ActiveEventId = OtherEvent }))
    ];

    /// <summary>The event on the shrine <see cref="RestoreFixture.AtShrine"/> is at.</summary>
    private static AnomalyEventDefId ShrineEvent => RestoreFixture.NodeOf(MapNodeType.AnomalyShrine).EventId!.Value;

    private static AnomalyEventDefId OtherEvent => RestoreContent.Events.First(static shrineEvent => shrineEvent.Id != ShrineEvent).Id;

    public static TheoryData<string> CaseNames() => new(Cases.Select(static c => c.Name));

    [Theory]
    [MemberData(nameof(CaseNames))]
    public void TheRestoreRefusesAStateNoRunReaches(string caseName) => Cases.Single(c => c.Name == caseName).AssertRefused();

    /// <summary>A played state on a node of <paramref name="nodeType"/>, moved to a <paramref name="phase"/> that type never leads to.</summary>
    private static RestoreCase InPhaseOn(string phaseName, RunPhase phase, MapNodeType nodeType, Func<RunMemento> onNode) =>
        RestoreCase.OnMap(
            $"{phaseName} phase on a {nodeType} node",
            $"Saved run is in the {phase} phase on {nodeType} node {RestoreFixture.NodeOf(nodeType).Id}.",
            () => onNode().WithPosition(position => position with { Phase = phase }));
}
