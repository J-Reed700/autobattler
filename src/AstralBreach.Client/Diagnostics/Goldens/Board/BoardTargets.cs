using AstralBreach.Application.Services;
using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Diagnostics.Goldens.Board;

/// <summary>
/// Where the scenario plays a hand card between pulses: the first hex the battle allows the card on, trying the hexes
/// its target rule points at first (a unit the card is for, else the board in its order) and asking the battle
/// itself, as the screen's highlight does, rather than restating its rules.
/// </summary>
internal static class BoardTargets
{
    /// <summary>The hex to play <paramref name="card"/> on, or null when the battle allows none.</summary>
    public static HexCoord? For(BattleSession session, BattleSnapshot snapshot, CardSnapshot card)
    {
        if (card.Profile.TargetRule == CardTargetRule.None)
        {
            // A card with no target is played by a click anywhere on the board; the scenario clicks the commander.
            return snapshot.CommanderUnit?.Position;
        }

        return Preferred(session.Board, snapshot, card).Concat(OpenHexes(session.Board, snapshot))
            .Cast<HexCoord?>()
            .FirstOrDefault(hex => session.JudgeCardTarget(card.Profile.Targeting, hex!.Value).IsAllowed);
    }

    // The hexes of the units the card is for, in the order the scenario tries them.
    private static IEnumerable<HexCoord> Preferred(BattleBoardSnapshot board, BattleSnapshot snapshot, CardSnapshot card) => card.Profile.TargetRule switch
    {
        // A unit card promotes a copy of its unit already on the board before it deploys a new one.
        CardTargetRule.DeployOrPromoteHex => UnitHexes(snapshot, u => u.Faction == Faction.Player && u.Profile.DefId == card.Payload.DeployUnitDefId),

        // An order for an ally goes to a unit other than the commander first, since some sacrifice it.
        CardTargetRule.AnyAlly => UnitHexes(snapshot, u => u.Faction == Faction.Player && u.Id != snapshot.Commander.UnitId)
            .Concat(UnitHexes(snapshot, u => u.Faction == Faction.Player)),
        CardTargetRule.AnyEnemy or CardTargetRule.AnyUnit or CardTargetRule.AnyHex => UnitHexes(snapshot, u => u.Faction == Faction.Enemy),
        CardTargetRule.OpenHexForCommander => OpenHexes(board, snapshot).Where(hex => board.IsInStartingZone(Faction.Player, hex)),
        CardTargetRule.EmptyDeployHex => [],
        _ => throw new InvalidOperationException($"The scenario has no target for the rule {card.Profile.TargetRule}."),
    };

    private static IEnumerable<HexCoord> UnitHexes(BattleSnapshot snapshot, Func<UnitSnapshot, bool> match) =>
        snapshot.Battlefield.Units.Where(match).Select(unit => unit.Position);

    private static IEnumerable<HexCoord> OpenHexes(BattleBoardSnapshot board, BattleSnapshot snapshot) =>
        board.Hexes.Where(hex => BoardHexes.IsEmpty(snapshot, hex));
}
