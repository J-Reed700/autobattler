using AstralBreach.Domain.Content;
using AstralBreach.Domain.Meta;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Tests.Meta;

/// <summary>What a restored profile may claim about the cosmetics it has: the mastery its recorded runs unlocked, and the slots its commanders wear them in.</summary>
public sealed class MetaProfileContentRulesTests
{
    private static readonly CosmeticDefId Removed = new("cos_removed");

    [Fact]
    public void RunsThatUnlockedWhatTheProfileOwnsAreRestored()
    {
        MetaProfileParts parts = MetaProfileParts.Recorded with
        {
            UnlockedCosmeticIds = [MetaProfileParts.Crown, MetaProfileParts.Aura],
            RecordedRuns = Unlocking([MetaProfileParts.Aura], [MetaProfileParts.Crown])
        };

        MetaProfile restored = parts.Restore();

        Assert.Equal<CosmeticDefId>([MetaProfileParts.Aura], restored.RecordedRuns[0].MasteryUnlocks.CosmeticIds);
        Assert.Equal<CosmeticDefId>([MetaProfileParts.Crown], restored.RecordedRuns[1].MasteryUnlocks.CosmeticIds);
    }

    [Fact]
    public void ARunCannotHaveUnlockedACosmeticTheProfileDoesNotOwn()
    {
        MetaProfileParts parts = MetaProfileParts.Recorded with { RecordedRuns = Unlocking([MetaProfileParts.Aura], []) };

        UnreachableStateException error = Assert.Throws<UnreachableStateException>(parts.Restore);

        Assert.Contains("unlocked cosmetic 'cos_aura', which the profile does not own", error.Message);
    }

    [Fact]
    public void ARunCannotHaveUnlockedABattleDropTrophy()
    {
        MetaProfileParts parts = MetaProfileParts.Recorded with
        {
            UnlockedCosmeticIds = [MetaProfileParts.Crown, MetaProfileParts.Trophy],
            RecordedRuns = Unlocking([MetaProfileParts.Trophy], [])
        };

        UnreachableStateException error = Assert.Throws<UnreachableStateException>(parts.Restore);

        Assert.Contains("unlocked cosmetic 'cos_trophy', which that run did not earn", error.Message);
    }

    [Fact]
    public void ARunCannotHaveUnlockedMasteryItsDepthDidNotReach()
    {
        MetaProfileParts parts = MetaProfileParts.Recorded with
        {
            UnlockedCosmeticIds = [MetaProfileParts.Crown, MetaProfileParts.Deep],
            RecordedRuns = Unlocking([MetaProfileParts.Deep], [])
        };

        UnreachableStateException error = Assert.Throws<UnreachableStateException>(parts.Restore);

        Assert.Contains("unlocked cosmetic 'cos_deep', which that run did not earn", error.Message);
    }

    [Fact]
    public void ARunCannotHaveUnlockedAVictoryCosmeticByDefeat()
    {
        MetaProfileParts parts = MetaProfileParts.Recorded with
        {
            UnlockedCosmeticIds = [MetaProfileParts.Crown, MetaProfileParts.Aura],
            RecordedRuns = Unlocking([], [MetaProfileParts.Aura])
        };

        UnreachableStateException error = Assert.Throws<UnreachableStateException>(parts.Restore);

        Assert.Contains("unlocked cosmetic 'cos_aura', which that run did not earn", error.Message);
    }

    [Fact]
    public void ACommanderCannotWearACosmeticInASlotItIsNotMadeFor()
    {
        MetaProfileParts parts = MetaProfileParts.Recorded with
        {
            EquippedCosmeticsByCommander = MetaProfileParts.Wearing(MetaProfileParts.Commander, CosmeticSlot.Aura, MetaProfileParts.Crown)
        };

        UnreachableStateException error = Assert.Throws<UnreachableStateException>(parts.Restore);

        Assert.Contains("wearing cos_crown in its Aura slot", error.Message);
    }

    [Fact]
    public void TwoRunsCannotHaveUnlockedTheSameCosmetic()
    {
        MetaProfileParts parts = MetaProfileParts.Recorded with
        {
            RecordedRuns = Unlocking([MetaProfileParts.Crown], [MetaProfileParts.Crown])
        };

        UnreachableStateException error = Assert.Throws<UnreachableStateException>(parts.Restore);

        Assert.Contains("cosmetic 'cos_crown' unlocked by more than one run", error.Message);
    }

    [Fact]
    public void ARunCannotHaveUnlockedACosmeticTheContentNoLongerDefines()
    {
        MetaProfileParts parts = MetaProfileParts.Recorded with
        {
            UnlockedCosmeticIds = [MetaProfileParts.Crown, Removed],
            RecordedRuns = Unlocking([Removed], [])
        };

        UnknownContentException error = Assert.Throws<UnknownContentException>(parts.Restore);

        Assert.Contains("cosmetic unlocked by a run cos_removed", error.Message);
    }

    /// <summary>The recorded profile's two runs, newest first, each claiming the mastery unlocks given.</summary>
    private static RunHistoryEntry[] Unlocking(CosmeticDefId[] newest, CosmeticDefId[] older) =>
    [
        MetaProfileParts.Recorded.RecordedRuns[0] with { MasteryUnlocks = new RunMasteryUnlocks([.. newest]) },
        MetaProfileParts.Recorded.RecordedRuns[1] with { MasteryUnlocks = new RunMasteryUnlocks([.. older]) }
    ];
}
