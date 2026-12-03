namespace AstralBreach.Domain.Content.Traits;

/// <summary>
/// Eclipse: each polarity shift grants Conduit, which only the player gathers; a shift to Solar burns the foes the
/// synergy reaches, and a shift to Umbral shields every ally.
/// </summary>
public sealed class EclipseBonuses(TieredBonus<int> shiftConduit, TieredBonus<int> solarBurn, FoeReach burnReach, TieredBonus<int> umbralShield)
{
    public TieredBonus<int> ShiftConduit { get; } = shiftConduit;

    public TieredBonus<int> SolarBurn { get; } = solarBurn;

    public FoeReach BurnReach { get; } = burnReach;

    public TieredBonus<int> UmbralShield { get; } = umbralShield;
}
