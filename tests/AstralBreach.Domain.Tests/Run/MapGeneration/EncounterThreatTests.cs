using System.Collections.Immutable;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;
using AstralBreach.Domain.Run.MapGeneration;

namespace AstralBreach.Domain.Tests.Run.MapGeneration;

/// <summary>
/// EncounterThreat ranks encounters by enemy HP, DPS and PhaseStalker pressure, and Act 1 reserves Floors 0–2 for the
/// gentler half of its skirmishes so early floors never roll the act's sharpest spikes.
/// </summary>
public sealed class EncounterThreatTests
{
    private static readonly UnitDefId GruntId = new("unit_grunt");
    private static readonly UnitDefId StrikerId = new("unit_striker");
    private static readonly UnitDefId StalkerId = new("unit_stalker");
    private static readonly UnitDefId BruteId = new("unit_brute");

    private static readonly IReadOnlyDictionary<UnitDefId, UnitDefinition> Units = new Dictionary<UnitDefId, UnitDefinition>
    {
        [GruntId] = Unit(GruntId, maxHp: 50, attack: 6, haste: 1.0, MovementArchetype.Vanguard),
        [StrikerId] = Unit(StrikerId, maxHp: 50, attack: 16, haste: 1.2, MovementArchetype.Vanguard),
        [StalkerId] = Unit(StalkerId, maxHp: 50, attack: 6, haste: 1.0, MovementArchetype.PhaseStalker),
        [BruteId] = Unit(BruteId, maxHp: 180, attack: 12, haste: 1.0, MovementArchetype.Vanguard),
    };

    [Fact]
    public void ScoreRisesWithHigherHpHigherDpsAndPhaseStalkerPressure()
    {
        EncounterDefinition grunt = Skirmish("enc_grunt", GruntId);
        EncounterDefinition striker = Skirmish("enc_striker", StrikerId);
        EncounterDefinition stalker = Skirmish("enc_stalker", StalkerId);
        EncounterDefinition brute = Skirmish("enc_brute", BruteId);

        Assert.True(EncounterThreat.Score(striker, Units) > EncounterThreat.Score(grunt, Units));
        Assert.True(EncounterThreat.Score(stalker, Units) > EncounterThreat.Score(grunt, Units));
        Assert.True(EncounterThreat.Score(brute, Units) > EncounterThreat.Score(grunt, Units));
    }

    [Fact]
    public void ScoreThrowsWhenASpawnNamesAnUnknownUnit()
    {
        EncounterDefinition broken = Skirmish("enc_broken", new UnitDefId("unit_missing"));

        InvalidOperationException error = Assert.Throws<InvalidOperationException>(() => EncounterThreat.Score(broken, Units));

        Assert.Contains("unit_missing", error.Message, StringComparison.Ordinal);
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
        new(
            new EncounterDefId(id),
            id,
            [.. units.Select(static u => new EnemySpawnSpec(u, 0, 0, PromotionTiers.Base))],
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
}
