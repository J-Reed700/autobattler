using static AstralBreach.Domain.Combat.Traits.TraitBonusText;
using static AstralBreach.Domain.Content.WholeFigureText;

namespace AstralBreach.Domain.Combat.Traits;

/// <summary>
/// Eclipse: each polarity shift grants Conduit, which only the player gathers; a shift to Solar burns the foes the
/// synergy reaches, and a shift to Umbral shields every ally.
/// </summary>
internal sealed class EclipseBonuses(TieredBonus<int> shiftConduit, TieredBonus<int> solarBurn, FoeReach burnReach, TieredBonus<int> umbralShield)
{
    public TieredBonus<int> ShiftConduit { get; } = shiftConduit;

    public TieredBonus<int> SolarBurn { get; } = solarBurn;

    public FoeReach BurnReach { get; } = burnReach;

    public TieredBonus<int> UmbralShield { get; } = umbralShield;

    public TieredBonus<string> Text { get; } = new(
        Inactive: Preview(
            PreviewText(shiftConduit.Tier1, solarBurn.Tier1, umbralShield.Tier1),
            PreviewText(shiftConduit.Tier2, solarBurn.Tier2, umbralShield.Tier2)),
        Tier1: TierText(shiftConduit.Tier1, solarBurn.Tier1, umbralShield.Tier1),
        Tier2: TierText(shiftConduit.Tier2, solarBurn.Tier2, umbralShield.Tier2));

    private static string PreviewText(int conduit, int burn, int shield) => (conduit > 0, burn > 0 || shield > 0) switch
    {
        (true, false) => $"+{Amount(conduit)} Conduit/Shift",
        (true, true) => $"+{Amount(conduit)} Conduit & +{Amount(burn)} Burn / +{Amount(shield)} Shield",
        (false, _) => $"+{Amount(burn)} Burn / +{Amount(shield)} Shield",
    };

    private static string TierText(int conduit, int burn, int shield) => (conduit > 0, burn > 0 || shield > 0) switch
    {
        (true, false) => $"+{Amount(conduit)} Conduit on Polarity Shift",
        (true, true) => $"+{Amount(conduit)} Conduit on Shift & {TideText(burn, shield)}",
        (false, _) => $"{TideText(burn, shield)} on Shift",
    };

    private static string TideText(int burn, int shield) => $"+{Amount(burn)} Solar Burn / +{Amount(shield)} Umbral Shield";
}
