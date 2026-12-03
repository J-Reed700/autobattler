namespace AstralBreach.Domain.Content.Traits;

/// <summary>
/// Forge: an armament shields the allied unit it attaches to and a forged construct is shielded too; as each pulse
/// starts the synergy grants its side's <paramref name="pulseGift"/>; and the second tier multiplies the attack and
/// Flux damage of every unit of at least <paramref name="offenseFromUnitTier"/>.
/// </summary>
public sealed class ForgeBonuses(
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
}
