using AstralBreach.Client.Presentation.Glossary;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Tests.Presentation.Glossary;

public sealed class DossierGlossaryIdsTests
{

    [Fact]
    public void EveryEntryTheDossierOpensIsInTheGlossary()
    {
        IEnumerable<string> ids =
        [
            DossierGlossaryIds.LegendaryHero, DossierGlossaryIds.Ascension, DossierGlossaryIds.Reforming, DossierGlossaryIds.Thorns,
            DossierGlossaryIds.Freeze, DossierGlossaryIds.Stars, DossierGlossaryIds.Fracture,
            .. Enum.GetValues<ArmamentSlot>().Select(DossierGlossaryIds.Slot),
            .. Enum.GetValues<UnitTrait>().Select(DossierGlossaryIds.Trait),
            .. Enum.GetValues<StatusType>().Select(DossierGlossaryIds.Status),
            .. Enum.GetValues<MovementArchetype>().Select(DossierGlossaryIds.Archetype)
        ];

        Assert.All(ids, id => GlossaryLookup.Get(id));
    }

    public static TheoryData<ArmamentSlot> Slots => [.. Enum.GetValues<ArmamentSlot>()];

    [Theory]
    [MemberData(nameof(Slots))]
    public void ASlotOpensTheEntryTitledForIt(ArmamentSlot slot) =>
        Assert.Equal(slot.ToString(), GlossaryLookup.Get(DossierGlossaryIds.Slot(slot)).Title);

    [Fact]
    public void ATraitOpensItsTraitEntry() => Assert.Equal("trait_eclipse", DossierGlossaryIds.Trait(UnitTrait.Eclipse));

    [Fact]
    public void ASwarmUnitsArchetypeOpensTheSwarmTrait() => Assert.Equal("trait_swarm", DossierGlossaryIds.Archetype(MovementArchetype.Swarm));

    [Fact]
    public void AStatusOrArchetypeOutsideTheEnumsHasNoEntry()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => DossierGlossaryIds.Status((StatusType)99));
        Assert.Throws<ArgumentOutOfRangeException>(() => DossierGlossaryIds.Archetype((MovementArchetype)99));
    }
}
