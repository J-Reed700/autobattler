using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Combat.Policies;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Tests.Combat;

/// <summary>The tie-breaks of every targeting rule, the Bulwark taunt's order, and a priority no policy is mapped for.</summary>
public sealed class TargetingBoundaryTests
{
    private static PolicyUnitBuilder NewUnit(int id, Faction faction) => new(id, faction);

    private static int? Select(TargetingPriority priority, HexCoord actorPos, params PositionedUnit[] enemies)
    {
        Unit actor = NewUnit(99, Faction.Player).Targeting(priority).Build();
        return new TargetingPolicyResolver()
            .SelectTarget(TargetingContext.WithoutThreat(new PositionedUnit(actor, actorPos), enemies))
            ?.Target.Unit.Id.Value;
    }

    [Theory]
    [InlineData(TargetingPriority.Nearest)]
    [InlineData(TargetingPriority.Furthest)]
    public void EqualDistanceTargetsAreBrokenByLowestUnitId(TargetingPriority priority)
    {
        HexCoord actorPos = HexCoord.FromOffset(3, 2);
        Unit higherId = NewUnit(5, Faction.Enemy).Build();
        Unit lowerId = NewUnit(3, Faction.Enemy).Build();
        HexCoord posA = HexCoord.FromOffset(3, 0);
        HexCoord posB = HexCoord.FromOffset(3, 4);
        Assert.Equal(actorPos.DistanceTo(posA), actorPos.DistanceTo(posB));

        int? selected = Select(priority, actorPos, new PositionedUnit(higherId, posA), new PositionedUnit(lowerId, posB));

        Assert.Equal(lowerId.Id.Value, selected);
    }

    [Fact]
    public void LowestHpCountsShieldAsHealth()
    {
        Unit shielded = NewUnit(1, Faction.Enemy).WithHp(maxHp: 100, startingHp: 40).Build();
        shielded.AddShield(30);
        Assert.True(shielded.Shield > 0);
        Unit plain = NewUnit(2, Faction.Enemy).WithHp(maxHp: 100, startingHp: 50).Build();

        int? selected = Select(
            TargetingPriority.LowestHp,
            HexCoord.FromOffset(0, 2),
            new PositionedUnit(shielded, HexCoord.FromOffset(2, 2)),
            new PositionedUnit(plain, HexCoord.FromOffset(3, 2)));

        Assert.Equal(plain.Id.Value, selected);
    }

    [Fact]
    public void HighestManaTieGoesToNearerThenLowerId()
    {
        Unit Enemy(int id)
        {
            Unit unit = NewUnit(id, Faction.Enemy).WithMaxMana(100).Build();
            unit.AddMana(50);
            return unit;
        }

        HexCoord actorPos = HexCoord.FromOffset(0, 2);
        Assert.Equal(2, Select(TargetingPriority.HighestMana, actorPos, new(Enemy(1), HexCoord.FromOffset(3, 2)), new(Enemy(2), HexCoord.FromOffset(1, 2))));

        HexCoord midPos = HexCoord.FromOffset(3, 2);
        Assert.Equal(3, Select(TargetingPriority.HighestMana, midPos, new(Enemy(5), HexCoord.FromOffset(3, 0)), new(Enemy(3), HexCoord.FromOffset(3, 4))));

        // Neither is in reach, so the choice is not narrowed and distance alone separates them.
        Assert.Equal(2, Select(TargetingPriority.HighestMana, actorPos, new(Enemy(1), HexCoord.FromOffset(4, 2)), new(Enemy(2), HexCoord.FromOffset(3, 2))));
    }

    [Fact]
    public void LowestHpTieGoesToNearerThenLowerId()
    {
        Unit Enemy(int id) => NewUnit(id, Faction.Enemy).WithHp(100, 50).Build();

        HexCoord actorPos = HexCoord.FromOffset(0, 2);
        Assert.Equal(2, Select(TargetingPriority.LowestHp, actorPos, new(Enemy(1), HexCoord.FromOffset(3, 2)), new(Enemy(2), HexCoord.FromOffset(1, 2))));

        HexCoord midPos = HexCoord.FromOffset(3, 2);
        Assert.Equal(3, Select(TargetingPriority.LowestHp, midPos, new(Enemy(5), HexCoord.FromOffset(3, 0)), new(Enemy(3), HexCoord.FromOffset(3, 4))));

        // Neither is in reach, so the choice is not narrowed and distance alone separates them.
        Assert.Equal(2, Select(TargetingPriority.LowestHp, actorPos, new(Enemy(1), HexCoord.FromOffset(4, 2)), new(Enemy(2), HexCoord.FromOffset(3, 2))));
    }

    /// <summary>
    /// Both enemies are in reach; the one a basic attack kills (20 attack against 18 HP) is chosen over one nearer, or
    /// with less HP, that the attack only wounds.
    /// </summary>
    [Theory]
    [InlineData(TargetingPriority.Nearest)]
    [InlineData(TargetingPriority.LowestHp)]
    public void AnEnemyOneAttackKillsIsChosenFirst(TargetingPriority priority)
    {
        Unit armoured = NewUnit(1, Faction.Enemy).WithHp(100, 15).WithArmor(10).Build();
        Unit killable = NewUnit(2, Faction.Enemy).WithHp(100, 18).Build();
        Unit actor = NewUnit(99, Faction.Player).Targeting(priority).WithRange(2).WithAttack(20).Build();

        TargetSelection? selected = new TargetingPolicyResolver().SelectTarget(TargetingContext.WithoutThreat(
            new PositionedUnit(actor, HexCoord.FromOffset(0, 2)),
            [new PositionedUnit(armoured, HexCoord.FromOffset(1, 2)), new PositionedUnit(killable, HexCoord.FromOffset(2, 2))]));

        Assert.Equal(killable.Id, selected?.Target.Unit.Id);
    }

    [Fact]
    public void CommanderHunterTieGoesToNearerThenLowerId()
    {
        Unit Enemy(int id) => NewUnit(id, Faction.Enemy).OfClass(UnitClass.Commander).Build();

        HexCoord actorPos = HexCoord.FromOffset(0, 2);
        Assert.Equal(2, Select(TargetingPriority.CommanderHunter, actorPos, new(Enemy(1), HexCoord.FromOffset(3, 2)), new(Enemy(2), HexCoord.FromOffset(1, 2))));

        HexCoord midPos = HexCoord.FromOffset(3, 2);
        Assert.Equal(3, Select(TargetingPriority.CommanderHunter, midPos, new(Enemy(5), HexCoord.FromOffset(3, 0)), new(Enemy(3), HexCoord.FromOffset(3, 4))));
    }

    [Fact]
    public void TauntPicksTheNearerBulwarkThenTheLowerId()
    {
        Unit Bulwark(int id) => NewUnit(id, Faction.Enemy).Moving(MovementArchetype.Bulwark).Build();

        HexCoord actorPos = HexCoord.FromOffset(3, 2);
        Assert.Equal(2, Select(TargetingPriority.Furthest, actorPos, new(Bulwark(1), HexCoord.FromOffset(5, 2)), new(Bulwark(2), HexCoord.FromOffset(4, 2))));
        Assert.Equal(3, Select(TargetingPriority.Furthest, actorPos, new(Bulwark(5), HexCoord.FromOffset(3, 0)), new(Bulwark(3), HexCoord.FromOffset(3, 4))));
    }

    [Fact]
    public void UnmappedPriorityThrowsNamingIt()
    {
        PositionedUnit enemy = new(NewUnit(1, Faction.Enemy).Build(), HexCoord.FromOffset(5, 2));

        var thrown = Assert.Throws<ArgumentOutOfRangeException>(
            () => Select((TargetingPriority)999, HexCoord.FromOffset(0, 2), enemy));

        Assert.Contains("999", thrown.Message, StringComparison.Ordinal);
    }
}
