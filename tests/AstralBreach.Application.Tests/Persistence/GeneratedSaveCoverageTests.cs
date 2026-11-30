using System.Collections.Immutable;
using System.Text.Json;
using System.Text.Json.Nodes;
using AstralBreach.Application.Tests.Persistence.GeneratedSaves;
using AstralBreach.Domain.Meta;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Tests.Persistence;

/// <summary>
/// Guards the generated saves against quietly shrinking: the round trip only proves the mapping for states
/// they contain, so they must reach every run phase and a real value for every member that may be null or empty.
/// </summary>
public sealed class GeneratedSaveCoverageTests
{
    /// <summary>Run members a fresh run leaves empty, so saves of early states alone would never exercise them.</summary>
    private static readonly ImmutableArray<string> MembersAFreshRunLeavesEmpty =
    [
        "run.currentNodeId",
        "run.pendingReward",
        "run.activeShop",
        "run.activeEventId",
        "run.lastEventSummary",
        "run.itemStash",
        "run.commanderEquippedItemIds",
        "run.pendingActTransition",
        "run.breachDepth",
        "run.activeVault",
        "run.activeArmory",
        "run.recentlyOfferedCardIds",
        "run.victoryCosmeticReward"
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

    [Fact]
    public void RunSavesReachEveryRunPhase()
    {
        HashSet<string> covered = CoveredRunKeys();

        Assert.All(
            Enum.GetNames<RunPhase>(),
            phase => Assert.Contains(SaveCoverage.PhaseKeyPrefix + JsonNamingPolicy.CamelCase.ConvertName(phase), covered));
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

        Assert.Contains(profiles, static p => p["recentRuns"]!.AsArray().Count == MetaProfile.MaxRecentRuns);
        Assert.Contains(profiles, static p => p["unlockedCosmeticIds"]!.AsArray().Count > 0);
        Assert.Contains(profiles, static p => p["equippedCosmeticsByCommander"]!.AsObject().Count > 1);
    }

    private static HashSet<string> CoveredRunKeys() =>
        [.. GeneratedSaveSet.OfKind(SaveFileKind.Run).SelectMany(static save => SaveCoverage.RunKeys(save.Root()))];
}
