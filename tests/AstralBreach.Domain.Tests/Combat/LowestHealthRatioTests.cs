using AstralBreach.Domain.Combat.Abilities;
using AstralBreach.Domain.Combat.Abilities.Execution;
using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Content.Effects;
using AstralBreach.Domain.Content.Effects.Actions;
using AstralBreach.Domain.Content.Effects.Amounts;
using AstralBreach.Domain.Content.Effects.Targeting;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Tests.Combat;

/// <summary>
/// The two support effects the paused work named heal_lowest_hp_ally and grant_shield_lowest_hp_ally: a heal, or a
/// shield, on the ally with the lowest share of its Max HP left. The caster, unit 1, counts as one of its allies. Equal
/// shares go to the lower ID, so an ally at full HP is chosen only when none is hurt; shield never counts, and an
/// enemy, however hurt, is never chosen.
/// </summary>
public sealed class LowestHealthRatioTests
{
    private const int Amount = 10;
    private const string Heal = "heal";
    private const string Shield = "shield";

    public static TheoryData<string> Supports => [Heal, Shield];

    /// <summary>Unit 3 has more HP left than unit 2, but the smaller share of its Max HP.</summary>
    [Theory]
    [MemberData(nameof(Supports))]
    public void TheAllyWithTheSmallestShareOfItsMaxHpIsChosenNotTheOneWithTheLeastHp(string support)
    {
        var battle = new MiniCombatContext();
        Unit caster = battle.AddUnit(1, Faction.Player, HexCoord.FromOffset(0, 0));
        Unit fewestHp = Hurt(battle.AddUnit(2, Faction.Player, HexCoord.FromOffset(0, 1)), 40);
        Unit smallestShare = Hurt(battle.AddUnit(3, Faction.Player, HexCoord.FromOffset(0, 2), maxHp: 200), 100);

        Assert.Same(smallestShare, Supported(battle, caster, support, caster, fewestHp, smallestShare));
    }

    /// <summary>Unit 2 is at 100 of 200 and unit 3 at 50 of 100: an equal share, so the lower ID.</summary>
    [Theory]
    [MemberData(nameof(Supports))]
    public void OfTwoAlliesWithAnEqualShareTheLowerIdIsChosen(string support)
    {
        var battle = new MiniCombatContext();
        Unit caster = battle.AddUnit(1, Faction.Player, HexCoord.FromOffset(0, 0));
        Unit lowerId = Hurt(battle.AddUnit(2, Faction.Player, HexCoord.FromOffset(0, 1), maxHp: 200), 100);
        Unit higherId = Hurt(battle.AddUnit(3, Faction.Player, HexCoord.FromOffset(0, 2)), 50);

        Assert.Same(lowerId, Supported(battle, caster, support, caster, lowerId, higherId));
    }

    [Theory]
    [MemberData(nameof(Supports))]
    public void TheCasterIsChosenWhenItIsTheMostHurt(string support)
    {
        var battle = new MiniCombatContext();
        Unit caster = Hurt(battle.AddUnit(1, Faction.Player, HexCoord.FromOffset(0, 0)), 60);
        Unit ally = Hurt(battle.AddUnit(2, Faction.Player, HexCoord.FromOffset(0, 1)), 30);

        Assert.Same(caster, Supported(battle, caster, support, caster, ally));
    }

    /// <summary>A shield does not count against a unit's share: unit 2's 50 Shield leaves it the most hurt.</summary>
    [Theory]
    [MemberData(nameof(Supports))]
    public void AnEnemyOrAShieldNeverChangesWhichAllyIsChosen(string support)
    {
        var battle = new MiniCombatContext();
        Unit caster = battle.AddUnit(1, Faction.Player, HexCoord.FromOffset(0, 0));
        Unit shielded = Hurt(battle.AddUnit(2, Faction.Player, HexCoord.FromOffset(0, 1)), 40);
        shielded.AddShield(50);
        Unit hurt = Hurt(battle.AddUnit(3, Faction.Player, HexCoord.FromOffset(0, 2)), 30);
        Unit enemy = Hurt(battle.AddUnit(4, Faction.Enemy, HexCoord.FromOffset(6, 0)), 90);

        Assert.Same(shielded, Supported(battle, caster, support, caster, shielded, hurt, enemy));
    }

    /// <summary>
    /// With every ally at full HP the lowest ID is chosen, here the caster: a shield shows it, as a heal on a unit at
    /// full HP has nothing to restore.
    /// </summary>
    [Fact]
    public void WithNoAllyHurtTheShieldGoesToTheLowestIdTheCaster()
    {
        var battle = new MiniCombatContext();
        Unit caster = battle.AddUnit(1, Faction.Player, HexCoord.FromOffset(0, 0));
        Unit ally = battle.AddUnit(2, Faction.Player, HexCoord.FromOffset(0, 1));

        Assert.Same(caster, Supported(battle, caster, Shield, caster, ally));
    }

    /// <summary>With every other ally whole, the one hurt ally is chosen however lightly it is hurt.</summary>
    [Fact]
    public void ALightlyHurtAllyIsChosenOverAlliesAtFullHp()
    {
        var battle = new MiniCombatContext();
        Unit caster = battle.AddUnit(1, Faction.Player, HexCoord.FromOffset(0, 0));
        Unit whole = battle.AddUnit(2, Faction.Player, HexCoord.FromOffset(0, 1));
        Unit grazed = Hurt(battle.AddUnit(3, Faction.Player, HexCoord.FromOffset(0, 2)), 1);

        Assert.Same(grazed, Supported(battle, caster, Shield, caster, whole, grazed));
    }

    private static Unit Hurt(Unit unit, int damage)
    {
        unit.ApplyDamage(damage, DamageType.True);
        return unit;
    }

    /// <summary>Runs <paramref name="support"/> from <paramref name="caster"/> and returns the one unit of <paramref name="units"/> it reached.</summary>
    private static Unit Supported(MiniCombatContext battle, Unit caster, string support, params Unit[] units)
    {
        Dictionary<Unit, (int Hp, int Shield)> before = units.ToDictionary(unit => unit, unit => (unit.CurrentHp, unit.Shield));
        UnitAction action = support == Heal
            ? new HealAction(new FluxScaledAmount(Amount, 0.0))
            : new GrantShieldAction(new FluxScaledAmount(Amount, 0.0));
        var step = new TargetedStep(new LowestHealthRatioSelector(TargetSide.Allies), [action], []);

        new EffectExecutor().Execute(
            [step],
            new EffectContext(Battle: battle, SourceUnit: caster, SourceFaction: caster.Faction, PrimaryTarget: null, TargetHex: null, SourceHex: null, XValue: 0));

        Unit reached = Assert.Single(units, unit => (unit.CurrentHp, unit.Shield) != before[unit]);
        Assert.Equal(before[reached].Hp + (support == Heal ? Amount : 0), reached.CurrentHp);
        Assert.Equal(before[reached].Shield + (support == Shield ? Amount : 0), reached.Shield);
        return reached;
    }
}
