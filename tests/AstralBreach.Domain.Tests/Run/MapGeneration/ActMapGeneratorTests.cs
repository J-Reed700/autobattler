using AstralBreach.Domain.Content;
using AstralBreach.Domain.Run;
using AstralBreach.Domain.Run.MapGeneration;

namespace AstralBreach.Domain.Tests.Run.MapGeneration;

/// <summary>
/// ActMapGenerator: a seed always gives the same map, other seeds and acts give others, every map keeps the playable-map
/// rules and draws only its act's encounters, and a validator nothing can pass, or a number that is no act, is refused.
/// </summary>
public sealed class ActMapGeneratorTests
{
    private static readonly IReadOnlyList<EncounterDefinition> TestEncounters = GeneratorTestContent.Encounters;
    private static readonly IReadOnlyList<AnomalyEventDefinition> TestEvents = GeneratorTestContent.Events;

    public static TheoryData<int, ulong> ActsAndSeeds()
    {
        var actsAndSeeds = new TheoryData<int, ulong>();
        for (int act = 1; act <= 3; act++)
        {
            for (ulong seed = 1; seed <= 10; seed++)
            {
                actsAndSeeds.Add(act, seed);
            }
        }

        return actsAndSeeds;
    }

    [Fact]
    public void GenerateIsDeterministicForSameActAndSeed()
    {
        var generator = new ActMapGenerator(ActMapRuleValidator.ForPlayableMaps());

        ActMap mapA = generator.Generate(1, 0xCAFEBABE_12345678UL, TestEncounters, TestEvents, GeneratorTestContent.EmptyUnits);
        ActMap mapB = generator.Generate(1, 0xCAFEBABE_12345678UL, TestEncounters, TestEvents, GeneratorTestContent.EmptyUnits);

        Assert.Equal(mapA.ActNumber, mapB.ActNumber);
        Assert.Equal(mapA.TotalFloors, mapB.TotalFloors);
        Assert.Equal(mapA.LanesPerFloor, mapB.LanesPerFloor);
        Assert.Equal(mapA.BossNodeId, mapB.BossNodeId);
        Assert.Equal(mapA.Nodes.Count, mapB.Nodes.Count);

        for (int i = 0; i < mapA.Nodes.Count; i++)
        {
            MapNode a = mapA.Nodes[i];
            MapNode b = mapB.Nodes[i];

            Assert.Equal(a.Id, b.Id);
            Assert.Equal(a.Placement.Floor, b.Placement.Floor);
            Assert.Equal(a.Placement.Lane, b.Placement.Lane);
            Assert.Equal(a.NodeType, b.NodeType);
            Assert.Equal(a.Modifier, b.Modifier);
            Assert.Equal(a.Placement.JitterX, b.Placement.JitterX);
            Assert.Equal(a.Placement.JitterY, b.Placement.JitterY);
            Assert.Equal(a.EncounterId, b.EncounterId);
            Assert.Equal(a.EventId, b.EventId);
            Assert.Equal(a.NextNodeIds, b.NextNodeIds);
        }
    }

    [Fact]
    public void GenerateProducesDifferentMapsForDifferentSeedsOrActs()
    {
        var generator = new ActMapGenerator(ActMapRuleValidator.ForPlayableMaps());

        ActMap seed1Act1 = generator.Generate(1, 1001UL, GeneratorTestContent.MultiActEncounters, TestEvents, GeneratorTestContent.EmptyUnits);
        ActMap seed2Act1 = generator.Generate(1, 2002UL, GeneratorTestContent.MultiActEncounters, TestEvents, GeneratorTestContent.EmptyUnits);
        ActMap seed1Act2 = generator.Generate(2, 1001UL, GeneratorTestContent.MultiActEncounters, TestEvents, GeneratorTestContent.EmptyUnits);

        Assert.NotEqual(SerializeSignature(seed1Act1), SerializeSignature(seed2Act1));
        Assert.NotEqual(SerializeSignature(seed1Act1), SerializeSignature(seed1Act2));
    }

    [Fact]
    public void AllRulesHoldAcrossTwoHundredSeeds()
    {
        ActMapRuleValidator validator = ActMapRuleValidator.ForPlayableMaps();
        var generator = new ActMapGenerator(validator);

        for (ulong seed = 1; seed <= 200; seed++)
        {
            ActMap map = generator.Generate(1, seed, TestEncounters, TestEvents, GeneratorTestContent.EmptyUnits);
            ActMapValidationResult result = validator.Validate(map);

            Assert.True(
                result.IsValid,
                $"Seed {seed} failed validation: {string.Join("; ", result.Violations.Select(static v => $"{v.RuleName}: {v.Message}"))}");
            Assert.Empty(result.Violations);
        }
    }

    [Fact]
    public void GenerateThrowsInvalidOperationExceptionWhenValidatorCannotBeSatisfied()
    {
        var impossibleValidator = new ActMapRuleValidator([new AlwaysFailRule()]);
        var generator = new ActMapGenerator(impossibleValidator);

        InvalidOperationException ex = Assert.Throws<InvalidOperationException>(
            () => generator.Generate(1, 42UL, TestEncounters, TestEvents, GeneratorTestContent.EmptyUnits));

        Assert.Contains("AlwaysFail", ex.Message, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData(RunActs.First - 1)]
    [InlineData(RunActs.Total + 1)]
    public void GenerateRefusesANumberThatIsNoAct(int actNumber)
    {
        var generator = new ActMapGenerator(ActMapRuleValidator.ForPlayableMaps());

        ArgumentOutOfRangeException ex = Assert.Throws<ArgumentOutOfRangeException>(
            () => generator.Generate(actNumber, 42UL, TestEncounters, TestEvents, GeneratorTestContent.EmptyUnits));

        Assert.Equal("actNumber", ex.ParamName);
        Assert.StartsWith($"{actNumber} is not an act; {RunActs.PlayedRange}.", ex.Message, StringComparison.Ordinal);
    }

    [Theory]
    [MemberData(nameof(ActsAndSeeds))]
    public void GenerateIsolatesEncountersByActNumberAndSatisfiesAllRulesAcrossActs(int act, ulong seed)
    {
        ActMapRuleValidator validator = ActMapRuleValidator.ForPlayableMaps();
        var generator = new ActMapGenerator(validator);
        var byId = GeneratorTestContent.MultiActEncounters.ToDictionary(static e => e.Id);

        ActMap map = generator.Generate(act, seed, GeneratorTestContent.MultiActEncounters, TestEvents, GeneratorTestContent.EmptyUnits);
        Assert.Equal(act, map.ActNumber);

        ActMapValidationResult validation = validator.Validate(map);
        Assert.True(
            validation.IsValid,
            $"Act {act} seed {seed} failed validation: {string.Join("; ", validation.Violations.Select(static v => $"{v.RuleName}: {v.Message}"))}");

        foreach (MapNode node in map.Nodes)
        {
            if (node.EncounterId.HasValue)
            {
                EncounterDefinition encounter = byId[node.EncounterId.Value];
                Assert.Equal(act, encounter.ActNumber);
            }
        }
    }

    private static string SerializeSignature(ActMap map)
    {
        return string.Join(
            "|",
            map.Nodes.Select(static n =>
                $"{n.Id.Value}:{n.Placement.Floor}:{n.Placement.Lane}:{n.NodeType}:{n.Modifier}:{n.EncounterId?.Value}:{n.EventId?.Value}:[{string.Join(",", n.NextNodeIds.Select(static id => id.Value))}]"));
    }

    private sealed class AlwaysFailRule : IActMapRule
    {
        public string Name => "AlwaysFail";

        public void Validate(ActMap map, List<ActMapRuleViolation> violations)
        {
            violations.Add(new ActMapRuleViolation(Name, "Forced failure for orchestrator test."));
        }
    }
}
