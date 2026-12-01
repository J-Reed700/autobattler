using AstralBreach.Client.Scenes.UI.Forge;
using AstralBreach.Domain.Primitives;
using static AstralBreach.Client.Tests.Scenes.UI.CatalogDeckCards;

namespace AstralBreach.Client.Tests.Scenes.UI.Forge;

public sealed class ForgeConfirmMapperTests
{
    private readonly ForgeDecks _decks = new(TestContent.LoadCatalog());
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
        _selection.PickUpgradeCard(5);

        Assert.Equal(
            new ForgeConfirmModel(true, "Ready: Upgrade [Mana Relay] (-1 ⚡)."),
            ForgeConfirmMapper.Upgrade(Forge(), _selection));
    }

    [Fact]
    public void APickedUpgradeTheTabDoesNotShowIsACallerBug()
    {
        _selection.PickUpgradeCard(99);

        Assert.Throws<InvalidOperationException>(() => ForgeConfirmMapper.Upgrade(Forge(), _selection));
    }

    [Fact]
    public void TheEnchantmentWaitsForACardAndAnEnchantment()
    {
        var waiting = new ForgeConfirmModel(false, "Select both a Unit/Banner card and a Forge Enchantment.");
        Assert.Equal(waiting, ForgeConfirmMapper.Enchant(Forge(), _selection));

        _selection.PickEnchantCard(7);
        Assert.Equal(waiting, ForgeConfirmMapper.Enchant(Forge(), _selection));

        var enchantmentOnly = new ForgeSelection();
        enchantmentOnly.PickEnchantment(_decks.Bastion.Id);
        Assert.Equal(waiting, ForgeConfirmMapper.Enchant(Forge(), enchantmentOnly));
    }

    [Fact]
    public void TheEnchantmentIsReadyOnceBothArePicked()
    {
        _selection.PickEnchantCard(7);
        _selection.PickEnchantment(_decks.Bastion.Id);

        Assert.Equal(
            new ForgeConfirmModel(true, "Ready: Bind [Bastion Plating] onto [Astral Railgunner]."),
            ForgeConfirmMapper.Enchant(Forge(), _selection));
    }

    [Fact]
    public void PicksTheEnchantTabDoesNotShowAreNamedByTheirFallbacks()
    {
        _selection.PickEnchantCard(99);
        _selection.PickEnchantment(new EnchantmentDefId("ench_not_in_the_catalog"));

        Assert.Equal(
            new ForgeConfirmModel(true, "Ready: Bind [ench_not_in_the_catalog] onto [Card]."),
            ForgeConfirmMapper.Enchant(Forge(), _selection));
    }

    private ForgeCampModel Forge() => _decks.Forge([Upgradable(5, _decks.Banner), Upgraded(7, _decks.Unit)]);
}
