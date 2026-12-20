using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Combat.Policies;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Tests.Combat;

/// <summary>
/// A Commander stands behind its side's other units: an attacker that is not a Commander Hunter picks from the rest,
/// and picks a Commander only once nothing else stands.
/// </summary>
public sealed class CommanderScreeningTests
{
    private static Unit Attacker(TargetingPriority targeting = TargetingPriority.Nearest) =>
        new PolicyUnitBuilder(1, Faction.Player).Targeting(targeting).Build();

    private static Unit EnemyCommander(int id) => new PolicyUnitBuilder(id, Faction.Enemy).OfClass(UnitClass.Commander).Build();

    private static Unit Enemy(int id) => new PolicyUnitBuilder(id, Faction.Enemy).Build();

    [Fact]
    public void TheOtherUnitsOfASideScreenItsCommander()
    {
        Unit guard = Enemy(3);

        IReadOnlyList<Unit> pool = CommanderScreening.FilterUnits(Attacker(), [EnemyCommander(2), guard, Enemy(4)]);

        Assert.Equal([guard.Id, new UnitId(4)], pool.Select(unit => unit.Id));
    }

    [Fact]
    public void ACommanderWithNothingLeftToScreenItIsLeftToStrike()
    {
        Unit commander = EnemyCommander(2);

        IReadOnlyList<Unit> pool = CommanderScreening.FilterUnits(Attacker(), [commander]);

        Assert.Equal([commander.Id], pool.Select(unit => unit.Id));
    }

    [Fact]
    public void ACommanderHunterSeesPastTheScreen()
    {
        Unit commander = EnemyCommander(2);
        Unit guard = Enemy(3);

        IReadOnlyList<Unit> pool = CommanderScreening.FilterUnits(Attacker(TargetingPriority.CommanderHunter), [commander, guard]);

        Assert.Equal([commander.Id, guard.Id], pool.Select(unit => unit.Id));
    }
}
