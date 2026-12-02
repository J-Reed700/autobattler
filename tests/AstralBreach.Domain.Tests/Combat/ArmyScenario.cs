using AstralBreach.Domain.Combat.Abilities;
using AstralBreach.Domain.Combat.Abilities.Execution;
using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Tests.Combat;

/// <summary>
/// Two allies and two shielded enemies on a mini battlefield; ally 1 is wounded, blighted and frozen, so each effect
/// test starts from the same board.
/// </summary>
internal sealed class ArmyScenario
{
    private ArmyScenario(MiniCombatContext context, Unit ally1, Unit ally2, Unit enemy1, Unit enemy2)
    {
        Context = context;
        Ally1 = ally1;
        Ally2 = ally2;
        Enemy1 = enemy1;
        Enemy2 = enemy2;
    }

    public MiniCombatContext Context { get; }
    public Unit Ally1 { get; }
    public Unit Ally2 { get; }
    public Unit Enemy1 { get; }
    public Unit Enemy2 { get; }
    public EffectExecutor Executor { get; } = new();

    public static ArmyScenario Create()
    {
        var ctx = new MiniCombatContext();
        Unit ally1 = ctx.AddUnit(1, Faction.Player, HexCoord.FromOffset(0, 2));
        Unit ally2 = ctx.AddUnit(2, Faction.Player, HexCoord.FromOffset(1, 2));
        Unit enemy1 = ctx.AddUnit(3, Faction.Enemy, HexCoord.FromOffset(4, 2));
        Unit enemy2 = ctx.AddUnit(4, Faction.Enemy, HexCoord.FromOffset(5, 2));

        enemy1.AddShield(40);
        enemy2.AddShield(25);
        ally1.Statuses.AddStacks(StatusType.Blight, 4);
        ally1.Statuses.AddStacks(StatusType.Stasis, 10);
        Assert.True(ally1.Statuses.IsFrozen);
        ally1.ApplyDamage(30, DamageType.True);

        return new ArmyScenario(ctx, ally1, ally2, enemy1, enemy2);
    }

    public EffectContext ContextFor(Unit source, Unit? primaryTarget = null) =>
        new(Context, source, Faction.Player, primaryTarget, null, null, 0);
}
