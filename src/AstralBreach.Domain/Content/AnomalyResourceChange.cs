namespace AstralBreach.Domain.Content;

/// <summary>What an anomaly choice changes about the run's HP and Salvage; the default changes nothing.</summary>
/// <param name="SalvageDelta">The Salvage the choice gives, or takes when negative.</param>
/// <param name="HpDelta">The HP the choice heals, or deals when negative.</param>
/// <param name="MaxHpDelta">The change to the run's max HP.</param>
public readonly record struct AnomalyResourceChange(int SalvageDelta = 0, int HpDelta = 0, int MaxHpDelta = 0)
{
    /// <summary>Whether a run holding <paramref name="salvage"/> can take the choice: one that costs Salvage needs at least that much.</summary>
    public bool IsAffordableWith(int salvage) => SalvageDelta >= 0 || salvage >= -SalvageDelta;
}
