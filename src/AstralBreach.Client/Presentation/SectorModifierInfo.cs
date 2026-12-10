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
        SectorModifier.Overclocked => ("OVERCLOCKED SECTOR", "OVR"),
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
            SectorModifier.FluxSurge => FluxSurgeRule(combat),
            SectorModifier.BountySignal => $"Hostiles reinforced with +{PercentOver(combat.HpMultiplier)}% Max HP.",
            SectorModifier.GravityWell => $"Frontline units start Pulse 1 afflicted with {Amount(combat.OpeningStasis)} Stasis.",
            _ => throw new ArgumentOutOfRangeException(nameof(rule), rule.Modifier, "Undefined sector modifier.")
        };
    }

    // The Flux Surge text says one figure for "all units", so the rule must give the enemy and the player the same one.
    private static string FluxSurgeRule(SectorCombatEffect combat) =>
        combat.DamageMultiplier != combat.PlayerOffenseMultiplier
            ? throw new InvalidOperationException(
                $"Flux Surge's enemies deal x{combat.DamageMultiplier} and its player x{combat.PlayerOffenseMultiplier}, so its text cannot say 'all units' with one figure.")
            : $"High-lethality sector: all units deal +{PercentOver(combat.DamageMultiplier)}% Attack & Flux damage.";

    /// <summary>
    /// The reward text, one clause for each thing the rule's flags and figures give; a sector that gives nothing is the
    /// standard reward. The clauses read as one sentence: all but the last after a comma, the last after an ampersand.
    /// </summary>
    private static string RewardBonusOf(SectorModifierRule rule)
    {
        List<string> clauses = RewardClauses(rule);
        string sentence = clauses.Count switch
        {
            0 => "standard sector salvage and draft rewards",
            1 => clauses[0],
            _ => $"{string.Join(", ", clauses.Take(clauses.Count - 1))} & {clauses[^1]}",
        };
        return $"{char.ToUpperInvariant(sentence[0])}{sentence[1..]}.";
    }

    // A salvage multiplier standing alone says when it pays; among other clauses it is shortened to its figure.
    private static List<string> RewardClauses(SectorModifierRule rule)
    {
        List<string> gifts = GiftClauses(rule);
        if (rule.Salvage.Multiplier == 1.0)
        {
            return gifts;
        }

        string salvage = gifts.Count == 0 ? "Bonus Salvage on victory" : "Salvage";
        return [$"+{PercentOver(rule.Salvage.Multiplier)}% {salvage}", .. gifts];
    }

    private static List<string> GiftClauses(SectorModifierRule rule)
    {
        List<string> clauses = [];
        if (rule.Salvage.Flat != 0)
        {
            clauses.Add($"+{Amount(rule.Salvage.Flat)} Bonus Salvage");
        }

        if (rule.IsApex)
        {
            clauses.Add("guaranteed Heroic card draft");
            clauses.Add("boosted Mythic gear/Relic spoils");
        }

        if (rule.GuaranteesItem)
        {
            clauses.Add("guaranteed Cybernetic Gear drop");
        }

        if (rule.UpgradesEveryRewardCard)
        {
            clauses.Add($"all drafted reward cards drop pre-upgraded (+{Amount(rule.RewardUpgradeLevel)})");
        }

        return clauses;
    }
}
