using AstralBreach.Client.Scenes.UI.Forge;
using AstralBreach.Domain.Primitives;
using AstralBreach.TestSupport;

namespace AstralBreach.Client.Tests.Scenes.UI.Forge;

public sealed class ForgeConfirmMapperTests
{
    private readonly ForgeDecks _decks = new(ShippedContent.Catalog);
    private readonly ForgeSelection _selection = new();

    [Fact]
    public void TheUpgradeWaitsForACard()
    {
        Assert.Equal(
            new ForgeConfirmModel(false, "Select an unupgraded schematic to upgrade."),
            ForgeConfirmMapper.Upgrade(Forge(), _selection));
    }

    [Fact]
    public void TheUpgradeIsReadyOnceACardIsPicked()
    {
        _selection.PickUpgradeCard(new RunCardId(5));

        Assert.Equal(
            new ForgeConfirmModel(true, "Ready: Upgrade [Mana Relay] (-1 ⚡)."),
            ForgeConfirmMapper.Upgrade(Forge(), _selection));
    }

    [Fact]
    public void TheEnchantmentWaitsForACardAndAnEnchantment()
    {
        var waiting = new ForgeConfirmModel(false, "Select both a Unit/Banner card and a Foundry Enchantment.");
        Assert.Equal(waiting, ForgeConfirmMapper.Enchant(Forge(), _selection));

        _selection.PickEnchantCard(new RunCardId(7));
        Assert.Equal(waiting, ForgeConfirmMapper.Enchant(Forge(), _selection));

        var enchantmentOnly = new ForgeSelection();
        enchantmentOnly.PickEnchantment(_decks.Bastion.Id);
        Assert.Equal(waiting, ForgeConfirmMapper.Enchant(Forge(), enchantmentOnly));
    }

    [Fact]
    public void TheEnchantmentIsReadyOnceBothArePicked()
    {
        _selection.PickEnchantCard(new RunCardId(7));
        _selection.PickEnchantment(_decks.Bastion.Id);

        Assert.Equal(
            new ForgeConfirmModel(true, "Ready: Bind [Bastion Plating] onto [Astral Railgunner]."),
            ForgeConfirmMapper.Enchant(Forge(), _selection));
    }

    /// <summary>Card 7 is in the deck but takes no further upgrade, so the enchant tab shows it and the upgrade tab doesn't.</summary>
    [Fact]
    public void APickedCardTheUpgradeTabDoesNotShowIsACallerBug()
    {
        _selection.PickUpgradeCard(new RunCardId(7));

        InvalidOperationException error = Assert.Throws<InvalidOperationException>(() => ForgeConfirmMapper.Upgrade(Forge(), _selection));
        Assert.Equal("The card picked on the upgrade tab (7) isn't one the upgrade tab shows.", error.Message);
    }

    [Fact]
    public void APickedCardTheEnchantTabDoesNotShowIsACallerBug()
    {
        _selection.PickEnchantCard(new RunCardId(99));
        _selection.PickEnchantment(_decks.Bastion.Id);

        InvalidOperationException error = Assert.Throws<InvalidOperationException>(() => ForgeConfirmMapper.Enchant(Forge(), _selection));
        Assert.Equal("The card picked on the enchant tab (99) isn't one the enchant tab shows.", error.Message);
    }

    [Fact]
    public void APickedEnchantmentTheEnchantTabDoesNotShowIsACallerBug()
    {
        _selection.PickEnchantCard(new RunCardId(7));
        _selection.PickEnchantment(new EnchantmentDefId("ench_not_in_the_catalog"));

        InvalidOperationException error = Assert.Throws<InvalidOperationException>(() => ForgeConfirmMapper.Enchant(Forge(), _selection));
        Assert.Equal("The enchantment picked on the enchant tab (ench_not_in_the_catalog) isn't one the enchant tab shows.", error.Message);
    }

    private ForgeCampModel Forge() => _decks.Forge([_decks.Catalog.Upgradable(5, _decks.Banner), _decks.Catalog.Upgraded(7, _decks.Unit)]);
}
