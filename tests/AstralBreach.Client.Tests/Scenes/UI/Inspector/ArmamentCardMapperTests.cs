using AstralBreach.Application.Ports;
using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.UI.Inspector;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Tests.Scenes.UI.Inspector;

public sealed class ArmamentCardMapperTests
{
    private readonly IContentCatalog _catalog = TestContent.LoadCatalog();

    [Fact]
    public void AnArmamentsCardNamesItsSlotItsBonusesAndWhatItDoes()
    {
        ArmamentCardModel card = Map("aug_arm_rail_carbine");

        Assert.Equal("[WEAPON]", card.Slot.Text);
        Assert.Equal("weapon", card.Slot.GlossaryId);
        Assert.Equal("RAIL CARBINE", card.Title);
        Assert.Equal("+7 ATK · +0.1 HST · +1 RNG", card.Bonuses);
        Assert.Equal("Weapon: +7 Attack, +1 Range, +0.10 Haste.", card.Description);
    }

    [Fact]
    public void AnArmamentWearsItsSlotsColor()
    {
        ArmamentCardModel card = Map("aug_arm_gilded_plate");

        Assert.Equal(AstralPalette.ForArmamentCategory("Armor"), card.Accent);
        Assert.Equal(card.Accent, card.Slot.Accent);
    }

    [Fact]
    public void AnAugmentInTheDefaultSlotIsAnAugmentWithoutBonuses()
    {
        ArmamentCardModel card = Map("innate_boss_leviathan_ram");

        Assert.Equal("[AUGMENT]", card.Slot.Text);
        Assert.Equal("augment", card.Slot.GlossaryId);
        Assert.Null(card.Bonuses);
    }

    [Fact]
    public void AnAugmentTheCatalogLacksIsNamedFromItsId()
    {
        ArmamentCardModel card = Map("aug_lost_relay");

        Assert.Equal("[AUGMENT]", card.Slot.Text);
        Assert.Equal("LOST RELAY", card.Title);
        Assert.Equal(DossierText.AugmentFallback, card.Description);
    }

    private ArmamentCardModel Map(string augmentId) => ArmamentCardMapper.Map(new AugmentDefId(augmentId), _catalog);
}
