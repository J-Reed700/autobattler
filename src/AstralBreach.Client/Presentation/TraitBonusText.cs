using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Content.Traits;
using AstralBreach.Domain.Primitives;
using static AstralBreach.Client.Presentation.FigureText;

namespace AstralBreach.Client.Presentation;

/// <summary>
/// The words of a trait synergy's bonuses, written from the figures of the side's <see cref="TraitBonusTable"/>: what
/// the active tier grants, or, below the first tier, what each tier would.
/// </summary>
public static class TraitBonusText
{
    /// <summary>The bonus text of the synergy <paramref name="trait"/> describes at its active tier.</summary>
    public static string For(TraitSynergySnapshot trait)
    {
        ArgumentNullException.ThrowIfNull(trait);
        return Describe(trait.Trait, trait.ActiveTier, trait.Bonuses, trait.Figures);
    }

    /// <summary>The text of <paramref name="trait"/>'s bonus at <paramref name="tier"/>, from the figures given.</summary>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="trait"/> is not a <see cref="UnitTrait"/> member.</exception>
    public static string Describe(UnitTrait trait, int tier, TraitBonusTable bonuses, TraitSynergyFigures figures)
    {
        ArgumentNullException.ThrowIfNull(bonuses);
        ArgumentNullException.ThrowIfNull(figures);
        TieredBonus<string> text = trait switch
        {
            UnitTrait.Aegis => Aegis(bonuses.Aegis, figures),
            UnitTrait.Flux => Flux(bonuses.Flux, figures),
            UnitTrait.Swarm => Swarm(bonuses.Swarm, figures),
            UnitTrait.Blight => Blight(bonuses.Blight, figures),
            UnitTrait.Chrono => Chrono(bonuses.Chrono, figures),
            UnitTrait.Reaper => Reaper(bonuses.Reaper, figures),
            UnitTrait.Forge => Forge(bonuses.Forge, figures),
            UnitTrait.Eclipse => Eclipse(bonuses.Eclipse, figures),
            UnitTrait.Kinetic => Kinetic(bonuses.Kinetic, figures),
            _ => throw new ArgumentOutOfRangeException(nameof(trait), trait, $"{trait} is not a unit trait."),
        };
        return text.At(tier);
    }

    /// <summary>The full glossary entry body for <paramref name="trait"/>, built from the figures given.</summary>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="trait"/> is not a <see cref="UnitTrait"/> member.</exception>
    public static string DescribeGlossary(UnitTrait trait, TraitBonusTable bonuses, TraitSynergyFigures figures)
    {
        ArgumentNullException.ThrowIfNull(bonuses);
        ArgumentNullException.ThrowIfNull(figures);
        string t1 = Amount(figures.Tier1Threshold);
        string t2 = Amount(figures.Tier2Threshold);
        return trait switch
        {
            UnitTrait.Aegis => GlossaryAegis(bonuses.Aegis, t1, t2),
            UnitTrait.Flux => GlossaryFlux(bonuses.Flux, t1, t2),
            UnitTrait.Swarm => GlossarySwarm(bonuses.Swarm, figures, t1, t2),
            UnitTrait.Blight => GlossaryBlight(bonuses.Blight, figures, t1, t2),
            UnitTrait.Chrono => GlossaryChrono(bonuses.Chrono, t1, t2),
            UnitTrait.Reaper => GlossaryReaper(bonuses.Reaper, t1, t2),
            UnitTrait.Forge => GlossaryForge(bonuses.Forge, t1, t2),
            UnitTrait.Eclipse => GlossaryEclipse(bonuses.Eclipse, t1, t2),
            UnitTrait.Kinetic => GlossaryKinetic(bonuses.Kinetic, t1, t2),
            _ => throw new ArgumentOutOfRangeException(nameof(trait), trait, $"{trait} is not a unit trait."),
        };
    }

    private static string GlossaryAegis(AegisBonuses aegis, string t1, string t2) =>
        $"({t1}) +{PercentOver(aegis.Shielding.Tier1)}% Shielding, ({t2}) +{PercentOver(aegis.Shielding.Tier2)}% Shielding & " +
        $"+{Amount(aegis.PulseTeamShield.Tier2)} Team Shield at the start of every Clash Pulse.";

    private static string GlossaryFlux(FluxBonuses flux, string t1, string t2) =>
        $"({t1}) +{PercentOver(flux.ManaRegen.Tier1)}% Mana Regen & +{PercentOver(flux.FluxPower.Tier1)}% ability Flux damage, " +
        $"({t2}) +{PercentOver(flux.ManaRegen.Tier2)}% Mana Regen & +{PercentOver(flux.FluxPower.Tier2)}% ability Flux damage across your squad.";

    private static string GlossarySwarm(SwarmBonuses swarm, TraitSynergyFigures figures, string t1, string t2) =>
        $"({t1}) +{Amount(swarm.Attack.Tier1)} Swarm ATK & {Amount(swarm.DeathSummonsPerPulse.Tier1)} {Plural(figures.SwarmSummonName, swarm.DeathSummonsPerPulse.Tier1)}/pulse, " +
        $"({t2}) +{Amount(swarm.Attack.Tier2)} Swarm ATK & {Amount(swarm.DeathSummonsPerPulse.Tier2)} {Plural(figures.SwarmSummonName, swarm.DeathSummonsPerPulse.Tier2)}/pulse with Reforming reef hive pressure.";

    private static string GlossaryBlight(BlightBonuses blight, TraitSynergyFigures figures, string t1, string t2)
    {
        string interval = Seconds(figures.BlightBurnIntervalSeconds);
        return $"({t1}) Enemy Blight bio-spores burn for {Amount(blight.DamagePerStack.Tier1)} Flux/stack every {interval}s, " +
               $"({t2}) Burns for {Amount(blight.DamagePerStack.Tier2)} Flux/stack every {interval}s.";
    }

    private static string GlossaryChrono(ChronoBonuses chrono, string t1, string t2) =>
        $"({t1}) +{PercentOver(chrono.Haste.Tier1)}% Team Haste, ({t2}) +{PercentOver(chrono.Haste.Tier2)}% Team Haste & " +
        $"inflicts {Amount(chrono.PulseFoeStasis.Tier2)} Stasis on all enemies at the start of each Clash Pulse.";

    private static string GlossaryReaper(ReaperBonuses reaper, string t1, string t2) =>
        $"({t1}) +{Percent(reaper.CritChance.Tier1)}% Crit Chance & +{Percent(reaper.CritMultiplier.Tier1)}% Crit Damage, " +
        $"({t2}) +{Percent(reaper.CritChance.Tier2)}% Crit Chance & +{Percent(reaper.CritMultiplier.Tier2)}% Crit Damage to pair lethally with Execute.";

    private static string GlossaryForge(ForgeBonuses forge, string t1, string t2) =>
        $"({t1}) +{Amount(forge.ArmamentShield.Tier1)} Shield on attaching an Armament or Tempering & +{Amount(forge.PulseGiftAmount.Tier1)} {EmberText.Unit(forge.PulseGiftAmount.Tier1)} per Clash Pulse, " +
        $"({t2}) +{Amount(forge.ArmamentShield.Tier2)} Forge Shield, +{Amount(forge.PulseGiftAmount.Tier2)} {EmberText.Unit(forge.PulseGiftAmount.Tier2)} per Clash Pulse & " +
        $"+{PercentOver(forge.Offense.Tier2)}% ATK/Flux for Tier {Amount(forge.OffenseFromUnitTier)}+ allies.";

    private static string GlossaryEclipse(EclipseBonuses eclipse, string t1, string t2) =>
        $"({t1}) Gain +{Amount(eclipse.ShiftConduit.Tier1)} Conduit on Polarity Shift, ({t2}) Gain +{Amount(eclipse.ShiftConduit.Tier2)} Conduit on Polarity Shift " +
        $"plus +{Amount(eclipse.SolarBurn.Tier2)} Solar Plasma Burn or +{Amount(eclipse.UmbralShield.Tier2)} Umbral Shield.";

    private static string GlossaryKinetic(KineticBonuses kinetic, string t1, string t2) =>
        $"({t1}) +{Amount(kinetic.ShiftShield.Tier1)} Shield & +{Amount(kinetic.ShiftAttack.Tier1)} ATK whenever an ally Hex-Shifts, " +
        $"({t2}) +{Amount(kinetic.ShiftShield.Tier2)} Shield & +{Amount(kinetic.ShiftAttack.Tier2)} ATK on Hex-Shift plus +{PercentOver(kinetic.CollisionDamage.Tier2)}% Knockback collision damage.";

    /// <summary>The text for a trait below its first tier: what each tier grants, after the unit count that reaches it.</summary>
    private static string Preview(TraitSynergyFigures figures, string tier1, string tier2) =>
        $"({Amount(figures.Tier1Threshold)}) {tier1}  ({Amount(figures.Tier2Threshold)}) {tier2}";

    private static TieredBonus<string> Aegis(AegisBonuses aegis, TraitSynergyFigures figures) => new(
        Inactive: Preview(
            figures,
            $"+{PercentOver(aegis.Shielding.Tier1)}% Shield",
            $"+{PercentOver(aegis.Shielding.Tier2)}% & +{Amount(aegis.PulseTeamShield.Tier2)} Pulse Shield"),
        Tier1: $"+{PercentOver(aegis.Shielding.Tier1)}% Allied Shielding",
        Tier2: $"+{PercentOver(aegis.Shielding.Tier2)}% Shielding & +{Amount(aegis.PulseTeamShield.Tier2)} Team Shield/Pulse");

    private static TieredBonus<string> Flux(FluxBonuses flux, TraitSynergyFigures figures) => new(
        Inactive: Preview(
            figures,
            $"+{PercentOver(flux.ManaRegen.Tier1)}% Mana/+{PercentOver(flux.FluxPower.Tier1)}% Flux DMG",
            $"+{PercentOver(flux.ManaRegen.Tier2)}%/+{PercentOver(flux.FluxPower.Tier2)}%"),
        Tier1: $"+{PercentOver(flux.ManaRegen.Tier1)}% Mana Regen & +{PercentOver(flux.FluxPower.Tier1)}% Flux DMG",
        Tier2: $"+{PercentOver(flux.ManaRegen.Tier2)}% Mana Regen & +{PercentOver(flux.FluxPower.Tier2)}% Flux DMG");

    private static TieredBonus<string> Swarm(SwarmBonuses swarm, TraitSynergyFigures figures) => new(
        Inactive: Preview(
            figures,
            $"+{Amount(swarm.Attack.Tier1)} ATK & {Amount(swarm.DeathSummonsPerPulse.Tier1)} {Plural(figures.SwarmSummonName, swarm.DeathSummonsPerPulse.Tier1)}",
            $"+{Amount(swarm.Attack.Tier2)} ATK & {Amount(swarm.DeathSummonsPerPulse.Tier2)} {Plural(figures.SwarmSummonName, swarm.DeathSummonsPerPulse.Tier2)}"),
        Tier1: $"+{Amount(swarm.Attack.Tier1)} Swarm ATK & {Amount(swarm.DeathSummonsPerPulse.Tier1)} {figures.SwarmSummonName} Respawns/Pulse",
        Tier2: $"+{Amount(swarm.Attack.Tier2)} Swarm ATK & {Amount(swarm.DeathSummonsPerPulse.Tier2)} {figures.SwarmSummonName} Respawns/Pulse");

    private static string Plural(string name, int count) => count == 1 ? name : $"{name}s";

    private static TieredBonus<string> Blight(BlightBonuses blight, TraitSynergyFigures figures)
    {
        string every = figures.BlightBurnIntervalSeconds == 1 ? "s" : $"{Amount(figures.BlightBurnIntervalSeconds)}s";
        string shed = Amount(figures.BlightStacksShedPerBurn);
        return new(
            Inactive: Preview(
                figures,
                $"{Amount(blight.DamagePerStack.Tier1)} Flux/stack DoT",
                $"{Amount(blight.DamagePerStack.Tier2)} Flux/stack DoT"),
            Tier1: $"Blight burns {Amount(blight.DamagePerStack.Tier1)} Flux/stack/{every} (decays {shed}/{every})",
            Tier2: $"Blight burns {Amount(blight.DamagePerStack.Tier2)} Flux/stack/{every} (decays {shed}/{every})");
    }

    private static TieredBonus<string> Chrono(ChronoBonuses chrono, TraitSynergyFigures figures) => new(
        Inactive: Preview(
            figures,
            $"+{PercentOver(chrono.Haste.Tier1)}% Haste",
            $"+{PercentOver(chrono.Haste.Tier2)}% Haste & {Amount(chrono.PulseFoeStasis.Tier2)} Stasis"),
        Tier1: $"+{PercentOver(chrono.Haste.Tier1)}% Team Haste",
        Tier2: $"+{PercentOver(chrono.Haste.Tier2)}% Team Haste & {Amount(chrono.PulseFoeStasis.Tier2)} {Reached(chrono.StasisReach)} Stasis/Pulse");

    private static string Reached(FoeReach reach) => reach switch
    {
        FoeReach.EveryFoe => "Enemy",
        FoeReach.FrontlineFoes => "Frontline",
        FoeReach.FirstFoe => "Lead Enemy",
        _ => throw new ArgumentOutOfRangeException(nameof(reach), reach, $"{reach} is not a reach."),
    };

    private static TieredBonus<string> Reaper(ReaperBonuses reaper, TraitSynergyFigures figures) => new(
        Inactive: Preview(
            figures,
            $"+{Percent(reaper.CritChance.Tier1)}% Crit/+{Percent(reaper.CritMultiplier.Tier1)}% DMG",
            $"+{Percent(reaper.CritChance.Tier2)}%/+{Percent(reaper.CritMultiplier.Tier2)}%"),
        Tier1: $"+{Percent(reaper.CritChance.Tier1)}% Crit Chance & +{Percent(reaper.CritMultiplier.Tier1)}% Crit Damage",
        Tier2: $"+{Percent(reaper.CritChance.Tier2)}% Crit Chance & +{Percent(reaper.CritMultiplier.Tier2)}% Crit Damage");

    private static TieredBonus<string> Forge(ForgeBonuses forge, TraitSynergyFigures figures) => forge.PulseGift switch
    {
        ForgePulseGift.Embers => new(
            Inactive: Preview(
                figures,
                $"+{Amount(forge.ArmamentShield.Tier1)} Forge Shield/+{Amount(forge.PulseGiftAmount.Tier1)} {EmberText.Unit(forge.PulseGiftAmount.Tier1)}",
                $"+{Amount(forge.PulseGiftAmount.Tier2)} {EmberText.Unit(forge.PulseGiftAmount.Tier2)} & {ForgeOffense(forge)}"),
            Tier1: $"+{Amount(forge.ArmamentShield.Tier1)} Shield on Armament/Temper & +{Amount(forge.PulseGiftAmount.Tier1)} {EmberText.Unit(forge.PulseGiftAmount.Tier1)}/Pulse",
            Tier2: $"+{Amount(forge.ArmamentShield.Tier2)} Forge Shield, +{Amount(forge.PulseGiftAmount.Tier2)} {EmberText.Unit(forge.PulseGiftAmount.Tier2)}/Pulse & {ForgeOffense(forge)}"),
        ForgePulseGift.ForgeUnitShield => new(
            Inactive: Preview(
                figures,
                $"+{Amount(forge.PulseGiftAmount.Tier1)} Forge Unit Shield",
                $"+{Amount(forge.PulseGiftAmount.Tier2)} Shield & {ForgeOffense(forge)}"),
            Tier1: $"+{Amount(forge.PulseGiftAmount.Tier1)} Shield/Pulse on Forge Units",
            Tier2: $"+{Amount(forge.PulseGiftAmount.Tier2)} Shield/Pulse on Forge Units & {ForgeOffense(forge)}"),
        _ => throw new ArgumentOutOfRangeException(nameof(forge), forge.PulseGift, $"{forge.PulseGift} is not a Forge pulse gift."),
    };

    private static string ForgeOffense(ForgeBonuses forge) => forge.OffenseFromUnitTier > 1
        ? $"+{PercentOver(forge.Offense.Tier2)}% Tier {Amount(forge.OffenseFromUnitTier)}+ ATK/Flux"
        : $"+{PercentOver(forge.Offense.Tier2)}% ATK/Flux";

    private static TieredBonus<string> Eclipse(EclipseBonuses eclipse, TraitSynergyFigures figures) => new(
        Inactive: Preview(
            figures,
            EclipsePreview(eclipse.ShiftConduit.Tier1, eclipse.SolarBurn.Tier1, eclipse.UmbralShield.Tier1),
            EclipsePreview(eclipse.ShiftConduit.Tier2, eclipse.SolarBurn.Tier2, eclipse.UmbralShield.Tier2)),
        Tier1: EclipseTier(eclipse.ShiftConduit.Tier1, eclipse.SolarBurn.Tier1, eclipse.UmbralShield.Tier1),
        Tier2: EclipseTier(eclipse.ShiftConduit.Tier2, eclipse.SolarBurn.Tier2, eclipse.UmbralShield.Tier2));

    private static string EclipsePreview(int conduit, int burn, int shield) => (conduit > 0, burn > 0 || shield > 0) switch
    {
        (true, false) => $"+{Amount(conduit)} Conduit/Polarity Shift",
        (true, true) => $"+{Amount(conduit)} Conduit & +{Amount(burn)} Burn / +{Amount(shield)} Shield",
        (false, _) => $"+{Amount(burn)} Burn / +{Amount(shield)} Shield",
    };

    private static string EclipseTier(int conduit, int burn, int shield) => (conduit > 0, burn > 0 || shield > 0) switch
    {
        (true, false) => $"+{Amount(conduit)} Conduit on Polarity Shift",
        (true, true) => $"+{Amount(conduit)} Conduit on Polarity Shift & {EclipseTide(burn, shield)}",
        (false, _) => $"{EclipseTide(burn, shield)} on Polarity Shift",
    };

    private static string EclipseTide(int burn, int shield) => $"+{Amount(burn)} Solar Burn / +{Amount(shield)} Umbral Shield";

    private static TieredBonus<string> Kinetic(KineticBonuses kinetic, TraitSynergyFigures figures) => new(
        Inactive: Preview(
            figures,
            $"+{Amount(kinetic.ShiftShield.Tier1)} Shield/+{Amount(kinetic.ShiftAttack.Tier1)} ATK on Hex-Shift",
            $"+{Amount(kinetic.ShiftShield.Tier2)}/+{Amount(kinetic.ShiftAttack.Tier2)} & +{PercentOver(kinetic.CollisionDamage.Tier2)}% Collision DMG"),
        Tier1: $"+{Amount(kinetic.ShiftShield.Tier1)} Shield & +{Amount(kinetic.ShiftAttack.Tier1)} ATK on Hex-Shift",
        Tier2: $"+{Amount(kinetic.ShiftShield.Tier2)} Shield & +{Amount(kinetic.ShiftAttack.Tier2)} ATK on Hex-Shift, " +
               $"+{PercentOver(kinetic.CollisionDamage.Tier2)}% Collision DMG");
}
