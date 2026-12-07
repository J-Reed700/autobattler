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
    public void CheckCosmeticsReportsStyleSlotMismatchInvalidSetsAndEmptyDropPools()
    {
        JsonContentCatalog real = ShippedContent.Catalog;
        SyntheticContentCatalog broken = SyntheticContentCatalog.CopyOf(real);
        HeroCosmeticDefinition laurel = real.GetCosmetic(Laurel);
        broken.Put(laurel with
        {
            Look = laurel.Look with { Style = CosmeticStyle.HexShards },
            Acquisition = new CosmeticAcquisition(CosmeticSetId.MachVanguard, CosmeticUnlockRule.EliteAndBoss),
        });
        broken.RetainCosmetics(c => c.Acquisition.Unlock.Kind != CosmeticUnlockKind.ActBossDrop);

        ContentValidationReport report = ContentValidator.CreateDefault().Validate(
            new LoadedContent<SyntheticContentCatalog>(broken, [], TestHelpers.RealSources()));

        Assert.Contains(report.Problems, p =>
            p.Kind == ContentProblemKind.CosmeticStyleSlotMismatch &&
            p.Location == $"cosmetics.json: Cosmetics[{Laurel.Value}].Style" &&
            p.Value == nameof(CosmeticStyle.HexShards));
        Assert.Contains(report.Problems, p => p.Kind == ContentProblemKind.InvalidCosmeticSet && p.Value == nameof(CosmeticSetId.CitadelCommand));
        Assert.Contains(report.Problems, p => p.Kind == ContentProblemKind.InvalidCosmeticSet && p.Value == nameof(CosmeticSetId.MachVanguard));
        Assert.Contains(report.Problems, p => p.Kind == ContentProblemKind.EmptyCosmeticDropPool && p.Value == nameof(CosmeticUnlockKind.ActBossDrop));
    }

    [Fact]
    public void MetaProgressionEvaluatesActiveSetAtThreeAndFourPiecesInSnapshot()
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
        Assert.Equal(new ActiveCosmeticSetSnapshot(CosmeticSetId.CitadelCommand, 3, 4, HasResonance: true, IsComplete: false), three);

        meta.EquipCosmetic(Vaelis, Pinions);
        ActiveCosmeticSetSnapshot? four = meta.GetSnapshot().Cosmetics.ActiveSetFor(Vaelis);
        Assert.NotNull(four);
        Assert.Equal(new ActiveCosmeticSetSnapshot(CosmeticSetId.CitadelCommand, 4, 4, HasResonance: true, IsComplete: true), four);
    }
}
