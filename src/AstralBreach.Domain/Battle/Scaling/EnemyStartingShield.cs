namespace AstralBreach.Domain.Battle.Scaling;

/// <summary>The Shield a sector gives each enemy as it enters: a flat amount and a share of the enemy's Max HP.</summary>
/// <param name="Flat">The Shield every enemy gains.</param>
/// <param name="Percent">The share, from 0 to 1, of its Max HP each enemy gains as Shield on top.</param>
public sealed record EnemyStartingShield(int Flat, double Percent)
{
    /// <summary>The Shield an enemy with <paramref name="maxHp"/> Max HP enters with.</summary>
    public int For(int maxHp) => Flat + (int)Math.Round(maxHp * Percent);
}
