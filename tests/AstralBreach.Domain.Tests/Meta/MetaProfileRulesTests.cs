using System.Collections.Immutable;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Meta;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;

namespace AstralBreach.Domain.Tests.Meta;

/// <summary>
/// One case per clause in MetaProfileRules, MetaProfileCareerRules, and MetaProfileContentReferences:
/// stored score integrity, retention window, career/commander/mode/milestone consistency, cosmetics, content references,
/// and acceptance of historical scores under rebalanced scoring weights.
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
            static () => WithRecord(r => r with { Runs = 0, Victories = 0, ClearedDepths = [] })),
        ("commander victories above runs", "with 2 victories in 1 runs.",
            static () => WithRecord(r => r with { Runs = 1, Victories = 2 })),
        ("cleared depth with zero victories", "cleared to depth 2 with no victories.",
            static () => WithRecord(r => r with { Victories = 0, ClearedDepths = [2] })),
        ("victory without cleared depth", "with 0 cleared depths across 1 victories.",
            static () => WithRecord(r => r with { ClearedDepths = [] })),
        ("commander cleared below min depth", $"cleared to breach depth {BreachDepthModifiers.MinBreachDepth - 1}; {BreachDepthModifiers.PlayedRange}.",
            static () => WithRecord(r => r with { ClearedDepths = [BreachDepthModifiers.MinBreachDepth - 1] })),
        ("unsorted cleared depths", "cleared depths unsorted or duplicated at 1.",
            static () => MetaProfileParts.FromRuns([MetaProfileParts.Victory, MetaProfileParts.Entry(99, true, RunActs.Total, 1)]) with
            {
                Career = MetaProfileParts.FromRuns([MetaProfileParts.Victory, MetaProfileParts.Entry(99, true, RunActs.Total, 1)]).Career with
                {
                    Commanders = new Dictionary<CommanderDefId, CommanderRecord>
                    {
                        [MetaProfileParts.Commander] = new(2, 2, [2, 1], new(2000, RunGrade.B), 8, 2)
                    }
                }
            }),
        ("negative best score", "has best score -1; it is never below 0.",
            static () => WithRecord(r => r with { Best = r.Best with { Score = -1 } })),
        ("more elites than battles in commander record", "defeating 5 elites in 4 battles.",
            static () => WithRecord(r => r with { TotalBattlesWon = 4, TotalElitesDefeated = 5 })),
        ("mode totals conflict with commander totals", "mode totals do not match commander totals.",
            static () => MetaProfileParts.Recorded with
            {
                Career = MetaProfileParts.Recorded.Career with
                {
                    Modes = new Dictionary<BattleModeKind, ModeRecord>
                    {
                        [BattleModeKind.TacticalClash] = new(99, 1, 2, MetaProfileParts.Recorded.Career.Records.HighestScore!.Value)
                    }
                }
            }),
        ("career highest score below commander best", "highest score milestone does not match commander best score",
            static () => MetaProfileParts.Recorded with
            {
                Career = MetaProfileParts.Recorded.Career with
                {
                    Records = MetaProfileParts.Recorded.Career.Records with
                    {
                        HighestScore = MetaProfileParts.Recorded.Career.Records.HighestScore! with { Value = 1, Score = 1 }
                    }
                }
            }),
        ("negative current win streak", "has current win streak -1",
            static () => WithStreaks(new WinStreaks(-1, 1))),
        ("best streak below current", "best win streak 0 below current streak 1.",
            static () => WithStreaks(new WinStreaks(1, 0))),
        ("best streak above victories", "best win streak 2 across 1 total victories.",
            static () => WithStreaks(new WinStreaks(1, 2))),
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
        ("entry before the first act", $"reached Act {RunActs.First - 1}; {RunActs.PlayedRange}.",
            static () => WithDefeat(static defeat => defeat with { Outcome = defeat.Outcome with { ActReached = RunActs.First - 1 } })),
        ("entry after the last act", $"reached Act {RunActs.Total + 1}; {RunActs.PlayedRange}.",
            static () => WithDefeat(static defeat => defeat with { Outcome = defeat.Outcome with { ActReached = RunActs.Total + 1 } })),
        ("entry won before the standard final act", $"was won in Act 2; a run is won by beating Act {RunActs.StandardFinal} or Act {RunActs.Total}.",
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
        ("stored score line sum mismatch", "do not equal line sum",
            static () => WithDefeat(static defeat => defeat with { Score = defeat.Score with { BaseAndMasteryPoints = defeat.Score.BaseAndMasteryPoints + 10 } })),
        ("stored total score breakdown mismatch", "from its stored breakdown.",
            static () => WithDefeat(static defeat => defeat with { Score = defeat.Score with { TotalScore = defeat.Score.TotalScore + 5 } })),
        ("stored feat sum mismatch", "do not equal feat sum",
            static () => WithVictory(static victory => victory with { Score = victory.Score with { FeatPoints = victory.Score.FeatPoints + 10 } })),
        ("stored depth multiplier below one", "has depth multiplier 0; it is never below 1.",
            static () => WithDefeat(static defeat => defeat with { Score = defeat.Score with { DepthMultiplierPercent = 0 } })),
        ("stored score line twice", "has invalid or duplicate score line",
            static () => WithDefeat(static defeat => defeat with { Score = defeat.Score with { Lines = [.. defeat.Score.Lines, defeat.Score.Lines[0]] } })),
        ("stored score line worth nothing", "score line 'CardEnchantments' has points 0; it is never below 1.",
            static () => WithDefeat(static defeat => defeat with
            {
                Score = defeat.Score with { Lines = [.. defeat.Score.Lines, new RunScoreLine(RunScoreLineKind.CardEnchantments, 0, 0)] }
            })),
        ("stored unknown grade", "has unknown grade '99'.",
            static () => WithDefeat(static defeat => defeat with { Score = defeat.Score with { Grade = (RunGrade)99 } })),
        ("stored feat twice", "has invalid or duplicate feat",
            static () => WithVictory(static victory => victory with { Score = victory.Score with { Feats = [.. victory.Score.Feats, victory.Score.Feats[0]] } })),
        ("commander record best score below run score", "below recorded run score",
            static () => WithRecord(r => r with { Best = r.Best with { Score = 10 } })),
        ("more cleared depths than victories", "with 2 cleared depths across 1 victories.",
            static () => WithRecord(r => r with { ClearedDepths = [1, 2] })),
        ("commander best grade below a retained run's", "best grade below a retained run's grade.",
            static () => WithRecord(r => r with { Best = r.Best with { Grade = RunGrade.D } })),
        ("mode best score above every commander's", "mode best score does not match commander best score.",
            static () => WithMode(m => m with { BestScore = m.BestScore + 1 })),
        ("mode depth below a retained win in that mode", "TacticalClash depth below a retained win's depth.",
            static () => WinsInBothModes(m => m with { HighestDepthCleared = 1 })),
        ("milestone naming a commander without a record", "names cmd_removed inconsistently with its commander record.",
            static () => WithRecords(r => r with { MostElites = r.MostElites! with { CommanderId = Removed } })),
        ("milestone scored above its commander's best", "names cmd_rival inconsistently with its commander record.",
            static () => HighestScoreNamingTheRival()),
        ("cleanest victory below an empty hull", "missing a valid cleanest victory milestone.",
            static () => WithRecords(r => r with { CleanestVictory = r.CleanestVictory! with { Value = -1 } })),
        ("cleanest victory above a full hull", "missing a valid cleanest victory milestone.",
            static () => WithRecords(r => r with { CleanestVictory = r.CleanestVictory! with { Value = FullHullPercent + 1 } })),
        ("leanest victory with no deck", "missing a valid leanest victory milestone.",
            static () => WithRecords(r => r with { LeanestVictory = r.LeanestVictory! with { Value = 0 } })),
        ("cleanest victory below a retained win's hull", "victory milestones conflict with retained win",
            static () => WithRecords(r => r with { CleanestVictory = r.CleanestVictory! with { Value = r.CleanestVictory!.Value - 1 } })),
        ("leanest victory above a retained win's deck", "victory milestones conflict with retained win",
            static () => WithRecords(r => r with { LeanestVictory = r.LeanestVictory! with { Value = r.LeanestVictory!.Value + 1 } })),
        ("no elites milestone though a retained run defeated elites", "elites milestone is below retained run",
            static () => WithRecords(r => r with { MostElites = null })),
        ("no relic milestone though a retained run holds a relic", "relic milestone is below retained run",
            static () => WithRecords(r => r with { BiggestRelicHoard = null })),
        ("salvage milestone below a retained run's", "salvage milestone is below retained run",
            static () => WithRecords(r => r with { HighestSalvage = r.HighestSalvage! with { Value = r.HighestSalvage!.Value - 1 } })),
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
                Career = MetaProfileParts.Recorded.Career with
                {
                    Commanders = new Dictionary<CommanderDefId, CommanderRecord>(MetaProfileParts.Recorded.Career.Commanders)
                    {
                        [Removed] = new(1, 0, [], new(100, RunGrade.D), 1, 0)
                    },
                    Modes = new Dictionary<BattleModeKind, ModeRecord>
                    {
                        [BattleModeKind.TacticalClash] = new(3, 1, 2, MetaProfileParts.Recorded.Career.Records.HighestScore!.Value)
                    }
                }
            }),
        ("commander in run history", "commander in the run history cmd_removed",
            static () => MetaProfileParts.FromRuns([PlayedBy(Removed, MetaProfileParts.Defeat)])),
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
            RunHistoryEntry.Create(
                MetaProfileParts.Entry(seed: 10, victory: false, actReached: 1).Identity,
                new RunOutcome(false, 1, 0, 0, 0),
                MetaProfileParts.Entry(seed: 10, victory: false, actReached: 1).Performance,
                MetaProfileParts.Entry(seed: 10, victory: false, actReached: 1).Build,
                MetaProfileParts.Defeat.CompletedAtUtc)
        ])),
        ("standard victory extracted after act three", static () => MetaProfileParts.FromRuns([
            MetaProfileParts.Entry(seed: 12, victory: true, actReached: RunActs.StandardFinal, breachDepth: 1)
        ])),
        ("victory at deepest depth", static () => MetaProfileParts.FromRuns([
            MetaProfileParts.Entry(seed: 11, victory: true, actReached: RunActs.Total, breachDepth: BreachDepthModifiers.MaxBreachDepth)
        ])),
        ("historical scoring balance patch", HistoricalBalancePatch)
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
        Assert.Equal(parts.Career, restored.Career);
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

    private static MetaProfileParts HistoricalBalancePatch()
    {
        // A run scored under legacy weights/multiplier/grade thresholds preserves its stored values when restored.
        RunHistoryEntry template = MetaProfileParts.Victory;
        RunScoreBreakdown legacyScore = new(
            BaseAndMasteryPoints: 2500,
            FeatPoints: 400,
            DepthMultiplierPercent: 120,
            TotalScore: 3480,
            Grade: RunGrade.S,
            Lines: [new RunScoreLine(RunScoreLineKind.VictoryClear, 1, 2500)],
            Feats: [new RunScoreFeat(RunScoreFeatKind.UnbrokenHull, 400)]);
        RunHistoryEntry historicalEntry = template with { Score = legacyScore };
        return MetaProfileParts.FromRuns([historicalEntry]);
    }

    private static MetaProfileParts Fresh() => new(
        CareerProgress.Empty,
        [],
        [],
        new Dictionary<CommanderDefId, IReadOnlyDictionary<CosmeticSlot, CosmeticDefId>>());

    private static MetaProfileParts WithStreaks(WinStreaks streaks) =>
        MetaProfileParts.Recorded with { Career = MetaProfileParts.Recorded.Career with { Streaks = streaks } };

    private static MetaProfileParts WithRecord(Func<CommanderRecord, CommanderRecord> change) =>
        MetaProfileParts.Recorded with
        {
            Career = MetaProfileParts.Recorded.Career with
            {
                Commanders = new Dictionary<CommanderDefId, CommanderRecord>
                {
                    [MetaProfileParts.Commander] = change(MetaProfileParts.Recorded.Career.Commanders[MetaProfileParts.Commander])
                }
            }
        };

    private static MetaProfileParts WithMode(Func<ModeRecord, ModeRecord> change) =>
        MetaProfileParts.Recorded with
        {
            Career = MetaProfileParts.Recorded.Career with
            {
                Modes = new Dictionary<BattleModeKind, ModeRecord>
                {
                    [BattleModeKind.TacticalClash] = change(MetaProfileParts.Recorded.Career.Modes[BattleModeKind.TacticalClash])
                }
            }
        };

    private static MetaProfileParts WithRecords(Func<CareerRecords, CareerRecords> change) =>
        MetaProfileParts.Recorded with
        {
            Career = MetaProfileParts.Recorded.Career with { Records = change(MetaProfileParts.Recorded.Career.Records) }
        };

    /// <summary>
    /// The victory and a Blitz win at the same depth, with the Tactical Clash record changed: the deepest mode still
    /// matches the deepest commander, so only the per-mode check can catch a lowered depth.
    /// </summary>
    private static MetaProfileParts WinsInBothModes(Func<ModeRecord, ModeRecord> changeTactical)
    {
        RunHistoryEntry blitzWin = MetaProfileParts.Entry(
            seed: 3, victory: true, RunActs.Total, MetaProfileParts.Victory.Identity.BreachDepth, BattleModeKind.RealtimeBlitz);
        MetaProfileParts parts = MetaProfileParts.FromRuns([blitzWin, MetaProfileParts.Victory]);
        return parts with
        {
            Career = parts.Career with
            {
                Modes = new Dictionary<BattleModeKind, ModeRecord>(parts.Career.Modes)
                {
                    [BattleModeKind.TacticalClash] = changeTactical(parts.Career.Modes[BattleModeKind.TacticalClash])
                }
            }
        };
    }

    /// <summary>The hull integrity a victory ends with when it takes no damage, the most a run can keep.</summary>
    private static int FullHullPercent => RunScoreCalculator.HullIntegrityPercent(
        MetaProfileParts.Victory.Performance with { RemainingHp = MetaProfileParts.Victory.Performance.MaxHp });

    /// <summary>
    /// The victory and a rival's defeat, with the highest score milestone naming the rival: its score is the profile's
    /// best, so only the rival's own best can show that the rival never scored it.
    /// </summary>
    private static MetaProfileParts HighestScoreNamingTheRival()
    {
        MetaProfileParts parts = MetaProfileParts.FromRuns([MetaProfileParts.Victory, PlayedBy(MetaProfileParts.Rival, MetaProfileParts.Defeat)]);
        CareerRecords records = parts.Career.Records;
        return parts with
        {
            Career = parts.Career with { Records = records with { HighestScore = records.HighestScore! with { CommanderId = MetaProfileParts.Rival } } }
        };
    }

    /// <summary><paramref name="entry"/> as <paramref name="commander"/> played it, named for its seed and that commander.</summary>
    private static RunHistoryEntry PlayedBy(CommanderDefId commander, RunHistoryEntry entry) => entry with
    {
        Identity = entry.Identity with { CommanderId = commander, RunId = RunIds.For(entry.Identity.Seed, commander, MetaProfileParts.Stamp) }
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
        // Indices 0..19 are top wins (recent window), index 20 is the unretained loss (#51), indices 21..50 are top wins.
        List<RunHistoryEntry> runs = [];
        for (int i = 1; i <= MetaProfile.MaxRecentRuns; i++)
        {
            runs.Add(MetaProfileParts.Entry((ulong)i, victory: true, actReached: RunActs.Total, breachDepth: 3));
        }

        RunHistoryEntry lossTemplate = MetaProfileParts.Entry(9999UL, victory: false, actReached: 1);
        runs.Add(RunHistoryEntry.Create(
            lossTemplate.Identity,
            new RunOutcome(false, 1, 0, 0, 0),
            lossTemplate.Performance,
            lossTemplate.Build,
            lossTemplate.CompletedAtUtc));

        for (int i = MetaProfile.MaxRecentRuns + 1; i <= MetaProfile.MaxLeaderboardRuns; i++)
        {
            runs.Add(MetaProfileParts.Entry((ulong)i, victory: true, actReached: RunActs.Total, breachDepth: 3));
        }

        return MetaProfileParts.FromRuns(runs);
    }
}
