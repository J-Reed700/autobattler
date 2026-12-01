using AstralBreach.Client.Presentation;

namespace AstralBreach.Client.Tests.Presentation;

public sealed class ForgeSelectionTextTests
{
    [Fact]
    public void AChoicesButtonReadsSelectedWhileItIsPicked()
    {
        Assert.Equal("SELECTED ✓", ForgeSelectionText.Pick(picked: true));
        Assert.Equal("SELECT", ForgeSelectionText.Pick(picked: false));
    }

    [Fact]
    public void AReadyUpgradeNamesTheCardAndItsCostChange()
    {
        Assert.Equal("Ready: Upgrade [Mana Relay] (-1 ⚡).", ForgeSelectionText.UpgradeReady("Mana Relay", "-1 ⚡"));
    }

    [Fact]
    public void AReadyEnchantmentNamesTheEnchantmentThenTheCard()
    {
        Assert.Equal("Ready: Bind [Bastion Plating] onto [Mana Relay].", ForgeSelectionText.EnchantReady("Bastion Plating", "Mana Relay"));
    }
}
