namespace AstralBreach.Domain.Content;

/// <summary>The shield the enemies of a sector open the battle with.</summary>
/// <param name="Flat">The flat shield in act 1.</param>
/// <param name="PerAct">What the flat shield grows by in each act after the first.</param>
/// <param name="MaxHpFraction">The shield as a fraction of each enemy's Max HP.</param>
public sealed record EnemyShieldRule(int Flat, int PerAct, double MaxHpFraction)
{
    /// <summary>No shield.</summary>
    public static EnemyShieldRule None { get; } = new(0, 0, 0.0);

    /// <summary>The flat shield in act <paramref name="actNumber"/>, counting from 1.</summary>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="actNumber"/> is less than 1.</exception>
    public int FlatIn(int actNumber)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(actNumber, 1);
        return Flat + ((actNumber - 1) * PerAct);
    }
}
