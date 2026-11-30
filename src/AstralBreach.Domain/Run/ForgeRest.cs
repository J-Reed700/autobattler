namespace AstralBreach.Domain.Run;

/// <summary>
/// What resting at the forge does to the commander's hull: it repairs <see cref="MaxHpPercent"/> of max HP, at least
/// <see cref="MinimumHeal"/>, and never past max HP.
/// </summary>
public static class ForgeRest
{
    /// <summary>The share of max HP a rest repairs, in percent.</summary>
    public const int MaxHpPercent = 30;

    private const int MinimumHeal = 15;

    /// <summary>The HP a forge rest repairs on a hull of <paramref name="maxHp"/>.</summary>
    public static int Heal(int maxHp) => Math.Max(MinimumHeal, (int)Math.Round(maxHp * (MaxHpPercent / 100.0)));

    /// <summary>The commander's HP after a forge rest.</summary>
    public static int HpAfter(int currentHp, int maxHp) => Math.Min(maxHp, currentHp + Heal(maxHp));
}
