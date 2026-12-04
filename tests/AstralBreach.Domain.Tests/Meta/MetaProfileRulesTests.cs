using System.Collections.Immutable;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Meta;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;

namespace AstralBreach.Domain.Tests.Meta;

/// <summary>
/// One case per clause in MetaProfileRules, each breaking the clause in a profile that restores: the totals, each
/// history entry, the depths cleared and the cosmetics worn. Then one case per kind of content a profile refers to, and
/// the profiles at each rule's boundary that play produces and the restore must accept.
/// </summary>
public sealed class MetaProfileRulesTests
{
    private static readonly CommanderDefId Removed = new("cmd_removed");
    private static readonly CosmeticDefId RemovedCosmetic = new("cos_removed");

    private static readonly ImmutableArray<(string Name, string Message, Func<MetaProfileParts> Parts)> Cases =
    [
        ("more recent runs than kept", $"has {MetaProfile.MaxRecentRuns + 1} recent runs; it keeps the latest {MetaProfile.MaxRecentRuns}",
            static () => MetaProfileParts.Recorded with { TotalRuns = MetaProfile.MaxRecentRuns + 1, RecentRuns = [MetaProfileParts.Victory, .. Defeats(MetaProfile.MaxRecentRuns)] }),
        ("fewer victories than recent ones", "counts 0 victories but recent runs hold 1.",
            static () => MetaProfileParts.Recorded with { TotalVictories = 0 }),
        ("negative victory count", "counts -1 victories but recent runs hold 0.",
            static () => Fresh() with { TotalVictories = -1 }),
        ("fewer defeats than recent ones", "counts 1 runs and 1 victories but recent runs hold 1 defeats.",
            static () => MetaProfileParts.Recorded with { TotalRuns = 1 }),
        ("negative run count", "counts -1 runs and 0 victories but recent runs hold 0 defeats.",
            static () => Fresh() with { TotalRuns = -1 }),
        ("more victories than runs", "counts 0 runs and 1 victories but recent runs hold 0 defeats.",
            static () => Fresh() with { TotalVictories = 1 }),
        ("run recorded twice", "records a run twice",
            static () => MetaProfileParts.Recorded with { TotalRuns = 3, TotalVictories = 2, RecentRuns = [MetaProfileParts.Victory, MetaProfileParts.Victory] }),
        ("entry not named for its seed and commander", "'run-renamed' is not named for its seed and commander",
            static () => WithDefeat(static defeat => defeat with { Identity = defeat.Identity with { RunId = new RunId("run-renamed") } })),
        ("entry below the least breach depth", $"was played at breach depth {BreachDepthModifiers.MinBreachDepth - 1}; {BreachDepthModifiers.PlayedRange}.",
            static () => WithDefeat(static defeat => defeat with { Identity = defeat.Identity with { BreachDepth = BreachDepthModifiers.MinBreachDepth - 1 } })),
        ("entry above the greatest breach depth", $"was played at breach depth {BreachDepthModifiers.MaxBreachDepth + 1}; {BreachDepthModifiers.PlayedRange}.",
            static () => WithDefeat(static defeat => defeat with { Identity = defeat.Identity with { BreachDepth = BreachDepthModifiers.MaxBreachDepth + 1 } })),
        ("entry before the first act", $"reached Act {RunActs.First - 1}; {RunActs.PlayedRange}.",
            static () => WithDefeat(static defeat => defeat with { Outcome = defeat.Outcome with { ActReached = RunActs.First - 1 } })),
        ("entry after the last act", $"reached Act {RunActs.Total + 1}; {RunActs.PlayedRange}.",
            static () => WithDefeat(static defeat => defeat with { Outcome = defeat.Outcome with { ActReached = RunActs.Total + 1 } })),
        ("entry won before the last act", $"was won in Act 2; a run is won by beating Act {RunActs.Total}.",
            static () => WithVictory(static victory => victory with { Outcome = victory.Outcome with { ActReached = 2 } })),
        ("entry with negative battles", "has battles won -1; it is never below 0.",
            static () => WithDefeat(static defeat => defeat with { Outcome = defeat.Outcome with { BattlesWon = -1, ElitesDefeated = -1 } })),
        ("entry with negative elites", "has elites defeated -1; it is never below 0.",
            static () => WithDefeat(static defeat => defeat with { Outcome = defeat.Outcome with { ElitesDefeated = -1 } })),
        ("entry with more elites than battles", "defeated 5 elites in 4 battles won; every elite defeated is a battle won.",
            static () => WithDefeat(static defeat => defeat with { Outcome = defeat.Outcome with { ElitesDefeated = 5 } })),
        ("commander cleared below the least depth", $"has cmd_vanguard cleared to breach depth {BreachDepthModifiers.MinBreachDepth - 1}; {BreachDepthModifiers.PlayedRange}.",
            static () => MetaProfileParts.Recorded with { HighestDepthByCommander = DepthCleared(BreachDepthModifiers.MinBreachDepth - 1) }),
        ("commander cleared above the greatest depth", $"has cmd_vanguard cleared to breach depth {BreachDepthModifiers.MaxBreachDepth + 1}; {BreachDepthModifiers.PlayedRange}.",
            static () => MetaProfileParts.Recorded with { HighestDepthByCommander = DepthCleared(BreachDepthModifiers.MaxBreachDepth + 1) }),
        ("depths for more commanders than victories", "has depths cleared for 2 commanders in 1 victories",
            static () => MetaProfileParts.Recorded with { HighestDepthByCommander = new Dictionary<CommanderDefId, int> { [MetaProfileParts.Commander] = 2, [Removed] = 0 } }),
        ("victory by a commander with no depth cleared", "was won, but cmd_vanguard has no depth cleared.",
            static () => MetaProfileParts.Recorded with { HighestDepthByCommander = new Dictionary<CommanderDefId, int>() }),
        ("victory deeper than its commander cleared", "was won at breach depth 2, deeper than cmd_vanguard has cleared, 1.",
            static () => MetaProfileParts.Recorded with { HighestDepthByCommander = DepthCleared(1) }),
        ("cosmetic unlocked twice", "unlocks a cosmetic twice",
            static () => MetaProfileParts.Recorded with { UnlockedCosmeticIds = [MetaProfileParts.Crown, MetaProfileParts.Crown] }),
        ("commander listed wearing nothing", "has cmd_vanguard wearing nothing, yet listed",
            static () => MetaProfileParts.Recorded with
            {
                EquippedCosmeticsByCommander = new Dictionary<CommanderDefId, IReadOnlyDictionary<CosmeticSlot, CosmeticDefId>>
                {
                    [MetaProfileParts.Commander] = new Dictionary<CosmeticSlot, CosmeticDefId>()
                }
            }),
        ("commander wearing a locked cosmetic", "has cmd_vanguard wearing cos_aura, which it hasn't unlocked.",
            static () => MetaProfileParts.Recorded with { EquippedCosmeticsByCommander = MetaProfileParts.Wearing(MetaProfileParts.Commander, CosmeticSlot.Aura, MetaProfileParts.Aura) }),
        ("cosmetic worn in another's slot", "has cmd_vanguard wearing cos_crown in its Aura slot, but it is made for the Crown slot.",
            static () => MetaProfileParts.Recorded with { EquippedCosmeticsByCommander = MetaProfileParts.Wearing(MetaProfileParts.Commander, CosmeticSlot.Aura, MetaProfileParts.Crown) })
    ];

    /// <summary>Each kind of reference a profile makes, to a commander or cosmetic the content no longer defines.</summary>
    private static readonly ImmutableArray<(string Name, string Message, Func<MetaProfileParts> Parts)> UnknownContentCases =
    [
        ("commander with a depth cleared", "commander with a depth cleared cmd_removed",
            static () => MetaProfileParts.Recorded with
            {
                TotalRuns = 3,
                TotalVictories = 2,
                HighestDepthByCommander = new Dictionary<CommanderDefId, int> { [MetaProfileParts.Commander] = 2, [Removed] = 0 }
            }),
        ("commander in the run history", "commander in the run history cmd_removed",
            static () => WithDefeat(static defeat => defeat with { Identity = defeat.Identity with { CommanderId = Removed, RunId = RunIds.For(defeat.Identity.Seed, Removed, MetaProfileParts.Stamp) } })),
        ("commander wearing cosmetics", "commander wearing cosmetics cmd_removed",
            static () => MetaProfileParts.Recorded with { EquippedCosmeticsByCommander = MetaProfileParts.Wearing(Removed, CosmeticSlot.Crown, MetaProfileParts.Crown) }),
        ("unlocked cosmetic", "unlocked cosmetic cos_removed",
            static () => MetaProfileParts.Recorded with { UnlockedCosmeticIds = [MetaProfileParts.Crown, RemovedCosmetic] }),
        ("worn cosmetic", "worn cosmetic cos_removed",
            static () => MetaProfileParts.Recorded with
            {
                UnlockedCosmeticIds = [MetaProfileParts.Crown, RemovedCosmetic],
                EquippedCosmeticsByCommander = MetaProfileParts.Wearing(MetaProfileParts.Commander, CosmeticSlot.Crown, RemovedCosmetic)
            })
    ];

    /// <summary>Profiles at each rule's boundary, every one of which recording runs and dressing commanders produce.</summary>
    private static readonly ImmutableArray<(string Name, Func<MetaProfileParts> Parts)> AcceptedCases =
    [
        ("recorded", static () => MetaProfileParts.Recorded),
        ("fresh", Fresh),
        ("history at its cap", static () => MetaProfileParts.Recorded with
        {
            TotalRuns = MetaProfile.MaxRecentRuns + 5,
            RecentRuns = [MetaProfileParts.Victory, .. Defeats(MetaProfile.MaxRecentRuns - 1)]
        }),
        ("two runs of one seed and commander", static () => MetaProfileParts.Recorded with
        {
            TotalRuns = 3,
            RecentRuns = [MetaProfileParts.Victory, MetaProfileParts.Defeat, MetaProfileParts.Defeat with {
                Identity = MetaProfileParts.Defeat.Identity with { RunId = RunIds.For(
                MetaProfileParts.Defeat.Identity.Seed, MetaProfileParts.Commander, new Guid("5eed0000-0000-4000-8000-0000000000e2")) }
            }]
        }),
        ("run lost in its first fight", static () => WithDefeat(static defeat => defeat with { Outcome = defeat.Outcome with { ActReached = 1, BattlesWon = 0, ElitesDefeated = 0 } })),
        ("run lost in the last act with every battle an elite",
            static () => WithDefeat(static defeat => defeat with { Outcome = defeat.Outcome with { ActReached = RunActs.Total, ElitesDefeated = defeat.Outcome.BattlesWon } })),
        ("victory shallower than its commander's best", static () => MetaProfileParts.Recorded with { HighestDepthByCommander = DepthCleared(4) }),
        ("victory at the least breach depth", static () =>
            WithVictory(static victory => victory with { Identity = victory.Identity with { BreachDepth = BreachDepthModifiers.MinBreachDepth } })
                with { HighestDepthByCommander = DepthCleared(BreachDepthModifiers.MinBreachDepth) }),
        ("victory at the deepest breach depth", static () =>
            WithVictory(static victory => victory with { Identity = victory.Identity with { BreachDepth = BreachDepthModifiers.MaxBreachDepth } })
                with { HighestDepthByCommander = DepthCleared(BreachDepthModifiers.MaxBreachDepth) }),
        ("loss at the deepest breach depth", static () => WithDefeat(static defeat => defeat with { Identity = defeat.Identity with { BreachDepth = BreachDepthModifiers.MaxBreachDepth } })),
        ("two cosmetics worn", static () => MetaProfileParts.Recorded with
        {
            UnlockedCosmeticIds = [MetaProfileParts.Crown, MetaProfileParts.Aura],
            EquippedCosmeticsByCommander = new Dictionary<CommanderDefId, IReadOnlyDictionary<CosmeticSlot, CosmeticDefId>>
            {
                [MetaProfileParts.Commander] = new Dictionary<CosmeticSlot, CosmeticDefId>
                {
                    [CosmeticSlot.Crown] = MetaProfileParts.Crown,
                    [CosmeticSlot.Aura] = MetaProfileParts.Aura
                }
            }
        })
    ];

    public static TheoryData<string> CaseNames() => new(Cases.Select(static c => c.Name));

    public static TheoryData<string> UnknownContentCaseNames() => new(UnknownContentCases.Select(static c => c.Name));

    public static TheoryData<string> AcceptedCaseNames() => new(AcceptedCases.Select(static c => c.Name));

    /// <summary>The profile the cases break restores, or a case would pass on a rule other than its own.</summary>
    [Fact]
    public void ARecordedProfileRestores()
    {
        MetaProfile restored = MetaProfileParts.Recorded.Restore();

        Assert.Equal(MetaProfileParts.Victory.Identity.BreachDepth, restored.HighestBreachDepthCleared);
        Assert.True(restored.IsCosmeticUnlocked(MetaProfileParts.Crown));
    }

    [Theory]
    [MemberData(nameof(AcceptedCaseNames))]
    public void TheRestoreAcceptsAProfilePlayProduces(string caseName)
    {
        MetaProfileParts parts = AcceptedCases.Single(c => c.Name == caseName).Parts();

        MetaProfile restored = parts.Restore();

        Assert.Equal(parts.RecentRuns, restored.RecentRuns);
    }

    [Theory]
    [MemberData(nameof(CaseNames))]
    public void TheRestoreRefusesAProfileNoPlayerHas(string caseName)
    {
        (_, string message, Func<MetaProfileParts> parts) = Cases.Single(c => c.Name == caseName);

        UnreachableStateException error = Assert.Throws<UnreachableStateException>(() => parts().Restore());

        Assert.Contains(message, error.Message, StringComparison.Ordinal);
    }

    [Theory]
    [MemberData(nameof(UnknownContentCaseNames))]
    public void TheRestoreReportsContentTheProfileNamesButTheGameNoLongerHas(string caseName)
    {
        (_, string message, Func<MetaProfileParts> parts) = UnknownContentCases.Single(c => c.Name == caseName);

        UnknownContentException error = Assert.Throws<UnknownContentException>(() => parts().Restore());

        Assert.Contains(message, error.Message, StringComparison.Ordinal);
    }

    /// <summary>A profile before any run is recorded.</summary>
    private static MetaProfileParts Fresh() => MetaProfileParts.Recorded with
    {
        HighestDepthByCommander = new Dictionary<CommanderDefId, int>(),
        TotalRuns = 0,
        TotalVictories = 0,
        RecentRuns = [],
        UnlockedCosmeticIds = [],
        EquippedCosmeticsByCommander = new Dictionary<CommanderDefId, IReadOnlyDictionary<CosmeticSlot, CosmeticDefId>>()
    };

    private static IEnumerable<RunHistoryEntry> Defeats(int count) =>
        Enumerable.Range(10, count).Select(static seed => MetaProfileParts.Entry((ulong)seed, victory: false, actReached: 1));

    private static MetaProfileParts WithVictory(Func<RunHistoryEntry, RunHistoryEntry> change) =>
        MetaProfileParts.Recorded with { RecentRuns = [change(MetaProfileParts.Victory), MetaProfileParts.Defeat] };

    private static MetaProfileParts WithDefeat(Func<RunHistoryEntry, RunHistoryEntry> change) =>
        MetaProfileParts.Recorded with { RecentRuns = [MetaProfileParts.Victory, change(MetaProfileParts.Defeat)] };

    private static Dictionary<CommanderDefId, int> DepthCleared(int depth) => new() { [MetaProfileParts.Commander] = depth };
}
