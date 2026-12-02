using AstralBreach.Client.Scenes.UI.Forge;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Tests.Scenes.UI.Forge;

public sealed class ForgeSelectionTests
{
    private static readonly EnchantmentDefId Bastion = new("ench_bastion");

    private readonly ForgeSelection _selection = new();

    [Fact]
    public void NothingStartsPicked()
    {
        Assert.Null(_selection.UpgradeCard);
        Assert.Null(_selection.EnchantCard);
        Assert.Null(_selection.Enchantment);
    }

    [Fact]
    public void EachPickReplacesTheLastOfItsKindAndLeavesTheOthers()
    {
        _selection.PickUpgradeCard(5);
        _selection.PickEnchantCard(7);
        _selection.PickEnchantment(Bastion);

        _selection.PickUpgradeCard(6);

        Assert.Equal(6, _selection.UpgradeCard);
        Assert.Equal(7, _selection.EnchantCard);
        Assert.Equal(Bastion, _selection.Enchantment);
    }

    [Fact]
    public void ClearingDropsEveryPick()
    {
        _selection.PickUpgradeCard(5);
        _selection.PickEnchantCard(7);
        _selection.PickEnchantment(Bastion);

        _selection.Clear();

        Assert.Null(_selection.UpgradeCard);
        Assert.Null(_selection.EnchantCard);
        Assert.Null(_selection.Enchantment);
    }
}
