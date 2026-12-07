using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using AstralBreach.Infrastructure.Catalogs;
using AstralBreach.TestSupport;

namespace AstralBreach.Client.Tests.Presentation;

public sealed class CommanderCosmeticLookTests
{
    private readonly JsonContentCatalog _catalog = ShippedContent.Catalog;

    [Fact]
    public void HoverPreviewReevaluatesSetResonanceUsingDomainRules()
    {
        List<HeroCosmeticDefinition> forgeSet = [.. _catalog.Cosmetics.Values
            .Where(c => c.Acquisition.SetId == CosmeticSetId.CrucibleForge)
            .OrderBy(c => c.Slot)];
        Assert.Equal(CosmeticSetRules.PiecesPerSet, forgeSet.Count);

        var commander = new CommanderDefId("vaelis");
        var equipped = new Dictionary<CosmeticSlot, CosmeticDefId>
        {
            [forgeSet[0].Slot] = forgeSet[0].Id,
            [forgeSet[1].Slot] = forgeSet[1].Id
        };
        var snapshot = new HeroCosmeticsSnapshot(
            forgeSet.Select(c => c.Id).ToHashSet(),
            new Dictionary<CommanderDefId, IReadOnlyDictionary<CosmeticSlot, CosmeticDefId>> { [commander] = equipped },
            new Dictionary<CommanderDefId, ActiveCosmeticSetSnapshot>());

        CommanderCosmeticLook baseLook = CommanderCosmeticLook.From(snapshot, commander, _catalog);
        Assert.Null(baseLook.ActiveSet);

        CommanderCosmeticLook previewThree = baseLook.WithPreview(forgeSet[2], _catalog);
        Assert.NotNull(previewThree.ActiveSet);
        Assert.Equal(CosmeticSetId.CrucibleForge, previewThree.ActiveSet!.SetId);
        Assert.Equal(3, previewThree.ActiveSet.EquippedCount);
        Assert.True(previewThree.ActiveSet.HasResonance);
        Assert.False(previewThree.ActiveSet.IsComplete);
    }
}
