using AstralBreach.Client.Presentation;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Tests.Presentation;

/// <summary>A sector's text is worded by the client and carries the figures of its rule.</summary>
public sealed class SectorModifierInfoTests
{
    [Theory]
    [InlineData(SectorModifier.None, "STANDARD SECTOR", "No environmental anomalies detected.", "Standard sector salvage and draft rewards.")]
    [InlineData(SectorModifier.Overclocked, "APEX OVERCLOCKED", "Hostiles gain +20% HP, +15% Attack, and start with bonus Shield.", "+50% Salvage, guaranteed Heroic card draft & boosted Mythic gear/Relic spoils.")]
    [InlineData(SectorModifier.IonStorm, "ION STORM", "All units gain +20 Mana at the start of every Clash Pulse.", "+15% Bonus Salvage on victory.")]
    [InlineData(SectorModifier.ReinforcedPerimeter, "FORTIFIED SECTOR", "Hostiles open battle with +18% Max HP as Shield.", "+25% Bonus Salvage on victory.")]
    [InlineData(SectorModifier.FluxSurge, "FLUX SURGE", "High-lethality sector: all units deal +15% Attack & Flux damage.", "All drafted reward cards drop pre-upgraded (+1).")]
    [InlineData(SectorModifier.BountySignal, "HIGH-VALUE BOUNTY", "Hostiles reinforced with +12% Max HP.", "+45 Bonus Salvage & guaranteed Cybernetic Gear drop.")]
    [InlineData(SectorModifier.GravityWell, "GRAVITY WELL", "Frontline units start Pulse 1 afflicted with 2 Stasis.", "+20% Bonus Salvage on victory.")]
    public void EachModifierIsDescribedAsItAlwaysHasBeen(SectorModifier modifier, string title, string rule, string reward)
    {
        SectorModifierInfo info = SectorModifierInfo.For(SectorModifierRules.For(modifier));

        Assert.Equal((modifier, title, rule, reward), (info.Modifier, info.Title, info.CombatRule, info.RewardBonus));
    }

    [Fact]
    public void ARuleOfAnotherModifierIsDescribedByItsOwnFigures()
    {
        SectorModifierRule rule = SectorModifierRules.For(SectorModifier.IonStorm) with { Combat = SectorModifierRules.For(SectorModifier.IonStorm).Combat with { PulseManaBonus = 30 } };

        Assert.Contains("+30 Mana", SectorModifierInfo.For(rule).CombatRule, StringComparison.Ordinal);
    }

    [Fact]
    public void ARuleOfNoModifierIsRefused() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => SectorModifierInfo.For(SectorModifierRules.For(SectorModifier.None) with { Modifier = (SectorModifier)99 }));
}
