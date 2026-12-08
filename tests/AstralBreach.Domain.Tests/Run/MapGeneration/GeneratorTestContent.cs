using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;

namespace AstralBreach.Domain.Tests.Run.MapGeneration;

/// <summary>The encounters and events the generator tests fill their maps from.</summary>
internal static class GeneratorTestContent
{
    /// <summary>Three skirmishes, two elites and a boss, none tied to an act.</summary>
    public static IReadOnlyList<EncounterDefinition> Encounters { get; } =
    [
        new EncounterDefinition(new EncounterDefId("skirmish_1"), "Skirmish 1", [], BattlefieldLayout.Standard7x6, EncounterTier.Skirmish),
        new EncounterDefinition(new EncounterDefId("skirmish_2"), "Skirmish 2", [], BattlefieldLayout.Standard7x6, EncounterTier.Skirmish),
        new EncounterDefinition(new EncounterDefId("skirmish_3"), "Skirmish 3", [], BattlefieldLayout.Standard7x6, EncounterTier.Skirmish),
        new EncounterDefinition(new EncounterDefId("elite_1"), "Elite 1", [], BattlefieldLayout.Standard7x6, EncounterTier.Elite),
        new EncounterDefinition(new EncounterDefId("elite_2"), "Elite 2", [], BattlefieldLayout.Standard7x6, EncounterTier.Elite),
        new EncounterDefinition(new EncounterDefId("boss_1"), "Boss 1", [], BattlefieldLayout.Standard7x6, EncounterTier.Boss)
    ];

    public static IReadOnlyList<AnomalyEventDefinition> Events { get; } =
    [
        new AnomalyEventDefinition(
            new AnomalyEventDefId("anomaly_1"),
            "Void Altar",
            "An eerie altar.",
            [new AnomalyChoiceDefinition("Leave", "You move on.")]),
        new AnomalyEventDefinition(
            new AnomalyEventDefId("anomaly_2"),
            "Fractured Obelisk",
            "An ancient obelisk.",
            [new AnomalyChoiceDefinition("Study", "You learn nothing.")])
    ];

    /// <summary>Two skirmishes, an elite and a boss for each of acts 1 to 3.</summary>
    public static IReadOnlyList<EncounterDefinition> MultiActEncounters { get; } =
    [
        new EncounterDefinition(new EncounterDefId("a1_skirmish_1"), "A1 Skirmish 1", [], BattlefieldLayout.Standard7x6, EncounterTier.Skirmish, ActNumber: 1),
        new EncounterDefinition(new EncounterDefId("a1_skirmish_2"), "A1 Skirmish 2", [], BattlefieldLayout.Standard7x6, EncounterTier.Skirmish, ActNumber: 1),
        new EncounterDefinition(new EncounterDefId("a1_elite_1"), "A1 Elite 1", [], BattlefieldLayout.Standard7x6, EncounterTier.Elite, ActNumber: 1),
        new EncounterDefinition(new EncounterDefId("a1_boss_1"), "A1 Boss", [], BattlefieldLayout.Standard7x6, EncounterTier.Boss, ActNumber: 1),

        new EncounterDefinition(new EncounterDefId("a2_skirmish_1"), "A2 Skirmish 1", [], BattlefieldLayout.Standard7x6, EncounterTier.Skirmish, ActNumber: 2),
        new EncounterDefinition(new EncounterDefId("a2_skirmish_2"), "A2 Skirmish 2", [], BattlefieldLayout.Standard7x6, EncounterTier.Skirmish, ActNumber: 2),
        new EncounterDefinition(new EncounterDefId("a2_elite_1"), "A2 Elite 1", [], BattlefieldLayout.Standard7x6, EncounterTier.Elite, ActNumber: 2),
        new EncounterDefinition(new EncounterDefId("a2_boss_1"), "A2 Boss", [], BattlefieldLayout.Standard7x6, EncounterTier.Boss, ActNumber: 2),

        new EncounterDefinition(new EncounterDefId("a3_skirmish_1"), "A3 Skirmish 1", [], BattlefieldLayout.Standard7x6, EncounterTier.Skirmish, ActNumber: 3),
        new EncounterDefinition(new EncounterDefId("a3_skirmish_2"), "A3 Skirmish 2", [], BattlefieldLayout.Standard7x6, EncounterTier.Skirmish, ActNumber: 3),
        new EncounterDefinition(new EncounterDefId("a3_elite_1"), "A3 Elite 1", [], BattlefieldLayout.Standard7x6, EncounterTier.Elite, ActNumber: 3),
        new EncounterDefinition(new EncounterDefId("a3_boss_1"), "A3 Boss", [], BattlefieldLayout.Standard7x6, EncounterTier.Boss, ActNumber: 3)
    ];

    /// <summary>Two elites and two bosses for the Mythic Breach, which has no skirmishes.</summary>
    public static IReadOnlyList<EncounterDefinition> ActFourEncounters { get; } =
    [
        new EncounterDefinition(new EncounterDefId("enc_a4_elite_a"), "Vanguard A", [], BattlefieldLayout.Standard7x6, EncounterTier.Elite, ActNumber: RunActs.Total),
        new EncounterDefinition(new EncounterDefId("enc_a4_elite_b"), "Vanguard B", [], BattlefieldLayout.Standard7x6, EncounterTier.Elite, ActNumber: RunActs.Total),
        new EncounterDefinition(new EncounterDefId("enc_a4_boss_a"), "Mythic Boss A", [], BattlefieldLayout.Standard7x6, EncounterTier.Boss, ActNumber: RunActs.Total),
        new EncounterDefinition(new EncounterDefId("enc_a4_boss_b"), "Mythic Boss B", [], BattlefieldLayout.Standard7x6, EncounterTier.Boss, ActNumber: RunActs.Total)
    ];
}
