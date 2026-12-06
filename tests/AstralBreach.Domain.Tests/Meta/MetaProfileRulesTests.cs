using System.Collections.Immutable;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Meta;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;

namespace AstralBreach.Domain.Tests.Meta;

/// <summary>
/// One case per clause in MetaProfileRules and MetaProfileContentReferences: totals/streaks, commander records,
/// recorded run identity/outcome/performance, retention caps, cosmetics, content references, and accepted boundary profiles.
/// </summary>
public sealed class MetaProfileRulesTests
{
    private static readonly CommanderDefId Removed = new("cmd_removed");
    private static readonly CosmeticDefId RemovedCosmetic = new("cos_removed");
    private static readonly RelicDefId RemovedRelic = new("relic_removed");
    private static readonly CardDefId RemovedCard = new("card_removed");

    private static readonly ImmutableArray<(string Name, string Message, Func<MetaProfileParts> Parts)> Cases =
    [
        ("commander record with zero runs", "with 0 runs; only played commanders have records.",
            static () => WithRecord(r => r with { Runs = 0, Victories = 0, HighestDepthCleared = null })),
        ("commander victories above runs", "with 2 victories in 1 runs.",
            static () => WithRecord(r => r with { Runs = 1, Victories = 2 })),
        ("cleared depth with zero victories", "cleared to depth 2 with no victories.",
            static () => WithRecord(r => r with { Victories = 0, HighestDepthCleared = 2 })),
        ("victory without cleared depth", "with 1 victories but no cleared breach depth.",
            static () => WithRecord(r => r with { HighestDepthCleared = null })),
        ("commander cleared below min depth", $"cleared to breach depth {BreachDepthModifiers.MinBreachDepth - 1}; {BreachDepthModifiers.PlayedRange}.",
            static () => WithRecord(r => r with { HighestDepthCleared = BreachDepthModifiers.MinBreachDepth - 1 })),
        ("negative best score", "has best score -1; it is never below 0.",
            static () => WithRecord(r => r with { BestScore = -1 })),
        ("more elites than battles in commander record", "defeating 5 elites in 4 battles.",
            static () => WithRecord(r => r with { TotalBattlesWon = 4, TotalElitesDefeated = 5 })),
        ("negative current win streak", "has current win streak -1",
            static () => MetaProfileParts.Recorded with { Streaks = new WinStreaks(-1, 1) }),
        ("best streak below current", "best win streak 0 below current streak 1.",
            static () => MetaProfileParts.Recorded with { Streaks = new WinStreaks(1, 0) }),
        ("best streak above victories", "best win streak 2 across 1 total victories.",
            static () => MetaProfileParts.Recorded with { Streaks = new WinStreaks(1, 2) }),
        ("too many recorded runs", $"has {MetaProfile.MaxRecentRuns + MetaProfile.MaxLeaderboardRuns + 1} recorded runs",
            static () => TooManyRecordedRuns()),
        ("run outside recent 20 and top 50 retention window", $"is neither among the latest {MetaProfile.MaxRecentRuns} nor the top {MetaProfile.MaxLeaderboardRuns}.",
            static () => UnretainedEntry()),
        ("run recorded twice", "records a run twice",
            static () => MetaProfileParts.Recorded with { RecordedRuns = [MetaProfileParts.Victory, MetaProfileParts.Victory] }),
        ("entry not named for its seed and commander", "'run-renamed' is not named for its seed and commander",
            static () => WithDefeat(static defeat => defeat with { Identity = defeat.Identity with { RunId = new RunId("run-renamed") } })),
        ("entry above max breach depth", $"was played at breach depth {BreachDepthModifiers.MaxBreachDepth + 1}; {BreachDepthModifiers.PlayedRange}.",
            static () => WithDefeat(static defeat => defeat with { Identity = defeat.Identity with { BreachDepth = BreachDepthModifiers.MaxBreachDepth + 1 } })),
        ("entry won before last act", $"was won in Act 2; a run is won by beating Act {RunActs.Total}.",
            static () => WithVictory(static victory => victory with { Outcome = victory.Outcome with { ActReached = 2 } })),
        ("entry with fewer floors than battles", "cleared 3 floors with 4 battles won.",
            static () => WithDefeat(static defeat => defeat with { Outcome = defeat.Outcome with { FloorsCleared = 3 } })),
        ("victory with zero remaining hp", "has remaining HP 0 of 80.",
            static () => WithVictory(static victory => victory with { Performance = victory.Performance with { RemainingHp = 0 } })),
        ("defeat with non-zero remaining hp", "has remaining HP 10; a lost run ends at 0 HP.",
            static () => WithDefeat(static defeat => defeat with { Performance = defeat.Performance with { RemainingHp = 10 } })),
        ("mismatched deck size and card list", "reports deck size 5 but lists 4 deck cards.",
            static () => WithDefeat(static defeat => defeat with { Performance = defeat.Performance with { DeckSize = 5 } })),
        ("upgrades above deck size", "has 5 upgraded cards in a deck of 4.",
            static () => WithDefeat(static defeat => defeat with { Performance = defeat.Performance with { UpgradedCards = 5 } })),
        ("commander record best score below run score", "below recorded run score",
            static () => WithRecord(r => r with { BestScore = 10 })),
        ("cosmetic unlocked twice", "unlocks a cosmetic twice",
            static () => MetaProfileParts.Recorded with { UnlockedCosmeticIds = [MetaProfileParts.Crown, MetaProfileParts.Crown] }),
        ("cosmetic worn in wrong slot", "wearing cos_crown in its Aura slot",
            static () => MetaProfileParts.Recorded with { EquippedCosmeticsByCommander = MetaProfileParts.Wearing(MetaProfileParts.Commander, CosmeticSlot.Aura, MetaProfileParts.Crown) })
    ];

    private static readonly ImmutableArray<(string Name, string Message, Func<MetaProfileParts> Parts)> UnknownContentCases =
    [
        ("commander with lifetime records", "commander with lifetime records cmd_removed",
            static () => MetaProfileParts.Recorded with
            {
                CommanderRecords = new Dictionary<CommanderDefId, CommanderRecord>(MetaProfileParts.Recorded.CommanderRecords)
                {
                    [Removed] = new(1, 0, null, 100, 1, 0)
                }
            }),
        ("commander in run history", "commander in the run history cmd_removed",
            static () => MetaProfileParts.FromRuns([
                MetaProfileParts.Defeat with
                {
                    Identity = MetaProfileParts.Defeat.Identity with
                    {
                        CommanderId = Removed,
                        RunId = RunIds.For(MetaProfileParts.Defeat.Identity.Seed, Removed, MetaProfileParts.Stamp)
                    }
                }
            ])),
        ("relic in run build", "relic in run build relic_removed",
            static () => WithDefeat(static defeat => defeat with { Build = defeat.Build with { RelicIds = [RemovedRelic] } })),
        ("card in run deck", "card in run deck card_removed",
            static () => WithDefeat(static defeat => defeat with
            {
                Build = defeat.Build with { DeckCardIds = [RemovedCard] },
                Performance = defeat.Performance with { DeckSize = 1 }
            })),
        ("unlocked cosmetic", "unlocked cosmetic cos_removed",
            static () => MetaProfileParts.Recorded with { UnlockedCosmeticIds = [MetaProfileParts.Crown, RemovedCosmetic] }),
        ("worn cosmetic", "worn cosmetic cos_removed",
            static () => MetaProfileParts.Recorded with
            {
                UnlockedCosmeticIds = [MetaProfileParts.Crown, RemovedCosmetic],
                EquippedCosmeticsByCommander = MetaProfileParts.Wearing(MetaProfileParts.Commander, CosmeticSlot.Crown, RemovedCosmetic)
            })
    ];

    private static readonly ImmutableArray<(string Name, Func<MetaProfileParts> Parts)> AcceptedCases =
    [
        ("recorded", static () => MetaProfileParts.Recorded),
        ("fresh", Fresh),
        ("loss in first fight", static () => MetaProfileParts.FromRuns([
            MetaProfileParts.Entry(seed: 10, victory: false, actReached: 1) with
            {
                Outcome = new RunOutcome(false, 1, 0, 0, 0)
            }
        ])),
        ("victory at deepest depth", static () => MetaProfileParts.FromRuns([
            MetaProfileParts.Entry(seed: 11, victory: true, actReached: RunActs.Total, breachDepth: BreachDepthModifiers.MaxBreachDepth)
        ]))
    ];

    public static TheoryData<string> CaseNames() => new(Cases.Select(static c => c.Name));
    public static TheoryData<string> UnknownContentCaseNames() => new(UnknownContentCases.Select(static c => c.Name));
    public static TheoryData<string> AcceptedCaseNames() => new(AcceptedCases.Select(static c => c.Name));

    [Theory]
    [MemberData(nameof(AcceptedCaseNames))]
    public void TheRestoreAcceptsValidProfiles(string caseName)
    {
        MetaProfileParts parts = AcceptedCases.Single(c => c.Name == caseName).Parts();

        MetaProfile restored = parts.Restore();

        Assert.Equal(parts.RecordedRuns, restored.RecordedRuns);
    }

    [Theory]
    [MemberData(nameof(CaseNames))]
    public void TheRestoreRefusesInvalidProfiles(string caseName)
    {
        (_, string message, Func<MetaProfileParts> parts) = Cases.Single(c => c.Name == caseName);

        UnreachableStateException error = Assert.Throws<UnreachableStateException>(() => parts().Restore());

        Assert.Contains(message, error.Message, StringComparison.Ordinal);
    }

    [Theory]
    [MemberData(nameof(UnknownContentCaseNames))]
    public void TheRestoreRejectsUnknownContentIds(string caseName)
    {
        (_, string message, Func<MetaProfileParts> parts) = UnknownContentCases.Single(c => c.Name == caseName);

        UnknownContentException error = Assert.Throws<UnknownContentException>(() => parts().Restore());

        Assert.Contains(message, error.Message, StringComparison.Ordinal);
    }

    private static MetaProfileParts Fresh() => new(
        new Dictionary<CommanderDefId, CommanderRecord>(),
        WinStreaks.Empty,
        [],
        [],
        new Dictionary<CommanderDefId, IReadOnlyDictionary<CosmeticSlot, CosmeticDefId>>());

    private static MetaProfileParts WithRecord(Func<CommanderRecord, CommanderRecord> change) =>
        MetaProfileParts.Recorded with
        {
            CommanderRecords = new Dictionary<CommanderDefId, CommanderRecord>
            {
                [MetaProfileParts.Commander] = change(MetaProfileParts.Recorded.CommanderRecords[MetaProfileParts.Commander])
            }
        };

    private static MetaProfileParts WithVictory(Func<RunHistoryEntry, RunHistoryEntry> change) =>
        MetaProfileParts.Recorded with { RecordedRuns = [change(MetaProfileParts.Victory), MetaProfileParts.Defeat] };

    private static MetaProfileParts WithDefeat(Func<RunHistoryEntry, RunHistoryEntry> change) =>
        MetaProfileParts.Recorded with { RecordedRuns = [MetaProfileParts.Victory, change(MetaProfileParts.Defeat)] };

    private static MetaProfileParts TooManyRecordedRuns()
    {
        RunHistoryEntry[] runs = [.. Enumerable.Range(1, MetaProfile.MaxRecentRuns + MetaProfile.MaxLeaderboardRuns + 1)
            .Select(i => MetaProfileParts.Entry((ulong)i, victory: false, actReached: 1))];
        return MetaProfileParts.FromRuns(runs);
    }

    private static MetaProfileParts UnretainedEntry()
    {
        List<RunHistoryEntry> runs = [];
        for (int i = 1; i <= MetaProfile.MaxLeaderboardRuns; i++)
        {
            runs.Add(MetaProfileParts.Entry((ulong)i, victory: true, actReached: RunActs.Total, breachDepth: 3));
        }

        // Index 50 (>= MaxRecentRuns = 20) and ranked #51 (> MaxLeaderboardRuns = 50).
        runs.Add(MetaProfileParts.Entry(9999UL, victory: false, actReached: 1) with { Outcome = new RunOutcome(false, 1, 0, 0, 0) });
        return MetaProfileParts.FromRuns(runs);
    }
}
