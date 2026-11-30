using static AstralBreach.Domain.Combat.Traits.TraitBonusText;
using static AstralBreach.Domain.Content.WholeFigureText;

namespace AstralBreach.Domain.Combat.Traits;

/// <summary>
/// Forge: an armament shields the allied unit it attaches to and a forged construct is shielded too; as each pulse
/// starts the synergy grants its side's <paramref name="pulseGift"/>; and the second tier multiplies the attack and
/// Flux damage of every unit of at least <paramref name="offenseFromUnitTier"/>.
/// </summary>
internal sealed class ForgeBonuses(
    TieredBonus<int> armamentShield,
    ForgePulseGift pulseGift,
    TieredBonus<int> pulseGiftAmount,
    TieredBonus<double> offense,
    int offenseFromUnitTier)
{
    public TieredBonus<int> ArmamentShield { get; } = armamentShield;

    public ForgePulseGift PulseGift { get; } = pulseGift;

    public TieredBonus<int> PulseGiftAmount { get; } = pulseGiftAmount;

    public TieredBonus<double> Offense { get; } = offense;

    /// <summary>The least unit tier the offense multiplies; a unit enters at tier 1.</summary>
    public int OffenseFromUnitTier { get; } = offenseFromUnitTier;

    public TieredBonus<string> Text { get; } = pulseGift switch
    {
        ForgePulseGift.Stars => new(
            Inactive: Preview(
                $"+{Amount(armamentShield.Tier1)} Forge Shield/+{Amount(pulseGiftAmount.Tier1)} Star",
                $"+{Amount(pulseGiftAmount.Tier2)} Stars & {OffenseText(offense.Tier2, offenseFromUnitTier)}"),
            Tier1: $"+{Amount(armamentShield.Tier1)} Shield on Armament/Forge & +{Amount(pulseGiftAmount.Tier1)} Star/Pulse",
            Tier2: $"+{Amount(armamentShield.Tier2)} Forge Shield, +{Amount(pulseGiftAmount.Tier2)} Stars/Pulse & " +
                   OffenseText(offense.Tier2, offenseFromUnitTier)),
        ForgePulseGift.ForgeUnitShield => new(
            Inactive: Preview(
                $"+{Amount(pulseGiftAmount.Tier1)} Forge Unit Shield",
                $"+{Amount(pulseGiftAmount.Tier2)} Shield & {OffenseText(offense.Tier2, offenseFromUnitTier)}"),
            Tier1: $"+{Amount(pulseGiftAmount.Tier1)} Shield/Pulse on Forge Units",
            Tier2: $"+{Amount(pulseGiftAmount.Tier2)} Shield/Pulse on Forge Units & {OffenseText(offense.Tier2, offenseFromUnitTier)}"),
        _ => throw new ArgumentOutOfRangeException(nameof(pulseGift), pulseGift, $"{pulseGift} is not a Forge pulse gift."),
    };

    private static string OffenseText(double multiplier, int fromUnitTier) =>
        fromUnitTier > 1 ? $"+{PercentOver(multiplier)}% Tier {Amount(fromUnitTier)}+ ATK/Flux" : $"+{PercentOver(multiplier)}% ATK/Flux";
}
