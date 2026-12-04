using AstralBreach.Client.Presentation;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Tests.Presentation;

public sealed class UnitDossierTextTests
{
    [Fact]
    public void TheEyebrowNamesTheSideTierAndArchetype() => Assert.Equal(
        "ALLY · T2 · SKIRMISHER",
        UnitDossierText.Eyebrow(UnitDossierText.AllySide, 2, MovementArchetype.Skirmisher));

    [Fact]
    public void APhaseStalkersTagIsTwoWords() => Assert.Equal("PHASE STALKER", UnitDossierText.ArchetypeTag(MovementArchetype.PhaseStalker));

    [Theory]
    [InlineData(TargetingPriority.Nearest, "TARGET: NEAREST")]
    [InlineData(TargetingPriority.LowestHp, "TARGET: LOWEST HP")]
    [InlineData(TargetingPriority.Furthest, "TARGET: FURTHEST")]
    [InlineData(TargetingPriority.HighestMana, "TARGET: HIGHEST MANA")]
    [InlineData(TargetingPriority.CommanderHunter, "TARGET: COMMANDER HUNTER")]
    public void TheTargetingLineNamesWhomTheUnitAttacks(TargetingPriority priority, string line) =>
        Assert.Equal(line, UnitDossierText.Targeting(priority));

    [Fact]
    public void AReadoutIsTheValueOutOfItsMax() => Assert.Equal("12 / 20", UnitDossierText.Readout(12, 20));

    [Fact]
    public void TheManaReadoutCountsOnlyWholeMana() => Assert.Equal("37 / 100", UnitDossierText.ManaReadout(37.9, 100));

    [Fact]
    public void AStatusBadgeNamesItsShortLabelAndStacks() => Assert.Equal("BRN 3", UnitDossierText.Status(StatusType.PlasmaBurn, 3));

    [Fact]
    public void ThornsNameTheirDamage() => Assert.Equal("THORNS 6", UnitDossierText.Thorns(6));

    [Fact]
    public void KitCardTitlesNameTheirKind()
    {
        Assert.Equal("ACTIVE · Overdrive", UnitDossierText.Active("Overdrive"));
        Assert.Equal("INNATE · Bulwark Pulse", UnitDossierText.Innate("Bulwark Pulse"));
    }

    [Fact]
    public void AVeteransAscensionNamesWhatApexAddsNext() => Assert.Equal(
        "+1 Range\nNext (★★★ Apex): +2 Range",
        UnitDossierText.UnlockedAndNext("+1 Range", "+2 Range"));

    [Fact]
    public void PreviewLinesNameTheirTier()
    {
        Assert.Equal("★★ Veteran: +1 Range", UnitDossierText.VeteranPreview("+1 Range"));
        Assert.Equal("★★★ Apex: +2 Range", UnitDossierText.ApexPreview("+2 Range"));
    }

    [Fact]
    public void UnknownArchetypeOrTargetingPriorityThrows()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => UnitDossierText.ArchetypeTag((MovementArchetype)999));
        Assert.Throws<ArgumentOutOfRangeException>(() => UnitDossierText.Targeting((TargetingPriority)999));
    }
}
