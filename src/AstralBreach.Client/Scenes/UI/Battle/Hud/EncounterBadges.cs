using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Scenes.UI.Battle.Hud;

/// <summary>The micro-tags beside an encounter's name: its BOSS or ELITE tier, and its sector modifier and hostile scaling.</summary>
internal static class EncounterBadges
{
    /// <summary>The BOSS or ELITE tag; null for an encounter of a lesser tier.</summary>
    public static EncounterBadge? TierOf(EncounterSnapshot encounter)
    {
        if (encounter.IsBoss)
        {
            return new EncounterBadge("BOSS", BattleTone.EnemyAccent, 0.18f, Tooltip: null);
        }

        return encounter.Tier == EncounterTier.Elite
            ? new EncounterBadge("ELITE", BattleTone.AccentBrass, 0.16f, Tooltip: null)
            : null;
    }

    /// <summary>
    /// The sector tag: the modifier's short tag, with the enemies' extra hull when they are scaled up, or just THREAT
    /// and the extra hull without a modifier. Null when the sector has neither. The apex modifier is tagged in the enemy's color.
    /// </summary>
    public static EncounterBadge? SectorOf(EncounterSnapshot encounter)
    {
        bool hasSectorMod = encounter.Sector.Modifier != SectorModifier.None;
        bool hasThreatScale = encounter.EnemyHpBonusPercent > 0 || encounter.EnemyDamageBonusPercent > 0;
        if (!hasSectorMod && !hasThreatScale)
        {
            return null;
        }

        SectorModifierInfo modInfo = SectorModifierInfo.For(encounter.Sector);
        bool isApex = encounter.Sector.IsApex;
        BattleTone tone = isApex ? BattleTone.EnemyAccent : hasSectorMod ? BattleTone.AccentBrass : BattleTone.TextSecondary;
        string threatPart = hasThreatScale ? $"+{encounter.EnemyHpBonusPercent}% HP" : string.Empty;
        string text = hasSectorMod
            ? (string.IsNullOrEmpty(threatPart) ? modInfo.ShortTag : $"{modInfo.ShortTag} · {threatPart}")
            : $"THREAT {threatPart}";
        string scaling = $"+{encounter.EnemyHpBonusPercent}% HP, +{encounter.EnemyDamageBonusPercent}% ATK";
        string tooltip = hasSectorMod
            ? $"{modInfo.Title}\n{modInfo.CombatRule}\nBonus: {modInfo.RewardBonus}\nHostile Scaling: {scaling}"
            : $"Sector Hostile Scaling: {scaling}";
        return new EncounterBadge(text, tone, isApex ? 0.22f : 0.13f, tooltip);
    }
}
