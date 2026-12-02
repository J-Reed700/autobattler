using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.UI.Inspector;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Tests.Scenes.UI.Inspector;

public sealed class DossierBadgesTests
{
    [Fact]
    public void ABadgesTooltipNamesTheEntryItOpens() => Assert.Equal(
        new DossierBadgeModel("THORNS 6", AstralPalette.FluxViolet, "thorns", "Thorns — Click to open Codex"),
        DossierBadges.Badge("THORNS 6", AstralPalette.FluxViolet, "thorns"));

    [Fact]
    public void ABadgeOpeningNoEntryOnlySaysToClick() =>
        Assert.Equal("Click to open Codex", DossierBadges.Badge("X", AstralPalette.FluxViolet, "no_such_entry").Tooltip);

    [Fact]
    public void AUnitWithoutTraitsHasNoTraitBadges() => Assert.Empty(DossierBadges.Traits(null));

    [Fact]
    public void ATraitsBadgeWearsItsColor()
    {
        DossierBadgeModel badge = Assert.Single(DossierBadges.Traits([UnitTrait.Forge]));

        Assert.Equal("FORGE", badge.Text);
        Assert.Equal(AstralPalette.ForTrait(UnitTrait.Forge), badge.Accent);
    }

    [Fact]
    public void KeywordsAreBadgedInOrderOfFirstMention()
    {
        IReadOnlyList<DossierBadgeModel>? keywords = DossierBadges.Keywords("Inflict Rift Bleed, then Plasma Burn, then Rift Bleed.");

        Assert.NotNull(keywords);
        Assert.Equal(["RIFT BLEED", "PLASMA BURN"], keywords.Select(badge => badge.Text));
        Assert.Equal(["rift_bleed", "plasma_burn"], keywords.Select(badge => badge.GlossaryId));
    }

    [Fact]
    public void TextNamingNoKeywordHasNoKeywordBadges() => Assert.Null(DossierBadges.Keywords("Nothing of note."));
}
