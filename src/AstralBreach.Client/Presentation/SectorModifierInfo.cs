using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using static AstralBreach.Client.Presentation.FigureText;

namespace AstralBreach.Client.Presentation;

/// <summary>
/// How the screens name and describe a sector modifier (titles, map tags, rule and reward text). The wording is the
/// client's; the figures in it come from the modifier's <see cref="SectorModifierRule"/>.
/// </summary>
public sealed record SectorModifierInfo(
    SectorModifier Modifier,
    string Title,
    string ShortTag,
    string CombatRule,
    string RewardBonus)
{
    /// <summary>The description of the sector <paramref name="rule"/> belongs to.</summary>
    /// <exception cref="ArgumentOutOfRangeException">The rule's modifier is not a <see cref="SectorModifier"/> member.</exception>
    public static SectorModifierInfo For(SectorModifierRule rule)
    {
        ArgumentNullException.ThrowIfNull(rule);
        (string title, string shortTag) = Names(rule.Modifier);
        return new SectorModifierInfo(rule.Modifier, title, shortTag, CombatRuleOf(rule), RewardBonusOf(rule));
    }

    private static (string Title, string ShortTag) Names(SectorModifier modifier) => modifier switch
    {
        SectorModifier.None => ("STANDARD SECTOR", string.Empty),
        SectorModifier.Overclocked => ("APEX OVERCLOCKED", "APEX"),
        SectorModifier.IonStorm => ("ION STORM", "ION"),
        SectorModifier.ReinforcedPerimeter => ("FORTIFIED SECTOR", "SHIELD"),
        SectorModifier.FluxSurge => ("FLUX SURGE", "SURGE"),
        SectorModifier.BountySignal => ("HIGH-VALUE BOUNTY", "BOUNTY"),
        SectorModifier.GravityWell => ("GRAVITY WELL", "GRAV"),
        _ => throw new ArgumentOutOfRangeException(nameof(modifier), modifier, "Undefined sector modifier.")
    };

    private static string CombatRuleOf(SectorModifierRule rule)
    {
        SectorCombatEffect combat = rule.Combat;
        return rule.Modifier switch
        {
            SectorModifier.None => "No environmental anomalies detected.",
            SectorModifier.Overclocked =>
                $"Hostiles gain +{PercentOver(combat.HpMultiplier)}% HP, +{PercentOver(combat.DamageMultiplier)}% Attack, and start with bonus Shield.",
            SectorModifier.IonStorm => $"All units gain +{Amount(combat.PulseManaBonus)} Mana at the start of every Clash Pulse.",
            SectorModifier.ReinforcedPerimeter => $"Hostiles open battle with +{Percent(combat.EnemyShield.MaxHpFraction)}% Max HP as Shield.",
            SectorModifier.FluxSurge =>
                $"High-lethality sector: all units deal +{PercentOver(combat.DamageMultiplier)}% Attack & Flux damage.",
            SectorModifier.BountySignal => $"Hostiles reinforced with +{PercentOver(combat.HpMultiplier)}% Max HP.",
            SectorModifier.GravityWell => $"Frontline units start Pulse 1 afflicted with {Amount(combat.OpeningStasis)} Stasis.",
            _ => throw new ArgumentOutOfRangeException(nameof(rule), rule.Modifier, "Undefined sector modifier.")
        };
    }

    private static string RewardBonusOf(SectorModifierRule rule) => rule.Modifier switch
    {
        SectorModifier.None => "Standard sector salvage and draft rewards.",
        SectorModifier.Overclocked =>
            $"+{PercentOver(rule.Salvage.Multiplier)}% Salvage, guaranteed Heroic card draft & boosted Mythic gear/Relic spoils.",
        SectorModifier.IonStorm or SectorModifier.ReinforcedPerimeter or SectorModifier.GravityWell =>
            $"+{PercentOver(rule.Salvage.Multiplier)}% Bonus Salvage on victory.",
        SectorModifier.FluxSurge => $"All drafted reward cards drop pre-upgraded (+{Amount(rule.RewardUpgradeLevel)}).",
        SectorModifier.BountySignal => $"+{Amount(rule.Salvage.Flat)} Bonus Salvage & guaranteed Cybernetic Gear drop.",
        _ => throw new ArgumentOutOfRangeException(nameof(rule), rule.Modifier, "Undefined sector modifier.")
    };
}
