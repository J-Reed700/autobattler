using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.UI.Battle.Hud;
using AstralBreach.Client.Tests.Scenes.Board;
using AstralBreach.Domain.Content.Traits;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Tests.Scenes.UI.Battle.Hud;

public sealed class TraitRowLookTests
{
    private static readonly TraitBonusTable Player = TraitBonusTable.For(Faction.Player);
    private static readonly TraitSynergyFigures Figures = TestTraitFigures.For(Faction.Player);

    [Fact]
    public void ARowNamesItsTraitCountsItsUnitsAndOpensItsCodexEntry()
    {
        TraitRowLook row = TraitRowLook.For(new TraitSynergySnapshot(UnitTrait.Forge, 2, 1, 4, Player, Figures));

        Assert.Equal(
            new TraitRowLook(UnitTrait.Forge, 1, "FORGE", "(2/4)", "+8 Shield on Armament/Temper & +1 Ember/Pulse\n\nClick to open Codex", "trait_forge"),
            row);
        Assert.True(row.IsActive);
    }

    [Fact]
    public void ARowWithNoBonusYetPreviewsBothTiersAndOffersTheCodex()
    {
        TraitRowLook row = TraitRowLook.For(new TraitSynergySnapshot(UnitTrait.Eclipse, 1, 0, 2, Player, Figures));

        Assert.Equal(CodexHint.ForTrait(TraitBonusText.Describe(UnitTrait.Eclipse, 0, Player, Figures)), row.Tooltip);
        Assert.False(row.IsActive);
    }

    [Fact]
    public void ARowPastItsFirstTierStaysActive()
    {
        Assert.True(TraitRowLook.For(new TraitSynergySnapshot(UnitTrait.Aegis, 4, 2, 6, Player, Figures)).IsActive);
    }
}
