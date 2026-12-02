using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Presentation;

/// <summary>
/// How the screens name and describe a sector modifier (titles, map tags, rule and reward text). The wording
/// is the client's: the Domain only computes the modifier's effect (see <c>SectorScalingPolicy</c>).
/// </summary>
public sealed record SectorModifierInfo(
    SectorModifier Modifier,
    string Title,
    string ShortTag,
    string CombatRule,
    string RewardBonus)
{
    public static SectorModifierInfo For(SectorModifier modifier) => modifier switch
    {
        SectorModifier.Overclocked => new SectorModifierInfo(
            SectorModifier.Overclocked,
            "APEX OVERCLOCKED",
            "APEX",
            "Hostiles gain +20% HP, +15% Attack, and start with bonus Shield.",
            "+50% Salvage, guaranteed Heroic card draft & boosted Mythic gear/Relic spoils."),

        SectorModifier.IonStorm => new SectorModifierInfo(
            SectorModifier.IonStorm,
            "ION STORM",
            "ION",
            "All units gain +20 Mana at the start of every Clash Pulse.",
            "+15% Bonus Salvage on victory."),

        SectorModifier.ReinforcedPerimeter => new SectorModifierInfo(
            SectorModifier.ReinforcedPerimeter,
            "FORTIFIED SECTOR",
            "SHIELD",
            "Hostiles open battle with +18% Max HP as Shield.",
            "+25% Bonus Salvage on victory."),

        SectorModifier.FluxSurge => new SectorModifierInfo(
            SectorModifier.FluxSurge,
            "FLUX SURGE",
            "SURGE",
            "High-lethality sector: all units deal +15% Attack & Flux damage.",
            "All drafted reward cards drop pre-upgraded (+1)."),

        SectorModifier.BountySignal => new SectorModifierInfo(
            SectorModifier.BountySignal,
            "HIGH-VALUE BOUNTY",
            "BOUNTY",
            "Hostiles reinforced with +12% Max HP.",
            "+45 Bonus Salvage & guaranteed Cybernetic Gear drop."),

        SectorModifier.GravityWell => new SectorModifierInfo(
            SectorModifier.GravityWell,
            "GRAVITY WELL",
            "GRAV",
            "Frontline units start Pulse 1 afflicted with 2 Stasis.",
            "+20% Bonus Salvage on victory."),

        _ => new SectorModifierInfo(
            SectorModifier.None,
            "STANDARD SECTOR",
            string.Empty,
            "No environmental anomalies detected.",
            "Standard sector salvage and draft rewards.")
    };
}
