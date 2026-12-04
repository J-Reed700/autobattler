using AstralBreach.Domain.Events;

namespace AstralBreach.Client.Scenes.UI.CombatLog.Formatters;

/// <summary>How a hit's damage split between shield and HP, as a line shows it and as a commander summary says it.</summary>
internal static class DamageBreakdown
{
    /// <summary>The shield and HP <paramref name="damage"/> took, each in its color, leaving out a part it didn't touch.</summary>
    public static string Markup(LandedDamage damage)
    {
        if (damage.ShieldAbsorbed > 0 && damage.HpDamage > 0)
        {
            return $"[color={CombatLogInk.Shield}]-{damage.ShieldAbsorbed} shd[/color] [color={CombatLogInk.Damage}]-{damage.HpDamage} HP[/color]";
        }

        if (damage.ShieldAbsorbed > 0)
        {
            return $"[color={CombatLogInk.Shield}]-{damage.ShieldAbsorbed} shd[/color]";
        }

        return $"[color={CombatLogInk.Damage}]-{damage.HpDamage} HP[/color]";
    }

    /// <summary>The same split in plain words for a hit that cost HP, with the hit's whole amount when a shield took part.</summary>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="damage"/> cost no HP.</exception>
    public static string Plain(LandedDamage damage)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(damage.HpDamage);
        return damage.ShieldAbsorbed > 0
            ? $"{damage.FinalAmount} ({damage.ShieldAbsorbed} shd, {damage.HpDamage} HP)"
            : $"{damage.HpDamage} HP";
    }
}
