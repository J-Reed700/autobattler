using AstralBreach.Client.Presentation;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Tests.Presentation;

/// <summary>A sector's text is worded by the client and carries the figures of its rule.</summary>
public sealed class SectorModifierInfoTests
{
    [Theory]
    [InlineData(SectorModifier.None, "STANDARD SECTOR", "No environmental anomalies detected.", "Standard sector salvage and draft rewards.")]
    [InlineData(SectorModifier.Overclocked, "OVERCLOCKED SECTOR", "Hostiles gain +20% HP, +15% Attack, and start with bonus Shield.", "+50% Salvage, guaranteed Heroic card draft & boosted Mythic gear/Relic spoils.")]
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
    public void EachRewardFlagAddsItsOwnClauseWhateverTheModifier()
    {
        SectorModifierRule plain = SectorModifierRules.For(SectorModifier.None);

        Assert.Equal("+30% Bonus Salvage on victory.", Reward(plain with { Salvage = new SalvageBonus(1.3, 0) }));
        Assert.Equal("+7 Bonus Salvage.", Reward(plain with { Salvage = new SalvageBonus(1.0, 7) }));
        Assert.Equal("Guaranteed Heroic card draft & boosted Mythic gear/Relic spoils.", Reward(plain with { IsApex = true }));
        Assert.Equal("Guaranteed Cybernetic Gear drop.", Reward(plain with { GuaranteesItem = true }));
        Assert.Equal(
            $"All drafted reward cards drop pre-upgraded (+{CardUpgradeLevel.Upgraded}).",
            Reward(plain with { UpgradesEveryRewardCard = true }));
    }

    [Fact]
    public void RewardClausesReadAsAListWithTheLastAfterAnAmpersand() =>
        Assert.Equal(
            "+15% Salvage, +7 Bonus Salvage, guaranteed Cybernetic Gear drop & all drafted reward cards drop pre-upgraded (+1).",
            Reward(SectorModifierRules.For(SectorModifier.None) with
            {
                Salvage = new SalvageBonus(1.15, 7),
                GuaranteesItem = true,
                UpgradesEveryRewardCard = true,
            }));

    [Fact]
    public void ASalvageMultiplierAmongOtherClausesIsShortenedToItsFigure() =>
        Assert.Equal(
            "+30% Salvage & guaranteed Cybernetic Gear drop.",
            Reward(SectorModifierRules.For(SectorModifier.None) with { Salvage = new SalvageBonus(1.3, 0), GuaranteesItem = true }));

    [Fact]
    public void FluxSurgeCannotSayAllUnitsWhenEnemyAndPlayerDealDifferentDamage()
    {
        SectorModifierRule surge = SectorModifierRules.For(SectorModifier.FluxSurge);
        SectorModifierRule lopsided = surge with { Combat = surge.Combat with { PlayerOffenseMultiplier = 1.25 } };

        Assert.Throws<InvalidOperationException>(() => SectorModifierInfo.For(lopsided));
    }

    private static string Reward(SectorModifierRule rule) => SectorModifierInfo.For(rule).RewardBonus;

    [Fact]
    public void ARuleOfNoModifierIsRefused() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => SectorModifierInfo.For(SectorModifierRules.For(SectorModifier.None) with { Modifier = (SectorModifier)99 }));
}
