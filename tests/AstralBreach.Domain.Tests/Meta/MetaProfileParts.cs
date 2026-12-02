using AstralBreach.Domain.Content;
using AstralBreach.Domain.Meta;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;
using AstralBreach.Domain.Tests.Run;

namespace AstralBreach.Domain.Tests.Meta;

/// <summary>
/// The parts a saved profile is restored from, as a record so a test can break one with <c>with</c>.
/// <see cref="Recorded"/> is a profile that recording runs and dressing a commander produce, restored against
/// <see cref="Content"/>.
/// </summary>
internal sealed record MetaProfileParts(
    IReadOnlyDictionary<CommanderDefId, int> HighestDepthByCommander,
    int TotalRuns,
    int TotalVictories,
    IReadOnlyList<RunHistoryEntry> RecentRuns,
    IReadOnlyList<CosmeticDefId> UnlockedCosmeticIds,
    IReadOnlyDictionary<CommanderDefId, IReadOnlyDictionary<CosmeticSlot, CosmeticDefId>> EquippedCosmeticsByCommander)
{
    public static readonly CommanderDefId Commander = new("cmd_vanguard");
    public static readonly CosmeticDefId Crown = new("cos_crown");
    public static readonly CosmeticDefId Aura = new("cos_aura");

    /// <summary>The content the profiles are restored against: the commander, a crown and an aura.</summary>
    public static TestContent Content => new(
        new CommanderDefinition(Commander, 0, new UnitDefId("unit_cmd_vanguard"), "Kael", "vanguard", new CommanderBlurb("Breach Captain", "Test commander."), new StartingKit(new RelicDefId("relic_starter"), [])))
    {
        Cosmetics = new[] { CosmeticOf(Crown, CosmeticSlot.Crown), CosmeticOf(Aura, CosmeticSlot.Aura) }.ToDictionary(static cosmetic => cosmetic.Id)
    };

    /// <summary>A victory at breach depth 2, which unlocked and dressed the commander in a crown.</summary>
    public static RunHistoryEntry Victory => Entry(seed: 1, victory: true, actReached: RunActs.Total, breachDepth: 2);

    /// <summary>A defeat in Act 2.</summary>
    public static RunHistoryEntry Defeat => Entry(seed: 2, victory: false, actReached: 2);

    /// <summary>The defeat, then the victory, recorded newest first.</summary>
    public static MetaProfileParts Recorded => new(
        new Dictionary<CommanderDefId, int> { [Commander] = Victory.Identity.BreachDepth },
        TotalRuns: 2,
        TotalVictories: 1,
        [Victory, Defeat],
        [Crown],
        Wearing(Commander, CosmeticSlot.Crown, Crown));

    /// <summary>The commander wearing <paramref name="cosmetic"/> in <paramref name="slot"/>, and nothing else.</summary>
    public static IReadOnlyDictionary<CommanderDefId, IReadOnlyDictionary<CosmeticSlot, CosmeticDefId>> Wearing(
        CommanderDefId commander, CosmeticSlot slot, CosmeticDefId cosmetic) =>
        new Dictionary<CommanderDefId, IReadOnlyDictionary<CosmeticSlot, CosmeticDefId>>
        {
            [commander] = new Dictionary<CosmeticSlot, CosmeticDefId> { [slot] = cosmetic }
        };

    /// <summary>The stamp the history's runs are named with, beside their seeds.</summary>
    public static Guid Stamp { get; } = new("5eed0000-0000-4000-8000-0000000000e1");

    /// <summary>A run of the commander, named for its seed as a finished run is.</summary>
    public static RunHistoryEntry Entry(ulong seed, bool victory, int actReached, int breachDepth = 0) => new(
        new RunIdentity(RunIds.For(seed, Commander, Stamp), seed, Commander, BattleModeKind.TacticalClash, breachDepth),
        "Kael",
        new RunOutcome(victory, actReached, BattlesWon: 4, ElitesDefeated: 1),
        new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero));

    public MetaProfile Restore() => MetaProfile.Restore(
        HighestDepthByCommander, TotalRuns, TotalVictories, RecentRuns, UnlockedCosmeticIds, EquippedCosmeticsByCommander, Content);

    private static HeroCosmeticDefinition CosmeticOf(CosmeticDefId id, CosmeticSlot slot) =>
        new(id, id.Value, "Test cosmetic.", slot, CosmeticRarity.Uncommon, new CosmeticLook("test", "#FFFFFF", "#000000"), "Elite & Boss Trophy Drop");
}
