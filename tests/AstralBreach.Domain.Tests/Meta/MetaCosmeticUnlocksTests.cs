using System.Collections.Frozen;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Meta;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;
using AstralBreach.Domain.Tests.Run;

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
            Cosmetic(Laurel, CosmeticSlot.Crown, CosmeticStyle.LaurelArc, CosmeticUnlockRule.ForBreachDepthVictory(0)),
            Cosmetic(Corona, CosmeticSlot.Aura, CosmeticStyle.CoronaRings, CosmeticUnlockRule.ForBreachDepthVictory(1)),
            Cosmetic(Prism, CosmeticSlot.Frame, CosmeticStyle.PrismFoil, CosmeticUnlockRule.ForBreachDepthVictory(3)),
            Cosmetic(Singularity, CosmeticSlot.Crown, CosmeticStyle.OrbitDiadem, CosmeticUnlockRule.ForBreachDepthVictory(5)),
            Cosmetic(Slipstream, CosmeticSlot.Aura, CosmeticStyle.KineticBands, CosmeticUnlockRule.ForRunGrade(RunGrade.S)),
            Cosmetic(DropOnly, CosmeticSlot.Aura, CosmeticStyle.HexShards, CosmeticUnlockRule.EliteAndBoss),
        ];
        return new TestContent(MetaProfileParts.Content.Commanders.Values.First())
        {
            Cosmetics = cosmetics.ToDictionary(static c => c.Id),
        };
    }

    private static HeroCosmeticDefinition Cosmetic(
        CosmeticDefId id,
        CosmeticSlot slot,
        CosmeticStyle style,
        CosmeticUnlockRule unlock) => new(
            id,
            id.Value,
            "Test.",
            slot,
            CosmeticRarity.Mythic,
            new CosmeticLook(style, HexColor.Parse("#FFFFFF"), HexColor.Parse("#000000")),
            new CosmeticAcquisition(CosmeticSetId.CitadelCommand, unlock));

    private static RunHistoryEntry Entry(ulong seed, bool victory, int breachDepth, int battlesWon) =>
        RunHistoryEntry.Create(
            new RunIdentity(RunIds.For(seed, MetaProfileParts.Commander, MetaProfileParts.Stamp), seed, MetaProfileParts.Commander, BattleModeKind.TacticalClash, breachDepth),
            new RunOutcome(victory, victory ? RunActs.Total : 1, battlesWon, ElitesDefeated: 0, FloorsCleared: battlesWon),
            new RunPerformance(victory ? 40 : 0, MaxHp: 80, FinalSalvage: 0, DeckSize: 4, UpgradedCards: 0, EnchantedCards: 0, EquippedGearCount: 0),
            new RunBuildSummary([MetaProfileParts.StarterRelic], [MetaProfileParts.StrikeCard, MetaProfileParts.StrikeCard, MetaProfileParts.StrikeCard, MetaProfileParts.StrikeCard]),
            new DateTimeOffset(2026, 12, 1, 0, 0, 0, TimeSpan.Zero));
}
