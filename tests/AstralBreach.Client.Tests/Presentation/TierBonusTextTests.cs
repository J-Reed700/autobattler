using AstralBreach.Client.Presentation;
using AstralBreach.Domain.Content.Promotions;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Tests.Presentation;

public sealed class TierBonusTextTests
{
    [Theory]
    [InlineData(MovementArchetype.Bulwark, "★★ Veteran: +6 Thorns")]
    [InlineData(MovementArchetype.Vanguard, "★★ Veteran: +12% Leech")]
    [InlineData(MovementArchetype.Skirmisher, "★★ Veteran: +1 Range")]
    [InlineData(MovementArchetype.PhaseStalker, "★★ Veteran: +15% Execute Threshold")]
    [InlineData(MovementArchetype.Swarm, "★★ Veteran: +0.15 Haste")]
    [InlineData(MovementArchetype.Anchor, "★★ Veteran: +25 Max HP")]
    public void EachArchetypesVeteranBonusReadsAsItAlwaysHas(MovementArchetype archetype, string expected) =>
        Assert.Equal(expected, TierBonusText.Veteran(VeteranBonus.For(archetype)));

    [Fact]
    public void TheApexBonusNamesItsAbilityPowerCritChanceAndArmor() =>
        Assert.Equal("★★★ Apex: +35% Ability Power, +10% Crit Chance & +2 Armor", TierBonusText.Apex(ApexBonus.Standard));
}
