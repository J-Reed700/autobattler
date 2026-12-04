namespace AstralBreach.Domain.Content.Traits;

/// <summary>
/// Chrono: allied haste is multiplied, and the second tier puts the foes it reaches in stasis as each pulse starts.
/// </summary>
public sealed class ChronoBonuses(TieredBonus<double> haste, TieredBonus<int> pulseFoeStasis, FoeReach stasisReach)
{
    public TieredBonus<double> Haste { get; } = haste;

    public TieredBonus<int> PulseFoeStasis { get; } = pulseFoeStasis;

    public FoeReach StasisReach { get; } = stasisReach;
}
