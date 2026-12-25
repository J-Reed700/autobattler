using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Combat.Policies;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Content.Effects;
using AstralBreach.Domain.Content.Effects.Actions;
using AstralBreach.Domain.Content.Effects.Amounts;
using AstralBreach.Domain.Content.Effects.Targeting;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Tests.Combat;

/// <summary>
/// Where a caster aims a splash or a beam (most enemies caught, then its default target, then the nearer, then the lower
/// ID, a large enemy caught by any hex it covers), and whether a heal or cleanse is worth casting: only when a unit it
/// could reach is hurt or afflicted, the caster counted, judged on the step a polarity step resolves to.
/// </summary>
public sealed class AbilityTacticsTests
{
    private static readonly HexCoord CasterHex = HexCoord.FromOffset(0, 2);

    private static PolicyUnitBuilder NewUnit(int id, Faction faction) => new(id, faction);

    private static AbilityDefinition Ability(TargetSelector selector, params UnitAction[] actions) =>
        new(new AbilityDefId("ab_tactics_test"), "Tactics Test", "d", [new TargetedStep(selector, actions, [])]);

    /// <summary>A splash on the struck hex alone, so every enemy it can aim at catches exactly one.</summary>
    private static AbilityDefinition PinpointSplash { get; } =
        Ability(new WithinRadiusSelector(TargetSide.Enemies, new HexPoint([HexAnchor.TargetHex], null), 0));

    private static PositionedUnit Caster(int range) => new(NewUnit(1, Faction.Player).WithRange(range).Build(), CasterHex);

    private static PositionedUnit Enemy(int id, int col, int row) => new(NewUnit(id, Faction.Enemy).Build(), HexCoord.FromOffset(col, row));

    private static UnitId Aim(AbilityDefinition ability, PositionedUnit caster, PositionedUnit defaultTarget, params PositionedUnit[] enemies) =>
        AbilityTactics.ChooseCastTarget(ability, new AbilityCastContext(caster, enemies, [], BattlePolarity.Solar), defaultTarget).Unit.Id;

    [Fact]
    public void OfAimsThatCatchAsManyTheDefaultTargetIsKeptOverANearerLowerId()
    {
        PositionedUnit near = Enemy(2, 1, 2);
        PositionedUnit defaultTarget = Enemy(5, 3, 2);

        Assert.Equal(defaultTarget.Unit.Id, Aim(PinpointSplash, Caster(4), defaultTarget, near, defaultTarget));
    }

    [Fact]
    public void OfAimsThatCatchAsManyWithoutTheDefaultTargetTheNearerIsTaken()
    {
        PositionedUnit nearer = Enemy(5, 1, 2);
        PositionedUnit outOfReachDefault = Enemy(7, 6, 2);

        Assert.Equal(nearer.Unit.Id, Aim(PinpointSplash, Caster(4), outOfReachDefault, Enemy(2, 3, 2), nearer, outOfReachDefault));
    }

    [Fact]
    public void OfAimsThatCatchAsManyAtTheSameDistanceTheLowerIdIsTaken()
    {
        var caster = new PositionedUnit(NewUnit(1, Faction.Player).WithRange(2).Build(), HexCoord.FromOffset(3, 2));
        PositionedUnit higherId = Enemy(5, 3, 0);
        PositionedUnit lowerId = Enemy(3, 3, 4);
        Assert.Equal(caster.DistanceTo(higherId), caster.DistanceTo(lowerId));

        Assert.Equal(lowerId.Unit.Id, Aim(PinpointSplash, caster, Enemy(9, 6, 5), higherId, lowerId));
    }

    // The beam along row 2 crosses (2,2) and (3,2), which the large enemy anchored off the row at (2,3) covers, so aiming
    // at the far enemy catches two; aimed at the default target it would catch one.
    [Fact]
    public void ABeamCatchesALargeEnemyThroughAnyHexItCovers()
    {
        PositionedUnit large = new(NewUnit(4, Faction.Enemy).WithFootprint(UnitFootprint.ColossalDiamond).Build(), HexCoord.FromOffset(2, 3));
        Assert.Contains(HexCoord.FromOffset(2, 2), large.OccupiedHexes);
        PositionedUnit far = Enemy(3, 4, 2);
        PositionedUnit defaultTarget = Enemy(2, 1, 0);
        var beam = Ability(new HexLineSelector(TargetSide.Enemies, 4));

        Assert.Equal(far.Unit.Id, Aim(beam, Caster(4), defaultTarget, defaultTarget, large, far));
    }

    [Fact]
    public void AHealIsWorthCastingWhenOnlyTheCasterIsHurt()
    {
        var caster = new PositionedUnit(NewUnit(1, Faction.Player).WithHp(100, 60).Build(), CasterHex);
        PositionedUnit ally = new(NewUnit(2, Faction.Player).Build(), HexCoord.FromOffset(1, 2));

        Assert.True(AbilityTactics.ShouldCast(
            Ability(new AllSelector(TargetSide.Allies), new HealAction(new FlatAmount(10))),
            new AbilityCastContext(caster, [], [ally], BattlePolarity.Solar)));
    }

    [Fact]
    public void ASelfHealIsNotWorthCastingForAHurtAlly()
    {
        PositionedUnit caster = Caster(1);
        PositionedUnit hurtAlly = new(NewUnit(2, Faction.Player).WithHp(100, 10).Build(), HexCoord.FromOffset(1, 2));

        Assert.False(AbilityTactics.ShouldCast(
            Ability(new SelfSelector(), new HealAction(new FlatAmount(10))),
            new AbilityCastContext(caster, [], [hurtAlly], BattlePolarity.Solar)));
    }

    [Theory]
    [InlineData(2, true)]
    [InlineData(3, false)]
    public void AHealAroundTheCasterIsWorthCastingForAHurtAllyAtItsRadiusButNotBeyond(int allyCol, bool worthCasting)
    {
        PositionedUnit hurtAlly = new(NewUnit(2, Faction.Player).WithHp(100, 10).Build(), HexCoord.FromOffset(allyCol, 2));
        var aroundCaster = new WithinRadiusSelector(TargetSide.Allies, new HexPoint([HexAnchor.SourceHex], null), 2);

        Assert.Equal(worthCasting, AbilityTactics.ShouldCast(
            Ability(aroundCaster, new HealAction(new FlatAmount(10))),
            new AbilityCastContext(Caster(1), [], [hurtAlly], BattlePolarity.Solar)));
    }

    /// <summary>
    /// Stasis that reaches the freeze threshold is spent freezing the ally, which is left bearing no stacks of anything;
    /// a cleanse is still worth casting on it.
    /// </summary>
    [Fact]
    public void ACleanseIsWorthCastingForAnAllyFrozenWithNoStacksLeft()
    {
        Unit frozen = NewUnit(2, Faction.Player).Build();
        frozen.AddStatusStacks(StatusType.Stasis, StatusContainer.StasisFreezeThreshold);
        Assert.True(frozen.Statuses.IsFrozen);
        Assert.Empty(frozen.Statuses.AllStacks);

        Assert.True(AbilityTactics.ShouldCast(
            Ability(new AllSelector(TargetSide.Allies), new CleanseAction()),
            new AbilityCastContext(Caster(1), [], [new PositionedUnit(frozen, HexCoord.FromOffset(1, 2))], BattlePolarity.Solar)));
    }

    /// <summary>
    /// A polarity step may hold another. Both levels resolve, under Solar to a self heal for an unhurt caster, not worth
    /// casting, and under Umbral to a strike, which always is.
    /// </summary>
    [Theory]
    [InlineData(BattlePolarity.Solar, false)]
    [InlineData(BattlePolarity.Umbral, true)]
    public void ANestedPolarityStepIsJudgedByTheStepItResolvesTo(BattlePolarity polarity, bool worthCasting)
    {
        var selfHeal = new TargetedStep(new SelfSelector(), [new HealAction(new FlatAmount(10))], []);
        var strike = new TargetedStep(new PrimaryTargetSelector(), [new DamageAction(DamageType.Kinetic, new FlatAmount(10))], []);
        var inner = new PolarityStep(selfHeal, strike);
        var ability = new AbilityDefinition(new AbilityDefId("ab_nested_polarity"), "Nested Polarity", "d", [new PolarityStep(inner, inner)]);

        Assert.Equal(worthCasting, AbilityTactics.ShouldCast(ability, new AbilityCastContext(Caster(1), [Enemy(2, 1, 2)], [], polarity)));
    }

    [Fact]
    public void ACommanderHealIsSkippedWhenOnlyANonCommanderAllyIsHurt()
    {
        PositionedUnit caster = Caster(1);
        PositionedUnit healthyCommander = new(NewUnit(2, Faction.Player).OfClass(UnitClass.Commander).Build(), HexCoord.FromOffset(0, 1));
        PositionedUnit hurtAlly = new(NewUnit(3, Faction.Player).WithHp(100, 20).Build(), HexCoord.FromOffset(1, 2));

        Assert.False(AbilityTactics.ShouldCast(
            Ability(new CommanderSelector(), new HealAction(new FlatAmount(10))),
            new AbilityCastContext(caster, [], [healthyCommander, hurtAlly], BattlePolarity.Solar)));
    }

    [Fact]
    public void AnAdjacentAllyHealAroundCasterIsSkippedWhenOnlyTheCasterIsHurt()
    {
        var hurtCaster = new PositionedUnit(NewUnit(1, Faction.Player).WithHp(100, 20).Build(), CasterHex);
        PositionedUnit healthyAlly = new(NewUnit(2, Faction.Player).Build(), HexCoord.FromOffset(1, 2));
        var aroundCaster = new AdjacentSelector(TargetSide.Allies, new HexPoint([HexAnchor.SourceHex], null));

        Assert.False(AbilityTactics.ShouldCast(
            Ability(aroundCaster, new HealAction(new FlatAmount(10))),
            new AbilityCastContext(hurtCaster, [], [healthyAlly], BattlePolarity.Solar)));
    }

    [Fact]
    public void ATargetOrLowestHealthAllyHealIsSkippedWhenAllAlliesAreFull()
    {
        PositionedUnit caster = Caster(1);
        PositionedUnit healthyAlly = new(NewUnit(2, Faction.Player).Build(), HexCoord.FromOffset(1, 2));

        Assert.False(AbilityTactics.ShouldCast(
            Ability(new TargetOrLowestHealthSelector(TargetSide.Allies), new HealAction(new FlatAmount(10))),
            new AbilityCastContext(caster, [], [healthyAlly], BattlePolarity.Solar)));
    }

    [Fact]
    public void ATargetOrMostStacksAllyCleanseIsSkippedWhenNoAllyHasNegativeStatuses()
    {
        PositionedUnit caster = Caster(1);
        PositionedUnit cleanAlly = new(NewUnit(2, Faction.Player).Build(), HexCoord.FromOffset(1, 2));

        Assert.False(AbilityTactics.ShouldCast(
            Ability(new TargetOrMostStacksSelector(TargetSide.Allies, StatusType.Blight), new CleanseAction()),
            new AbilityCastContext(caster, [], [cleanAlly], BattlePolarity.Solar)));
    }

    [Fact]
    public void ANonCommanderAllyHealIsSkippedWhenOnlyTheCommanderCasterIsHurt()
    {
        var hurtCommander = new PositionedUnit(NewUnit(1, Faction.Player).OfClass(UnitClass.Commander).WithHp(100, 20).Build(), CasterHex);
        PositionedUnit healthyAlly = new(NewUnit(2, Faction.Player).Build(), HexCoord.FromOffset(1, 2));

        Assert.False(AbilityTactics.ShouldCast(
            Ability(new TargetNonCommanderAllySelector(), new HealAction(new FlatAmount(10))),
            new AbilityCastContext(hurtCommander, [], [healthyAlly], BattlePolarity.Solar)));
    }
}
