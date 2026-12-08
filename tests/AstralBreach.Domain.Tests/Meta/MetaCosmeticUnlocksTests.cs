using System.Collections.Frozen;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Meta;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;
using AstralBreach.Domain.Tests.Run;
using AstralBreach.TestSupport;

namespace AstralBreach.Domain.Tests.Meta;

public sealed class MetaCosmeticUnlocksTests
{
    private static readonly CosmeticDefId Laurel = new("cos_crown_breach_laurel");
    private static readonly CosmeticDefId Corona = new("cos_aura_solar_corona");
    private static readonly CosmeticDefId Prism = new("cos_frame_prismatic_prism");
    private static readonly CosmeticDefId Singularity = new("cos_crown_singularity_ring");
    private static readonly CosmeticDefId Slipstream = new("cos_aura_slipstream_rings");
    private static readonly CosmeticDefId DropOnly = new("cos_aura_hex_shards");

    [Fact]
    public void EarnedFromRunRespectsVictoryDepthGradeAndOwnedFiltering()
    {
        TestContent catalog = BuildCatalog();

        RunHistoryEntry depthZeroWin = Entry(seed: 1UL, victory: true, breachDepth: 0, battlesWon: 1);
        Assert.Equal<CosmeticDefId>([Laurel], MetaCosmeticUnlocks.EarnedFromRun(depthZeroWin, catalog, FrozenSet<CosmeticDefId>.Empty));

        RunHistoryEntry depthThreeDefeat = Entry(seed: 2UL, victory: false, breachDepth: 3, battlesWon: 1);
        Assert.Empty(MetaCosmeticUnlocks.EarnedFromRun(depthThreeDefeat, catalog, FrozenSet<CosmeticDefId>.Empty));

        RunHistoryEntry depthFiveHighScoreWin = Entry(seed: 3UL, victory: true, breachDepth: 5, battlesWon: 80);
        Assert.Equal<CosmeticDefId>(
            [Slipstream, Corona, Laurel, Singularity, Prism],
            MetaCosmeticUnlocks.EarnedFromRun(depthFiveHighScoreWin, catalog, FrozenSet<CosmeticDefId>.Empty));

        var alreadyOwned = new HashSet<CosmeticDefId> { Laurel, Prism };
        Assert.Equal<CosmeticDefId>(
            [Slipstream, Corona, Singularity],
            MetaCosmeticUnlocks.EarnedFromRun(depthFiveHighScoreWin, catalog, alreadyOwned));
    }

    [Fact]
    public void MetaProfileRecordRunWithCatalogUnlocksEarnedMasteryAndIsIdempotent()
    {
        TestContent catalog = BuildCatalog();
        RunHistoryEntry entry = Entry(seed: 10UL, victory: true, breachDepth: 3, battlesWon: 1);

        MetaProfile recorded = MetaProfile.Empty.RecordRun(entry, catalog);

        Assert.Equal([Corona, Laurel, Prism], recorded.UnlockedCosmeticIds);
        Assert.Same(recorded, recorded.RecordRun(entry, catalog));
    }

    [Fact]
    public void ARecordedRunKeepsTheMasteryCosmeticsItUnlockedAndALaterRunUnlocksOnlyWhatIsNew()
    {
        TestContent catalog = BuildCatalog();
        RunHistoryEntry first = Entry(seed: 10UL, victory: true, breachDepth: 3, battlesWon: 1);
        RunHistoryEntry second = Entry(seed: 11UL, victory: true, breachDepth: 5, battlesWon: 80);
        RunHistoryEntry third = Entry(seed: 12UL, victory: true, breachDepth: 5, battlesWon: 80);

        MetaProfile profile = MetaProfile.Empty.RecordRun(first, catalog).RecordRun(second, catalog).RecordRun(third, catalog);

        Assert.Equal<CosmeticDefId>([Corona, Laurel, Prism], profile.GetRecordedRun(first.Identity.RunId).MasteryUnlocks.CosmeticIds);
        Assert.Equal<CosmeticDefId>([Slipstream, Singularity], profile.GetRecordedRun(second.Identity.RunId).MasteryUnlocks.CosmeticIds);
        Assert.Empty(profile.GetRecordedRun(third.Identity.RunId).MasteryUnlocks.CosmeticIds);
        Assert.Equal<CosmeticDefId>([Corona, Laurel, Prism, Slipstream, Singularity], profile.UnlockedCosmeticIds);
    }

    [Fact]
    public void ADefeatThatEarnsNothingRecordsNoMasteryUnlocks()
    {
        RunHistoryEntry defeat = Entry(seed: 13UL, victory: false, breachDepth: 3, battlesWon: 1);

        MetaProfile profile = MetaProfile.Empty.RecordRun(defeat, BuildCatalog());

        Assert.Empty(profile.GetRecordedRun(defeat.Identity.RunId).MasteryUnlocks.CosmeticIds);
    }

    [Fact]
    public void ARunThatAlreadyCarriesMasteryUnlocksCannotBeRecorded()
    {
        RunHistoryEntry entry = Entry(seed: 14UL, victory: true, breachDepth: 3, battlesWon: 1) with
        {
            MasteryUnlocks = new RunMasteryUnlocks([Laurel])
        };

        Assert.Throws<ArgumentException>(() => MetaProfile.Empty.RecordRun(entry, BuildCatalog()));
    }

    [Fact]
    public void UnlockCosmeticsAddsOnlyNewCosmeticsAndReturnsSelfWhenNothingIsAdded()
    {
        MetaProfile first = MetaProfile.Empty.UnlockCosmetics([Laurel, Corona, Laurel]);
        Assert.Equal([Laurel, Corona], first.UnlockedCosmeticIds);

        MetaProfile same = first.UnlockCosmetics([Laurel, Corona]);
        Assert.Same(first, same);
    }

    private static TestContent BuildCatalog()
    {
        HeroCosmeticDefinition[] cosmetics =
        [
            TestCosmetics.InStyle(Laurel.Value, CosmeticStyle.LaurelArc).UnlockedBy(new BreachDepthVictoryUnlock(0)),
            TestCosmetics.InStyle(Corona.Value, CosmeticStyle.CoronaRings).UnlockedBy(new BreachDepthVictoryUnlock(1)),
            TestCosmetics.InStyle(Prism.Value, CosmeticStyle.PrismFoil).UnlockedBy(new BreachDepthVictoryUnlock(3)),
            TestCosmetics.InStyle(Singularity.Value, CosmeticStyle.OrbitDiadem).UnlockedBy(new BreachDepthVictoryUnlock(5)),
            TestCosmetics.InStyle(Slipstream.Value, CosmeticStyle.KineticBands).UnlockedBy(new RunGradeUnlock(RunGrade.S)),
            TestCosmetics.InStyle(DropOnly.Value, CosmeticStyle.HexShards).UnlockedBy(new BattleTrophyUnlock(TrophyTier.EliteAndBoss)),
        ];
        return new TestContent(MetaProfileParts.Content.Commanders.Values.First())
        {
            Cosmetics = cosmetics.ToDictionary(static c => c.Id),
        };
    }

    private static RunHistoryEntry Entry(ulong seed, bool victory, int breachDepth, int battlesWon) =>
        RunHistoryEntry.Create(
            new RunIdentity(RunIds.For(seed, MetaProfileParts.Commander, MetaProfileParts.Stamp), seed, MetaProfileParts.Commander, BattleModeKind.TacticalClash, breachDepth),
            new RunOutcome(victory, victory ? RunActs.Total : 1, battlesWon, ElitesDefeated: 0, FloorsCleared: battlesWon),
            new RunPerformance(victory ? 40 : 0, MaxHp: 80, FinalSalvage: 0, DeckSize: 4, UpgradedCards: 0, EnchantedCards: 0, EquippedGearCount: 0),
            new RunBuildSummary([MetaProfileParts.StarterRelic], [MetaProfileParts.StrikeCard, MetaProfileParts.StrikeCard, MetaProfileParts.StrikeCard, MetaProfileParts.StrikeCard]),
            new DateTimeOffset(2026, 12, 1, 0, 0, 0, TimeSpan.Zero));
}
