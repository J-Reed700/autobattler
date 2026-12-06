using System.Collections.Immutable;
using System.Text.Json;
using System.Text.Json.Nodes;
using AstralBreach.Application.Ports;
using AstralBreach.Application.Services;
using AstralBreach.Application.Tests.Persistence.GeneratedSaves;
using AstralBreach.Domain.Meta;
using AstralBreach.Domain.Primitives;
using AstralBreach.Infrastructure.Catalogs;
using AstralBreach.TestSupport;

namespace AstralBreach.Application.Tests.Persistence;

/// <summary>
/// Guards the generated saves against quietly shrinking: the round trip only proves the mapping for states
/// they contain, so they must reach every run phase a save can be in and a real value for every member that may be
/// null or empty.
/// </summary>
public sealed class GeneratedSaveCoverageTests
{
    /// <summary>The session deletes its save once a run ends, so no save is ever in these phases.</summary>
    private static readonly ImmutableArray<RunPhase> PhasesThatEndTheRun = [RunPhase.Victory, RunPhase.Defeat];

    /// <summary>Run members a fresh run leaves empty, so saves of early states alone would never exercise them.</summary>
    private static readonly ImmutableArray<string> MembersAFreshRunLeavesEmpty =
    [
        "run.currentNodeId",
        "run.pendingReward",
        "run.activeShop",
        "run.activeEventId",
        "run.lastOutcome",
        "run.itemStash",
        "run.commanderEquippedItemIds",
        "run.pendingActTransition",
        "run.breachDepth",
        "run.activeVault",
        "run.activeArmory",
        "run.recentlyOfferedCardIds"
    ];

    public static TheoryData<string> FreshRunEmptyMembers() => new(MembersAFreshRunLeavesEmpty);

    public static TheoryData<string, string> NullableMembers()
    {
        var data = new TheoryData<string, string>();
        foreach (SaveFileKind kind in Enum.GetValues<SaveFileKind>())
        {
            foreach (string path in NullableSaveMembers.Of(kind))
            {
                data.Add(kind.ToString(), path);
            }
        }

        return data;
    }

    public static TheoryData<RunPhase> EndingPhases() => new(PhasesThatEndTheRun);

    [Fact]
    public void RunSavesReachEveryPhaseARunIsSavedIn()
    {
        HashSet<string> covered = CoveredRunKeys();

        Assert.All(
            Enum.GetValues<RunPhase>().Except(PhasesThatEndTheRun),
            phase => Assert.Contains(SaveCoverage.PhaseKeyPrefix + PhaseName(phase), covered));
    }

    /// <summary>
    /// No save of an ended run exists to cover, so one claiming to be is damage, refused by the restore whatever else
    /// the save holds.
    /// </summary>
    [Theory]
    [MemberData(nameof(EndingPhases))]
    public void ARunSaveInAPhaseThatEndsTheRunIsCorrupt(RunPhase phase)
    {
        JsonContentCatalog catalog = ShippedContent.Catalog;
        using var directory = new TempSaveDirectory();
        string path = directory.PathFor("ended_run.json");

        Assert.All(GeneratedSaveSet.OfKind(SaveFileKind.Run), save =>
        {
            JsonObject root = save.Root();
            root["run"]!["phase"] = PhaseName(phase);
            File.WriteAllText(path, root.ToJsonString());

            SaveLoadResult<ResumableRun> inspection = RunSaveRestore.Inspect(catalog, path);

            Assert.Equal(SaveLoadStatus.Corrupt, inspection.Status);
            Assert.Contains("has ended", inspection.Diagnostic, StringComparison.Ordinal);
        });
    }

    [Theory]
    [MemberData(nameof(FreshRunEmptyMembers))]
    public void RunSavesHoldAValueForMemberAFreshRunLeavesEmpty(string memberPath)
    {
        Assert.Contains(memberPath, CoveredRunKeys());
    }

    [Theory]
    [MemberData(nameof(NullableMembers))]
    public void SavesHoldAValueForNullableMember(string kind, string memberPath)
    {
        Assert.Contains(
            GeneratedSaveSet.OfKind(Enum.Parse<SaveFileKind>(kind)),
            save => SaveCoverage.NonDefaultPaths(save.Root()).Contains(memberPath, StringComparer.Ordinal));
    }

    [Fact]
    public void MetaSavesHaveAFullHistoryAndCosmeticsUnlockedAndEquippedOnSeveralCommanders()
    {
        JsonObject[] profiles = [.. GeneratedSaveSet.OfKind(SaveFileKind.Meta).Select(static save => save.Root()["profile"]!.AsObject())];

        Assert.Contains(profiles, static p => p["recordedRuns"]!.AsArray().Count >= MetaProfile.MaxRecentRuns);
        Assert.Contains(profiles, static p => p["unlockedCosmeticIds"]!.AsArray().Count > 0);
        Assert.Contains(profiles, static p => p["equippedCosmeticsByCommander"]!.AsObject().Count > 1);
    }

    private static string PhaseName(RunPhase phase) => JsonNamingPolicy.CamelCase.ConvertName(phase.ToString());

    private static HashSet<string> CoveredRunKeys() =>
        [.. GeneratedSaveSet.OfKind(SaveFileKind.Run).SelectMany(static save => SaveCoverage.RunKeys(save.Root()))];
}
