using System.Collections.Frozen;
using AstralBreach.Application.Ports;
using AstralBreach.Application.Services;
using AstralBreach.Application.Snapshots;
using AstralBreach.Application.Validation;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using AstralBreach.Infrastructure.Catalogs;
using AstralBreach.TestSupport;

namespace AstralBreach.Application.Tests;

public sealed class CosmeticValidationAndSnapshotsTests
{
    private static readonly CommanderDefId Vaelis = new("vaelis");
    private static readonly CosmeticDefId Laurel = new("cos_crown_breach_laurel");
    private static readonly CosmeticDefId HexShards = new("cos_aura_hex_shards");
    private static readonly CosmeticDefId BrassTrim = new("cos_frame_brushed_brass");
    private static readonly CosmeticDefId Pinions = new("cos_mantle_hardlight_pinions");

    [Fact]
    public void ASetWithTheRightPieceCountButARepeatedSlotIsInvalid()
    {
        SyntheticContentCatalog broken = SyntheticContentCatalog.CopyOf(ShippedContent.Catalog);
        HeroCosmeticDefinition hexShards = broken.GetCosmetic(HexShards);
        broken.Put(hexShards with { Look = hexShards.Look with { Style = CosmeticStyle.TriSpire } });

        IEnumerable<ContentProblem> problems = Validate(broken, ContentProblemKind.InvalidCosmeticSet);

        ContentProblem problem = Assert.Single(problems);
        Assert.Equal(nameof(CosmeticSetId.CitadelCommand), problem.Value);
    }

    [Fact]
    public void ASetWithTooManyOrTooFewPiecesIsInvalid()
    {
        SyntheticContentCatalog broken = SyntheticContentCatalog.CopyOf(ShippedContent.Catalog);
        HeroCosmeticDefinition laurel = broken.GetCosmetic(Laurel);
        broken.Put(laurel with { Acquisition = laurel.Acquisition with { SetId = CosmeticSetId.MachVanguard } });

        IEnumerable<ContentProblem> problems = Validate(broken, ContentProblemKind.InvalidCosmeticSet);

        Assert.Equal(
            [nameof(CosmeticSetId.CitadelCommand), nameof(CosmeticSetId.MachVanguard)],
            problems.Select(static p => p.Value).Order());
    }

    [Fact]
    public void ABattleDropKindWithNoCosmeticIsReportedAndMasteryKindsAreNot()
    {
        SyntheticContentCatalog broken = SyntheticContentCatalog.CopyOf(ShippedContent.Catalog);
        broken.RetainCosmetics(c => c.Acquisition.Unlock is not (BattleTrophyUnlock { Tier: TrophyTier.ActBoss } or BreachDepthVictoryUnlock));

        IEnumerable<ContentProblem> problems = Validate(broken, ContentProblemKind.EmptyCosmeticDropPool);

        ContentProblem problem = Assert.Single(problems);
        Assert.Equal(nameof(TrophyTier.ActBoss), problem.Value);
    }

    [Fact]
    public void AShippedCosmeticCatalogHasNoCosmeticProblem()
    {
        SyntheticContentCatalog intact = SyntheticContentCatalog.CopyOf(ShippedContent.Catalog);

        Assert.Empty(Validate(intact, ContentProblemKind.InvalidCosmeticSet));
        Assert.Empty(Validate(intact, ContentProblemKind.EmptyCosmeticDropPool));
    }

    [Fact]
    public void MetaProgressionEvaluatesTheActiveSetAtTheResonanceThresholdAndWhenCompleteInSnapshot()
    {
        JsonContentCatalog catalog = ShippedContent.Catalog;
        MetaProgression meta = MetaProgression.Load(new InMemoryMetaRepository(), catalog).Progression;
        meta.UnlockCosmetic(Laurel);
        meta.UnlockCosmetic(HexShards);
        meta.UnlockCosmetic(BrassTrim);
        meta.UnlockCosmetic(Pinions);

        meta.EquipCosmetic(Vaelis, Laurel);
        meta.EquipCosmetic(Vaelis, HexShards);
        Assert.Null(meta.GetSnapshot().Cosmetics.ActiveSetFor(Vaelis));

        meta.EquipCosmetic(Vaelis, BrassTrim);
        ActiveCosmeticSetSnapshot? three = meta.GetSnapshot().Cosmetics.ActiveSetFor(Vaelis);
        Assert.NotNull(three);
        Assert.Equal(new ActiveCosmeticSetSnapshot(CosmeticSetId.CitadelCommand, 3, 4, IsComplete: false), three);

        meta.EquipCosmetic(Vaelis, Pinions);
        ActiveCosmeticSetSnapshot? four = meta.GetSnapshot().Cosmetics.ActiveSetFor(Vaelis);
        Assert.NotNull(four);
        Assert.Equal(new ActiveCosmeticSetSnapshot(CosmeticSetId.CitadelCommand, 4, 4, IsComplete: true), four);
    }

    [Fact]
    public void CosmeticSetSnapshotsAnswerWhatMetaProgressionShowsForTheSameWornPieces()
    {
        JsonContentCatalog catalog = ShippedContent.Catalog;
        var twoWorn = new Dictionary<CosmeticSlot, CosmeticDefId>
        {
            [CosmeticSlot.Crown] = Laurel,
            [CosmeticSlot.Aura] = HexShards,
        };
        var threeWorn = new Dictionary<CosmeticSlot, CosmeticDefId>(twoWorn) { [CosmeticSlot.Frame] = BrassTrim };

        var fourWorn = new Dictionary<CosmeticSlot, CosmeticDefId>(threeWorn) { [CosmeticSlot.Mantle] = Pinions };

        Assert.Null(CosmeticSetSnapshots.Evaluate(twoWorn, catalog));
        Assert.Equal(
            new ActiveCosmeticSetSnapshot(CosmeticSetId.CitadelCommand, 3, 4, IsComplete: false),
            CosmeticSetSnapshots.Evaluate(threeWorn, catalog));
        Assert.Equal(
            new ActiveCosmeticSetSnapshot(CosmeticSetId.CitadelCommand, 4, 4, IsComplete: true),
            CosmeticSetSnapshots.Evaluate(fourWorn, catalog));
    }

    [Fact]
    public void MasteryUnlockRequirementErrorDoesNotSuppressEmptyDropPoolReport()
    {
        SyntheticContentCatalog broken = SyntheticContentCatalog.CopyOf(ShippedContent.Catalog);
        broken.RetainCosmetics(c => c.Acquisition.Unlock is not BattleTrophyUnlock { Tier: TrophyTier.ActBoss });
        var masteryError = new ContentProblem(
            ContentProblemKind.ValueOutOfRange,
            "data/cosmetics.json: Cosmetics[cos_crown_breach_laurel].Unlock.RequiredBreachDepth",
            "99");

        IEnumerable<ContentProblem> problems = ContentValidator.CreateDefault()
            .Validate(new LoadedContent<SyntheticContentCatalog>(broken, [masteryError], TestHelpers.RealSources()))
            .Problems.Where(static problem => problem.Kind == ContentProblemKind.EmptyCosmeticDropPool);

        ContentProblem problem = Assert.Single(problems);
        Assert.Equal(nameof(TrophyTier.ActBoss), problem.Value);
    }

    [Fact]
    public void HeroCosmeticsSnapshotAnswersWhetherACommanderWearsACosmetic()
    {
        HeroCosmeticDefinition laurel = ShippedContent.Catalog.GetCosmetic(Laurel);
        var otherCommander = new CommanderDefId("solarius");
        var wearing = new HeroCosmeticsSnapshot(
            new[] { Laurel }.ToFrozenSet(),
            new Dictionary<CommanderDefId, IReadOnlyDictionary<CosmeticSlot, CosmeticDefId>>
            {
                [Vaelis] = new Dictionary<CosmeticSlot, CosmeticDefId> { [laurel.Slot] = Laurel }
            },
            FrozenDictionary<CommanderDefId, ActiveCosmeticSetSnapshot>.Empty);

        Assert.True(wearing.IsWorn(Vaelis, laurel));
        Assert.Equal(Laurel, wearing.EquippedIn(Vaelis, laurel.Slot));
        Assert.False(wearing.IsWorn(otherCommander, laurel));
        Assert.Null(wearing.EquippedIn(otherCommander, laurel.Slot));
        Assert.False(HeroCosmeticsSnapshot.Empty.IsWorn(Vaelis, laurel));
    }

    private static IEnumerable<ContentProblem> Validate(SyntheticContentCatalog catalog, ContentProblemKind kind) =>
        ContentValidator.CreateDefault()
            .Validate(new LoadedContent<SyntheticContentCatalog>(catalog, [], TestHelpers.RealSources()))
            .Problems.Where(problem => problem.Kind == kind);
}
