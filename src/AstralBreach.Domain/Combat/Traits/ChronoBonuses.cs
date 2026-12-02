using static AstralBreach.Domain.Combat.Traits.TraitBonusText;
using static AstralBreach.Domain.Content.WholeFigureText;

namespace AstralBreach.Domain.Combat.Traits;

/// <summary>
/// Chrono: allied haste is multiplied, and the second tier puts the foes it reaches in stasis as each pulse starts.
/// </summary>
internal sealed class ChronoBonuses(TieredBonus<double> haste, TieredBonus<int> pulseFoeStasis, FoeReach stasisReach)
{
    public TieredBonus<double> Haste { get; } = haste;

    public TieredBonus<int> PulseFoeStasis { get; } = pulseFoeStasis;

    public FoeReach StasisReach { get; } = stasisReach;

    public TieredBonus<string> Text { get; } = new(
        Inactive: Preview(
            $"+{PercentOver(haste.Tier1)}% Haste",
            $"+{PercentOver(haste.Tier2)}% Haste & {Amount(pulseFoeStasis.Tier2)} Stasis"),
        Tier1: $"+{PercentOver(haste.Tier1)}% Team Haste",
        Tier2: $"+{PercentOver(haste.Tier2)}% Team Haste & {Amount(pulseFoeStasis.Tier2)} {Reached(stasisReach)} Stasis/Pulse");

    private static string Reached(FoeReach reach) => reach switch
    {
        FoeReach.EveryFoe => "Enemy",
        FoeReach.FrontlineFoes => "Frontline",
        FoeReach.FirstFoe => "Lead Enemy",
        _ => throw new ArgumentOutOfRangeException(nameof(reach), reach, $"{reach} is not a reach."),
    };
}
