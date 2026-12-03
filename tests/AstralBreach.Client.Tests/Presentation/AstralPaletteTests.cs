using AstralBreach.Client.Presentation;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Tests.Presentation;

public sealed class AstralPaletteTests
{
    [Fact]
    public void EveryTraitStatusAndCardTypeHasAColorAndEveryStatusALabel()
    {
        Assert.All(Enum.GetValues<UnitTrait>(), trait => AstralPalette.ForTrait(trait));
        Assert.All(Enum.GetValues<StatusType>(), status => AstralPalette.ForStatus(status));
        Assert.All(Enum.GetValues<StatusType>(), status => Assert.Equal(3, AstralPalette.ShortStatusLabel(status).Length));
        Assert.All(Enum.GetValues<CardType>(), type => AstralPalette.ForCardType(type));
    }

    [Fact]
    public void ABlightedUnitsTraitIsTheColorOfTheBlightStatus() =>
        Assert.Equal(AstralPalette.ForStatus(StatusType.Blight), AstralPalette.ForTrait(UnitTrait.Blight));

    [Fact]
    public void ANeutralCardTakesGoldAndEveryFactionItsOwnColor()
    {
        Assert.Equal(AstralPalette.Gold, AstralPalette.ForFaction(FactionTags.Neutral));
        Assert.Equal(AstralPalette.ChronoEmerald, AstralPalette.ForFaction("Chrono"));
    }

    [Fact]
    public void AnUnknownTagTraitStatusOrCardTypeIsRefused()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => AstralPalette.ForFaction("pirates"));
        Assert.Throws<ArgumentOutOfRangeException>(() => AstralPalette.ForFaction(string.Empty));
        Assert.Throws<ArgumentOutOfRangeException>(() => AstralPalette.ForTrait((UnitTrait)99));
        Assert.Throws<ArgumentOutOfRangeException>(() => AstralPalette.ForStatus((StatusType)99));
        Assert.Throws<ArgumentOutOfRangeException>(() => AstralPalette.ShortStatusLabel((StatusType)99));
        Assert.Throws<ArgumentOutOfRangeException>(() => AstralPalette.ForCardType((CardType)99));
    }

    [Fact]
    public void EachCosmeticRarityHasItsOwnColor()
    {
        Assert.Equal(AstralPalette.PlayerAccent, AstralUiKit.ForCosmeticRarity(CosmeticRarity.Uncommon));
        Assert.Equal(AstralPalette.EclipseViolet, AstralUiKit.ForCosmeticRarity(CosmeticRarity.Rare));
        Assert.Equal(AstralPalette.TierApexGold, AstralUiKit.ForCosmeticRarity(CosmeticRarity.Mythic));
    }

    [Fact]
    public void ARarityOfNoKindIsRefused()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => AstralUiKit.ForItemRarity((ItemRarity)99));
        Assert.Throws<ArgumentOutOfRangeException>(() => AstralUiKit.ForCardRarity((CardRarity)99));
        Assert.Throws<ArgumentOutOfRangeException>(() => AstralUiKit.ForCosmeticRarity((CosmeticRarity)99));
    }
}
