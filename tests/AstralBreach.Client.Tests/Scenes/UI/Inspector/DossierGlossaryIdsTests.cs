using System.Collections.Immutable;
using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.UI.Inspector;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Tests.Scenes.UI.Inspector;

public sealed class DossierGlossaryIdsTests
{
    private static readonly ImmutableArray<string> SlotCategories = ["Weapon", "Armor", "Aura", "Augment"];

    [Fact]
    public void EveryEntryTheDossierOpensIsInTheGlossary()
    {
        IEnumerable<string> ids =
        [
            DossierGlossaryIds.LegendaryHero, DossierGlossaryIds.Ascension, DossierGlossaryIds.Reforming, DossierGlossaryIds.Thorns,
            DossierGlossaryIds.Freeze, DossierGlossaryIds.Stars, DossierGlossaryIds.Fracture,
            .. SlotCategories.Select(DossierGlossaryIds.Slot),
            .. Enum.GetValues<UnitTrait>().Select(DossierGlossaryIds.Trait),
            .. Enum.GetValues<StatusType>().Select(DossierGlossaryIds.Status),
            .. Enum.GetValues<MovementArchetype>().Select(DossierGlossaryIds.Archetype)
        ];

        Assert.All(ids, id => Assert.NotNull(KeywordGlossary.FindById(id)));
    }

    [Fact]
    public void ASlotIsReadWhateverItsCaseAndSpacing() => Assert.Equal("weapon", DossierGlossaryIds.Slot("  WEAPON "));

    [Fact]
    public void AnyOtherSlotOpensTheAugmentEntry() => Assert.Equal("augment", DossierGlossaryIds.Slot("Banner"));

    [Fact]
    public void ATraitOpensItsTraitEntry() => Assert.Equal("trait_eclipse", DossierGlossaryIds.Trait(UnitTrait.Eclipse));

    [Fact]
    public void ASwarmUnitsArchetypeOpensTheSwarmTrait() => Assert.Equal("trait_swarm", DossierGlossaryIds.Archetype(MovementArchetype.Swarm));
}
