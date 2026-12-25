using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Diagnostics;

/// <summary>
/// Hexes worth trying as a card's target, best first, derived from the battle snapshot alone. The driver does
/// not re-implement targeting legality: it clicks candidates through the battle screen and lets the battle
/// reject illegal ones, exactly as it rejects a player's misclick.
/// </summary>
public static class TargetCandidates
{
    // Player deploy zones and open hexes lie within a few steps of the commander on the battlefield.
    private const int OpenHexSearchRadius = 4;

    public static IReadOnlyList<HexCoord> For(CardSnapshot card, BattleSnapshot battle, BattleBoardSnapshot board)
    {
        ArgumentNullException.ThrowIfNull(card);
        ArgumentNullException.ThrowIfNull(battle);
        ArgumentNullException.ThrowIfNull(board);
        UnitSnapshot commander = battle.CommanderUnit
            ?? throw new SmokeTestFailure("the battle snapshot has no player commander");

        // Weakest enemies first so damage cards finish units off; the commander last so buffs land on the board.
        List<UnitSnapshot> enemies = battle.Battlefield.Units
            .Where(u => u.Faction == Faction.Enemy)
            .OrderBy(u => u.Condition.CurrentHp + u.Condition.Shield)
            .ToList();
        List<UnitSnapshot> allies = battle.Battlefield.Units
            .Where(u => u.Faction == Faction.Player)
            .OrderBy(u => u.Id == commander.Id)
            .ToList();

        return card.Profile.TargetRule switch
        {
            CardTargetRule.None => [commander.Position],
            CardTargetRule.AnyEnemy => Positions(enemies),
            CardTargetRule.AnyAlly => Positions(allies),
            CardTargetRule.AnyUnit => Positions(enemies.Concat(allies)),
            CardTargetRule.AnyHex => [.. Positions(enemies), .. OpenHexesAround(commander.Position, battle, board)],
            CardTargetRule.DeployOrPromoteHex =>
                [.. Positions(allies.Where(u => u.Profile.DefId == card.Payload.DeployUnitDefId)), .. OpenHexesAround(commander.Position, battle, board)],
            CardTargetRule.EmptyDeployHex or CardTargetRule.OpenHexForCommander => OpenHexesAround(commander.Position, battle, board),
            _ => throw new SmokeTestFailure($"no targeting strategy for card target rule {card.Profile.TargetRule}")
        };
    }

    private static List<HexCoord> Positions(IEnumerable<UnitSnapshot> units) => units.Select(u => u.Position).ToList();

    /// <summary>Unoccupied in-bounds hexes in rings around <paramref name="origin"/>, nearest ring first.</summary>
    private static List<HexCoord> OpenHexesAround(HexCoord origin, BattleSnapshot battle, BattleBoardSnapshot board)
    {
        HashSet<HexCoord> boardHexes = board.Hexes.ToHashSet();
        var occupied = new HashSet<HexCoord>();
        foreach (UnitSnapshot unit in battle.Battlefield.Units)
        {
            foreach (HexCoord hex in unit.OccupiedHexes)
            {
                occupied.Add(hex);
            }
        }

        var seen = new HashSet<HexCoord> { origin };
        var ring = new List<HexCoord> { origin };
        var open = new List<HexCoord>();

        for (int radius = 1; radius <= OpenHexSearchRadius; radius++)
        {
            ring = ring.SelectMany(hex => hex.GetNeighbors()).Where(hex => boardHexes.Contains(hex) && seen.Add(hex)).ToList();
            open.AddRange(ring.Where(hex => !occupied.Contains(hex)));
        }

        return open;
    }
}
