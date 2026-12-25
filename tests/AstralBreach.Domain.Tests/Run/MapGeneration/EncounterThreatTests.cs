using System.Collections.Immutable;
using System.Runtime.CompilerServices;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Content.Effects;
using AstralBreach.Domain.Content.Effects.Actions;
using AstralBreach.Domain.Content.Effects.Amounts;
using AstralBreach.Domain.Content.Effects.Parts;
using AstralBreach.Domain.Content.Effects.Targeting;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;
using AstralBreach.Domain.Run.MapGeneration;

namespace AstralBreach.Domain.Tests.Run.MapGeneration;

/// <summary>
/// EncounterThreat ranks encounters by tier-scaled body (HP, flat armor mitigation, DPS), active ability cadence and
/// exhaustive effect potency, and PhaseStalker pressure; Act 1 reserves its opening floors (through
/// <see cref="FloorRoleConstraintRule.EarlySkirmishLastFloor"/>) for the gentler half of its skirmishes.
/// </summary>
public sealed class EncounterThreatTests
{
    private static readonly UnitDefId GruntId = new("unit_grunt");
    private static readonly UnitDefId ArmoredGruntId = new("unit_armored_grunt");
    private static readonly UnitDefId StrikerId = new("unit_striker");
    private static readonly UnitDefId StalkerId = new("unit_stalker");
    private static readonly UnitDefId CasterId = new("unit_caster");
    private static readonly UnitDefId SummonerId = new("unit_summoner");
    private static readonly UnitDefId ArmoredSummonerId = new("unit_armored_summoner");
    private static readonly UnitDefId BruteId = new("unit_brute");

    private static readonly IReadOnlyDictionary<UnitDefId, UnitDefinition> Units = new Dictionary<UnitDefId, UnitDefinition>
    {
        [GruntId] = Unit(GruntId, maxHp: 50, attack: 6, haste: 1.0, MovementArchetype.Vanguard),
        [ArmoredGruntId] = WithArmor(Unit(ArmoredGruntId, maxHp: 50, attack: 6, haste: 1.0, MovementArchetype.Vanguard), armor: 5),
        [StrikerId] = Unit(StrikerId, maxHp: 50, attack: 16, haste: 1.2, MovementArchetype.Vanguard),
        [StalkerId] = Unit(StalkerId, maxHp: 50, attack: 6, haste: 1.0, MovementArchetype.PhaseStalker),
        [CasterId] = WithAbility(
            Unit(CasterId, maxHp: 50, attack: 6, haste: 1.0, MovementArchetype.Vanguard),
            flux: 12,
            new AbilityDefinition(
                new AbilityDefId("ab_blast"),
                "Blast",
                "Blasts enemies.",
                [new TargetedStep(new WithinRadiusSelector(TargetSide.Enemies, new HexPoint([HexAnchor.TargetHex], null), Radius: 1), [new DamageAction(DamageType.Flux, new FlatAmount(15))], [])])),
        [SummonerId] = WithAbility(
            Unit(SummonerId, maxHp: 50, attack: 6, haste: 1.0, MovementArchetype.Vanguard),
            flux: 0,
            new AbilityDefinition(
                new AbilityDefId("ab_summon"),
                "Summon",
                "Summons a grunt.",
                [new SummonStep(GruntId, Count: 1, new HexPoint([HexAnchor.SourceHex], null))])),
        [ArmoredSummonerId] = WithAbility(
            Unit(ArmoredSummonerId, maxHp: 50, attack: 6, haste: 1.0, MovementArchetype.Vanguard),
            flux: 0,
            new AbilityDefinition(
                new AbilityDefId("ab_armored_summon"),
                "Armored Summon",
                "Summons an armored grunt.",
                [new SummonStep(ArmoredGruntId, Count: 1, new HexPoint([HexAnchor.SourceHex], null))])),
        [BruteId] = Unit(BruteId, maxHp: 180, attack: 12, haste: 1.0, MovementArchetype.Vanguard),
    };

    [Fact]
    public void ScoreRisesWithHpArmorDpsStartingTierAbilitiesSummonsAndPhaseStalkerPressure()
    {
        EncounterDefinition grunt = Skirmish("enc_grunt", GruntId);
        EncounterDefinition armored = Skirmish("enc_armored", ArmoredGruntId);
        EncounterDefinition veteran = SkirmishAtTier("enc_veteran", PromotionTiers.Veteran, GruntId);
        EncounterDefinition striker = Skirmish("enc_striker", StrikerId);
        EncounterDefinition stalker = Skirmish("enc_stalker", StalkerId);
        EncounterDefinition caster = Skirmish("enc_caster", CasterId);
        EncounterDefinition summoner = Skirmish("enc_summoner", SummonerId);
        EncounterDefinition armoredSummoner = Skirmish("enc_armored_summoner", ArmoredSummonerId);
        EncounterDefinition brute = Skirmish("enc_brute", BruteId);

        double baseScore = EncounterThreat.Score(grunt, Units);
        Assert.True(EncounterThreat.Score(armored, Units) > baseScore);
        Assert.True(EncounterThreat.Score(veteran, Units) > baseScore);
        Assert.True(EncounterThreat.Score(striker, Units) > baseScore);
        Assert.True(EncounterThreat.Score(stalker, Units) > baseScore);
        Assert.True(EncounterThreat.Score(caster, Units) > baseScore);
        Assert.True(EncounterThreat.Score(summoner, Units) > baseScore);
        Assert.True(EncounterThreat.Score(armoredSummoner, Units) > EncounterThreat.Score(summoner, Units));
        Assert.True(EncounterThreat.Score(brute, Units) > baseScore);
    }

    [Fact]
    public void TargetMultipliersRankAreaAboveAdjacentAboveSingleTarget()
    {
        double area = EncounterThreat.TargetMultiplier(new WithinRadiusSelector(TargetSide.Enemies, new HexPoint([HexAnchor.TargetHex], null), Radius: 1));
        double all = EncounterThreat.TargetMultiplier(new AllSelector(TargetSide.Enemies));
        double line = EncounterThreat.TargetMultiplier(new HexLineSelector(TargetSide.Enemies, Reach: 3));
        double adjacent = EncounterThreat.TargetMultiplier(new AdjacentSelector(TargetSide.Enemies, new HexPoint([HexAnchor.SourceHex], null)));
        double single = EncounterThreat.TargetMultiplier(new PrimaryTargetSelector());

        Assert.Equal(area, all);
        Assert.Equal(area, line);
        Assert.True(area > adjacent);
        Assert.True(adjacent > single);
        Assert.Equal(1.0, single);
    }

    [Fact]
    public void ActionPotencyRanksOffenseAboveDisruptionAboveSupportAboveRemoval()
    {
        double offense = EncounterThreat.ActionPotency(new DamageAction(DamageType.Flux, new FlatAmount(10)));
        double sacrifice = EncounterThreat.ActionPotency(new SacrificeAction(CommanderHeal: 5, DamageType.Flux, new FlatAmount(12)));
        double disruption = EncounterThreat.ActionPotency(new ApplyStatusAction(StatusType.Blight, Stacks: 2));
        double drain = EncounterThreat.ActionPotency(new DrainManaAction(15));
        double support = EncounterThreat.ActionPotency(new GrantShieldAction(new FlatAmount(15)));
        double grantMana = EncounterThreat.ActionPotency(new GrantManaAction(15));
        double removal = EncounterThreat.ActionPotency(new DespawnAction());

        Assert.Equal(offense, sacrifice);
        Assert.Equal(disruption, drain);
        Assert.Equal(support, grantMana);
        Assert.True(offense > disruption);
        Assert.True(disruption > support);
        Assert.True(support > removal);
        Assert.Equal(0.0, removal);
    }

    [Fact]
    public void PolarityStepScoresBetweenItsBranches()
    {
        var damageStep = new TargetedStep(new PrimaryTargetSelector(), [new DamageAction(DamageType.Kinetic, new FlatAmount(10))], []);
        var shieldStep = new TargetedStep(new SelfSelector(), [new GrantShieldAction(new FlatAmount(10))], []);
        double damageScore = EncounterThreat.StepPotency(damageStep, Units);
        double shieldScore = EncounterThreat.StepPotency(shieldStep, Units);
        double mixedScore = EncounterThreat.StepPotency(new PolarityStep(damageStep, shieldStep), Units);
        double reversedScore = EncounterThreat.StepPotency(new PolarityStep(shieldStep, damageStep), Units);
        double uniformScore = EncounterThreat.StepPotency(new PolarityStep(damageStep, damageStep), Units);

        Assert.True(mixedScore > shieldScore && mixedScore < damageScore);
        Assert.Equal(mixedScore, reversedScore);
        Assert.Equal(damageScore, uniformScore);
    }

    [Fact]
    public void NonCombatEconomyAndDeckStepsScoreZeroPotency()
    {
        EffectStep[] nonCombatSteps =
        [
            new BankEnergyStep(1),
            new DrawCardsStep(1),
            new GainConduitStep(1),
            new GainEmbersStep(1),
            new GrantEnergyStep(1),
            new PayCommanderHealthStep(1),
            new ShiftPolarityStep(1)
        ];

        foreach (EffectStep step in nonCombatSteps)
        {
            Assert.Equal(0.0, EncounterThreat.StepPotency(step, Units));
        }
    }

    [Fact]
    public void ForgingScoresNoThreatBecauseAnEnemyForgeBuildsNothing() =>
        Assert.Equal(0.0, EncounterThreat.StepPotency(new ForgeConstructStep(GruntId, AttackBonus: 5, MaxHpBonus: 10, ShieldBonus: 18), Units));

    [Fact]
    public void EncounterThreatClassifiesEveryEffectStepSelectorAndAction()
    {
        Type[] effectTypes = [.. typeof(EffectPart).Assembly.GetTypes().Where(static type => !type.IsAbstract)];
        Type[] selectors = [.. effectTypes.Where(static type => type.IsAssignableTo(typeof(TargetSelector)))];
        Type[] actions = [.. effectTypes.Where(static type => type.IsAssignableTo(typeof(UnitAction)))];
        Type[] steps = [.. effectTypes.Where(static type => type.IsAssignableTo(typeof(EffectStep)))];

        Assert.NotEmpty(selectors);
        Assert.NotEmpty(actions);
        Assert.NotEmpty(steps);

        foreach (Type selectorType in selectors)
        {
            var selector = (TargetSelector)RuntimeHelpers.GetUninitializedObject(selectorType);
            Assert.True(EncounterThreat.TargetMultiplier(selector) >= 1.0);
        }

        foreach (Type actionType in actions)
        {
            var action = (UnitAction)RuntimeHelpers.GetUninitializedObject(actionType);
            Assert.True(EncounterThreat.ActionPotency(action) >= 0.0);
        }

        foreach (Type stepType in steps)
        {
            Assert.True(EncounterThreat.StepPotency(SampleStepFor(stepType), Units) >= 0.0);
        }

        Assert.Throws<NotSupportedException>(() => EncounterThreat.StepPotency(new UnknownStep(), Units));
        Assert.Throws<NotSupportedException>(() => EncounterThreat.TargetMultiplier(new UnknownSelector()));
        Assert.Throws<NotSupportedException>(() => EncounterThreat.ActionPotency(new UnknownAction()));
    }

    private static EffectStep SampleStepFor(Type stepType) => stepType switch
    {
        _ when stepType == typeof(SummonStep) => new SummonStep(GruntId, Count: 1, new HexPoint([HexAnchor.SourceHex], null)),
        _ when stepType == typeof(TargetedStep) => new TargetedStep(new PrimaryTargetSelector(), [], []),
        _ when stepType == typeof(PolarityStep) => new PolarityStep(new DrawCardsStep(1), new DrawCardsStep(1)),
        _ => (EffectStep)RuntimeHelpers.GetUninitializedObject(stepType)
    };

    [Fact]
    public void ScoreThrowsWhenASpawnOrSummonNamesAnUnknownUnit()
    {
        EncounterDefinition broken = Skirmish("enc_broken", new UnitDefId("unit_missing"));

        InvalidOperationException error = Assert.Throws<InvalidOperationException>(() => EncounterThreat.Score(broken, Units));
        Assert.Contains("unit_missing", error.Message, StringComparison.Ordinal);

        var badSummonerId = new UnitDefId("unit_bad_summoner");
        var withBadSummon = new Dictionary<UnitDefId, UnitDefinition>(Units)
        {
            [badSummonerId] = WithAbility(
                Unit(badSummonerId, maxHp: 50, attack: 6, haste: 1.0, MovementArchetype.Vanguard),
                flux: 0,
                new AbilityDefinition(
                    new AbilityDefId("ab_bad_summon"),
                    "Bad Summon",
                    "Missing.",
                    [new SummonStep(new UnitDefId("unit_ghost"), Count: 1, new HexPoint([HexAnchor.SourceHex], null))]))
        };
        InvalidOperationException summonError = Assert.Throws<InvalidOperationException>(
            () => EncounterThreat.Score(Skirmish("enc_bad_summon", badSummonerId), withBadSummon));
        Assert.Contains("unit_ghost", summonError.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void ActOneDrawsOpeningFloorsOnlyFromTheGentlerHalfOfItsSkirmishes()
    {
        var generator = new ActMapGenerator(ActMapRuleValidator.ForPlayableMaps());
        EncounterDefinition[] encounters =
        [
            Skirmish("sk_easy_1", GruntId),
            Skirmish("sk_easy_2", GruntId, GruntId),
            Skirmish("sk_hard_1", BruteId, StrikerId),
            Skirmish("sk_hard_2", BruteId, StalkerId, StalkerId),
            new(new EncounterDefId("el_1"), "Elite", [], BattlefieldLayout.Standard7x6, EncounterTier.Elite, ActNumber: 1),
            new(new EncounterDefId("bo_1"), "Boss", [], BattlefieldLayout.Standard7x6, EncounterTier.Boss, ActNumber: 1),
        ];
        ImmutableHashSet<EncounterDefId> gentle = [new("sk_easy_1"), new("sk_easy_2")];
        ImmutableHashSet<EncounterDefId> hard = [new("sk_hard_1"), new("sk_hard_2")];
        bool sawHardLater = false;

        for (ulong seed = 1; seed <= 25; seed++)
        {
            ActMap map = generator.Generate(RunActs.First, seed, encounters, GeneratorTestContent.Events, Units);
            foreach (MapNode node in map.Nodes.Where(static n => n.NodeType == MapNodeType.Skirmish))
            {
                if (node.Placement.Floor <= FloorRoleConstraintRule.EarlySkirmishLastFloor)
                {
                    Assert.Contains(node.EncounterId!.Value, gentle);
                }
                else if (hard.Contains(node.EncounterId!.Value))
                {
                    sawHardLater = true;
                }
            }
        }

        Assert.True(sawHardLater, "Later Act 1 floors should still draw from the harder skirmishes.");
    }

    [Fact]
    public void LaterActsDoNotSplitTheirSkirmishPool()
    {
        EncounterDefinition[] actTwo =
        [
            Skirmish("a2_easy", GruntId) with { ActNumber = 2 },
            Skirmish("a2_hard", BruteId, StalkerId) with { ActNumber = 2 },
            new(new EncounterDefId("a2_el"), "Elite", [], BattlefieldLayout.Standard7x6, EncounterTier.Elite, ActNumber: 2),
            new(new EncounterDefId("a2_bo"), "Boss", [], BattlefieldLayout.Standard7x6, EncounterTier.Boss, ActNumber: 2),
        ];

        EncounterPools pools = EncounterPools.For(2, actTwo, Units);

        Assert.Empty(pools.EarlySkirmishes);
        Assert.Equal(2, pools.Skirmishes.Length);
    }

    private static EncounterDefinition Skirmish(string id, params UnitDefId[] units) =>
        SkirmishAtTier(id, PromotionTiers.Base, units);

    private static EncounterDefinition SkirmishAtTier(string id, int startingTier, params UnitDefId[] units) =>
        new(
            new EncounterDefId(id),
            id,
            [.. units.Select(u => new EnemySpawnSpec(u, 0, 0, startingTier))],
            BattlefieldLayout.Standard7x6,
            EncounterTier.Skirmish,
            ActNumber: 1);

    private static UnitDefinition Unit(UnitDefId id, int maxHp, int attack, double haste, MovementArchetype movement) =>
        new(
            id,
            id.Value,
            new UnitProfile(UnitClass.Champion, movement, TargetingPriority.Nearest, [], UnitFootprint.Single),
            new UnitStats(maxHp, new UnitOffense(attack, Flux: 0, haste, CritChance: 0, CritMultiplier: 1.5), Armor: 0, new UnitMana(100, 0), Leech: 0, Range: 1, MoveTicks: 10),
            Reforming: false,
            new UnitKit([]));

    private static UnitDefinition WithArmor(UnitDefinition unit, int armor) =>
        unit with { BaseStats = unit.BaseStats with { Armor = armor } };

    private static UnitDefinition WithAbility(UnitDefinition unit, int flux, AbilityDefinition ability) =>
        unit with
        {
            BaseStats = unit.BaseStats with
            {
                Offense = unit.BaseStats.Offense with { Flux = flux },
                Mana = new UnitMana(100, 5)
            },
            Kit = unit.Kit with { ActiveAbility = ability }
        };

    private sealed record UnknownStep : EffectStep;

    private sealed record UnknownSelector : TargetSelector;

    private sealed record UnknownAction : UnitAction;
}
