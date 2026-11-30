using static AstralBreach.Domain.Combat.Traits.TraitBonusText;
using static AstralBreach.Domain.Content.WholeFigureText;

namespace AstralBreach.Domain.Combat.Traits;

/// <summary>
/// Eclipse: each polarity shift grants Conduit, and at the second tier a shift to Solar burns every enemy while a
/// shift to Umbral shields every ally.
/// </summary>
internal sealed class EclipseBonuses(TieredBonus<int> shiftConduit, TieredBonus<int> solarBurn, TieredBonus<int> umbralShield)
{
    public TieredBonus<int> ShiftConduit { get; } = shiftConduit;

    public TieredBonus<int> SolarBurn { get; } = solarBurn;

    public TieredBonus<int> UmbralShield { get; } = umbralShield;

    public TieredBonus<string> Text { get; } = new(
        Inactive: Preview(
            $"+{Amount(shiftConduit.Tier1)} Conduit/Shift",
            $"+{Amount(shiftConduit.Tier2)} Conduit & +{Amount(solarBurn.Tier2)} Burn / +{Amount(umbralShield.Tier2)} Shield"),
        Tier1: $"+{Amount(shiftConduit.Tier1)} Conduit on Polarity Shift",
        Tier2: $"+{Amount(shiftConduit.Tier2)} Conduit on Shift & +{Amount(solarBurn.Tier2)} Solar Burn / " +
               $"+{Amount(umbralShield.Tier2)} Umbral Shield");
}
