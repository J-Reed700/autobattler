using AstralBreach.Domain.Battle;
using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Tests.Battle.Synergies;

/// <summary>A battle a <see cref="SquadBattle"/> opened: each side's squad, in arrival order, and its plain unit.</summary>
internal sealed record FieldedSquads(BattleAggregate Battle, IReadOnlyList<Unit> PlayerSquad, IReadOnlyList<Unit> EnemySquad, Unit PlainEnemy)
{
    /// <summary>A plain unit's ticks before it moves or attacks, far beyond any test's.</summary>
    private const int Held = 1_000;

    public IReadOnlyList<Unit> Squad(Faction side) => side switch
    {
        Faction.Player => PlayerSquad,
        Faction.Enemy => EnemySquad,
        _ => throw new ArgumentOutOfRangeException(nameof(side), side, "A squad fights for the player or the enemy."),
    };

    /// <summary><paramref name="side"/>'s unit outside any squad: the commander, or the plain enemy.</summary>
    public Unit Plain(Faction side) => side switch
    {
        Faction.Player => Battle.PlayerCommander,
        Faction.Enemy => PlainEnemy,
        _ => throw new ArgumentOutOfRangeException(nameof(side), side, "A unit fights for the player or the enemy."),
    };

    /// <summary>Starts a Clash Pulse.</summary>
    public void BeginPulse() => Battle.BeginClashPulse(BattleAggregate.DefaultPulseDurationTicks);

    /// <summary>
    /// Readies <paramref name="attackers"/> to attack on the next tick and holds every other unit, and every unit's
    /// move, so a tick shows only their attacks.
    /// </summary>
    public void HoldAllBut(params Unit[] attackers)
    {
        foreach (Unit unit in Battle.GetAliveUnits())
        {
            unit.StartMoveCooldown(Held);
            unit.StartAttackCooldown(attackers.Contains(unit) ? 0.0 : Held);
        }
    }

    /// <summary>Puts <paramref name="unit"/> on an open hex beside <paramref name="foe"/>.</summary>
    public void Beside(Unit unit, Unit foe)
    {
        HexCoord at = Battle.Grid.GetUnitPosition(foe.Id) ?? throw new InvalidOperationException($"{foe.Id} is not on the board.");
        HexCoord open = Battle.Grid.GetValidNeighbors(at).First(hex => !Battle.Grid.IsOccupied(hex));
        Assert.True(Battle.TryBlinkUnit(unit.Id, open));
    }

    /// <summary>Kills <paramref name="unit"/> outright.</summary>
    public void Kill(Unit unit)
    {
        Battle.DealDamage(null, unit.Id, 10_000, DamageType.True, DamageOrigin.Attack);
        Assert.False(unit.IsAlive);
    }

    /// <summary>The living units of <paramref name="side"/> whose definition is <paramref name="id"/>.</summary>
    public int CountOf(Faction side, UnitDefId id) => Battle.GetAliveUnits(side).Count(unit => unit.Definition.Id == id);
}
