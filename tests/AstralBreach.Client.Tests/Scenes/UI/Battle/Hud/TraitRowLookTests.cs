using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Scenes.UI.Battle.Hud;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Tests.Scenes.UI.Battle.Hud;

public sealed class TraitRowLookTests
{
    [Fact]
    public void ARowNamesItsTraitCountsItsUnitsAndOpensItsCodexEntry()
    {
        TraitRowLook row = TraitRowLook.For(new TraitSynergySnapshot(UnitTrait.Forge, 2, 1, 4, "+1 Star each pulse"));

        Assert.Equal(
            new TraitRowLook(UnitTrait.Forge, 1, "FORGE", "(2/4)", "+1 Star each pulse\n\nClick to open Trait & Keyword Codex", "trait_forge"),
            row);
        Assert.True(row.IsActive);
    }

    [Fact]
    public void ARowWithNoBonusYetOnlyOffersTheCodex()
    {
        TraitRowLook row = TraitRowLook.For(new TraitSynergySnapshot(UnitTrait.Eclipse, 1, 0, 2, " "));

        Assert.Equal("Click to open Trait & Keyword Codex", row.Tooltip);
        Assert.False(row.IsActive);
    }

    [Fact]
    public void ARowPastItsFirstTierStaysActive()
    {
        Assert.True(TraitRowLook.For(new TraitSynergySnapshot(UnitTrait.Aegis, 4, 2, 6, "Shields")).IsActive);
    }
}
