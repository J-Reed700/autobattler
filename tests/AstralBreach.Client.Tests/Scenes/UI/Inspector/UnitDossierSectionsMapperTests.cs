using AstralBreach.Application.Ports;
using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.UI.Inspector;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using AstralBreach.TestSupport;

namespace AstralBreach.Client.Tests.Scenes.UI.Inspector;

public sealed class UnitDossierSectionsMapperTests
{
    private readonly IContentCatalog _catalog = ShippedContent.Catalog;

    [Fact]
    public void TheActiveCardNamesTheAbilityInMana() => Assert.Equal(
        new DossierSubCardModel("ACTIVE · OVERDRIVE", "Shields allies.", AstralPalette.ManaBlue),
        Map(DossierUnits.Ally.Casting("Overdrive", "Shields allies."), DossierDefinitions.Plain).Active);

    /// <summary>
    /// The card shows the ability the unit casts now, which the snapshot carries, never its definition's kit: a boss's
    /// phase can replace the kit's ability.
    /// </summary>
    [Fact]
    public void TheActiveCardShowsTheAbilityTheSnapshotCarriesNotTheKits() => Assert.Equal(
        new DossierSubCardModel("ACTIVE · SUPERNOVA", "Scorches the whole board.", AstralPalette.ManaBlue),
        Map(DossierUnits.Hostile.Casting("Supernova", "Scorches the whole board."), DossierDefinitions.Plain.Casting("Solar Flare", "Phase 1 attack.")).Active);

    [Fact]
    public void AUnitCastingNothingHasNoActiveCardWhateverItsKit() =>
        Assert.Null(Map(DossierUnits.Ally, DossierDefinitions.Plain.Casting("Solar Flare", "Phase 1 attack.")).Active);

    [Fact]
    public void EachInnateTriggerHasItsOwnBrassCardInOrder() => Assert.Equal(
        [
            new DossierSubCardModel("INNATE · BULWARK PULSE", "Does Bulwark Pulse.", AstralPalette.AccentBrass),
            new DossierSubCardModel("INNATE · SCRAP DROP", "Does Scrap Drop.", AstralPalette.AccentBrass)
        ],
        Map(DossierUnits.Ally, DossierDefinitions.Plain.ListeningWith("Bulwark Pulse", "Scrap Drop")).Innates);

    [Fact]
    public void AUnitWithoutStatusesHasNoStatusSection() => Assert.Null(Map(DossierUnits.Ally, DossierDefinitions.Plain).Statuses);

    [Fact]
    public void EachStatusIsBadgedInTheStatusesOrder()
    {
        UnitSnapshot unit = DossierUnits.Ally.Under(new Dictionary<StatusType, int>
        {
            [StatusType.Overload] = 2,
            [StatusType.PlasmaBurn] = 3
        });

        IReadOnlyList<DossierBadgeModel>? statuses = Map(unit, DossierDefinitions.Plain).Statuses;

        Assert.NotNull(statuses);
        Assert.Equal(["BRN 3", "OVL 2"], statuses.Select(badge => badge.Text));
        Assert.Equal(["plasma_burn", "overload"], statuses.Select(badge => badge.GlossaryId));
        Assert.Equal(AstralPalette.ForStatus(StatusType.PlasmaBurn), statuses[0].Accent);
    }

    [Fact]
    public void EachAttachedAugmentAndEquippedItemHasItsCardInOrder()
    {
        UnitSnapshot unit = DossierUnits.Ally
            .Armed("aug_arm_rail_carbine", "aug_arm_gilded_plate")
            .Equipped("item_vampiric_fang", "item_aegis_core");

        UnitDossierSectionsModel sections = Map(unit, DossierDefinitions.Plain);

        Assert.Equal(["RAIL CARBINE", "GILDED PLATE"], sections.Armaments.Select(card => card.Title));
        Assert.Equal(["VAMPIRIC FANG · COMMON", "AEGIS CORE · COMMON"], sections.Gear.Select(card => card.Title));
    }

    private UnitDossierSectionsModel Map(UnitSnapshot unit, UnitDefinition definition) =>
        UnitDossierSectionsMapper.Map(unit, definition, _catalog);
}
