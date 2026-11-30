using AstralBreach.Application.Services;
using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Diagnostics.Goldens.Board;

/// <summary>Where the scenario plays a hand card between pulses: the first hex, in the board's order, its target rule allows.</summary>
internal static class BoardTargets
{
    /// <summary>The hex to play <paramref name="card"/> on, or null when its rule allows none.</summary>
    public static HexCoord? For(BattleSession session, BattleSnapshot snapshot, CardSnapshot card) => card.Profile.TargetRule switch
    {
        // A unit card promotes a copy of its unit already on the board before it deploys a new one.
        CardTargetRule.DeployOrPromoteHex =>
            UnitHex(snapshot, u => u.Faction == Faction.Player && u.Profile.DefId == card.Payload.DeployUnitDefId)
                ?? OpenHex(snapshot, session.IsValidPlayerDeployHex),
        CardTargetRule.EmptyDeployHex => OpenHex(snapshot, session.IsValidPlayerDeployHex),

        // An order for an ally goes to a unit other than the commander when there is one, since some sacrifice it.
        CardTargetRule.AnyAlly =>
            UnitHex(snapshot, u => u.Faction == Faction.Player && u.Profile.UnitClass != UnitClass.Commander)
                ?? UnitHex(snapshot, u => u.Faction == Faction.Player),
        CardTargetRule.AnyEnemy or CardTargetRule.AnyUnit or CardTargetRule.AnyHex => UnitHex(snapshot, u => u.Faction == Faction.Enemy),
        CardTargetRule.OpenHexForCommander => OpenHex(snapshot, hex => BattleFactory.Board.IsInStartingZone(Faction.Player, hex)),

        // A card with no target is played by a click anywhere on the board; the scenario clicks the commander.
        CardTargetRule.None => UnitHex(snapshot, u => u.Profile.UnitClass == UnitClass.Commander),
        _ => throw new InvalidOperationException($"The scenario has no target for the rule {card.Profile.TargetRule}."),
    };

    private static HexCoord? UnitHex(BattleSnapshot snapshot, Func<UnitSnapshot, bool> match) =>
        snapshot.Battlefield.Units.FirstOrDefault(match)?.Position;

    private static HexCoord? OpenHex(BattleSnapshot snapshot, Func<HexCoord, bool> allowed) =>
        BattleFactory.Board.Hexes.Where(hex => BoardHexes.IsEmpty(snapshot, hex) && allowed(hex)).Cast<HexCoord?>().FirstOrDefault();
}
