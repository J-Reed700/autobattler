using AstralBreach.Application.Rules;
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
        return Describe(trait.Trait, trait.ActiveTier, trait.Bonuses);
    }

    /// <summary>The text of <paramref name="trait"/>'s bonus at <paramref name="tier"/>, from <paramref name="bonuses"/>.</summary>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="trait"/> is not a <see cref="UnitTrait"/> member.</exception>
    public static string Describe(UnitTrait trait, int tier, TraitBonusTable bonuses)
    {
        ArgumentNullException.ThrowIfNull(bonuses);
        TieredBonus<string> text = trait switch
        {
            UnitTrait.Aegis => Aegis(bonuses.Aegis),
            UnitTrait.Flux => Flux(bonuses.Flux),
            UnitTrait.Swarm => Swarm(bonuses.Swarm, SummonName(bonuses.Side)),
            UnitTrait.Blight => Blight(bonuses.Blight),
            UnitTrait.Chrono => Chrono(bonuses.Chrono),
            UnitTrait.Reaper => Reaper(bonuses.Reaper),
            UnitTrait.Forge => Forge(bonuses.Forge),
            UnitTrait.Eclipse => Eclipse(bonuses.Eclipse),
            UnitTrait.Kinetic => Kinetic(bonuses.Kinetic),
            _ => throw new ArgumentOutOfRangeException(nameof(trait), trait, $"{trait} is not a unit trait."),
        };
        return text.At(tier);
    }

    /// <summary>The text for a trait below its first tier: what each tier grants, after the unit count that reaches it.</summary>
    private static string Preview(string tier1, string tier2) =>
        $"({Amount(RuleFigures.Current.Tier1Threshold)}) {tier1}  ({Amount(RuleFigures.Current.Tier2Threshold)}) {tier2}";

    /// <summary>The short name of the unit a side's Swarm synergy leaves where one of its units falls.</summary>
    private static string SummonName(Faction side) => side switch
    {
        Faction.Player => "Drone",
        Faction.Enemy => "Mite",
        _ => throw new ArgumentOutOfRangeException(nameof(side), side, "A unit fights for the player or the enemy."),
    };

    private static TieredBonus<string> Aegis(AegisBonuses aegis) => new(
        Inactive: Preview(
            $"+{PercentOver(aegis.Shielding.Tier1)}% Shield",
            $"+{PercentOver(aegis.Shielding.Tier2)}% & +{Amount(aegis.PulseTeamShield.Tier2)} Pulse Shield"),
        Tier1: $"+{PercentOver(aegis.Shielding.Tier1)}% Allied Shielding",
        Tier2: $"+{PercentOver(aegis.Shielding.Tier2)}% Shielding & +{Amount(aegis.PulseTeamShield.Tier2)} Team Shield/Pulse");

    private static TieredBonus<string> Flux(FluxBonuses flux) => new(
        Inactive: Preview(
            $"+{PercentOver(flux.ManaRegen.Tier1)}% Mana/+{PercentOver(flux.FluxPower.Tier1)}% Flux",
            $"+{PercentOver(flux.ManaRegen.Tier2)}%/+{PercentOver(flux.FluxPower.Tier2)}%"),
        Tier1: $"+{PercentOver(flux.ManaRegen.Tier1)}% Mana Regen & +{PercentOver(flux.FluxPower.Tier1)}% Flux Power",
        Tier2: $"+{PercentOver(flux.ManaRegen.Tier2)}% Mana Regen & +{PercentOver(flux.FluxPower.Tier2)}% Flux Power");

    private static TieredBonus<string> Swarm(SwarmBonuses swarm, string summon) => new(
        Inactive: Preview(
            $"+{Amount(swarm.Attack.Tier1)} ATK & {Amount(swarm.DeathSummonsPerPulse.Tier1)} {Plural(summon, swarm.DeathSummonsPerPulse.Tier1)}",
            $"+{Amount(swarm.Attack.Tier2)} ATK & {Amount(swarm.DeathSummonsPerPulse.Tier2)} {Plural(summon, swarm.DeathSummonsPerPulse.Tier2)}"),
        Tier1: $"+{Amount(swarm.Attack.Tier1)} Swarm ATK & {Amount(swarm.DeathSummonsPerPulse.Tier1)} {summon} Respawns/Pulse",
        Tier2: $"+{Amount(swarm.Attack.Tier2)} Swarm ATK & {Amount(swarm.DeathSummonsPerPulse.Tier2)} {summon} Respawns/Pulse");

    private static string Plural(string name, int count) => count == 1 ? name : $"{name}s";

    // The "/s" restates the burn interval, which BlightBonuses keeps as a whole number of seconds.
    private static TieredBonus<string> Blight(BlightBonuses blight)
    {
        int shed = RuleFigures.Current.Statuses.Blight.TraitStacksShedPerBurn;
        return new(
            Inactive: Preview(
                $"{Amount(blight.DamagePerStack.Tier1)} Flux/stack DoT",
                $"{Amount(blight.DamagePerStack.Tier2)} Flux/stack DoT"),
            Tier1: $"Blight burns {Amount(blight.DamagePerStack.Tier1)} Flux/stack/s (decays {Amount(shed)}/s)",
            Tier2: $"Blight burns {Amount(blight.DamagePerStack.Tier2)} Flux/stack/s (decays {Amount(shed)}/s)");
    }

    private static TieredBonus<string> Chrono(ChronoBonuses chrono) => new(
        Inactive: Preview(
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

    private static TieredBonus<string> Reaper(ReaperBonuses reaper) => new(
        Inactive: Preview(
            $"+{Percent(reaper.CritChance.Tier1)}% Crit/+{Percent(reaper.CritMultiplier.Tier1)}% DMG",
            $"+{Percent(reaper.CritChance.Tier2)}%/+{Percent(reaper.CritMultiplier.Tier2)}%"),
        Tier1: $"+{Percent(reaper.CritChance.Tier1)}% Crit Chance & +{Percent(reaper.CritMultiplier.Tier1)}% Crit Damage",
        Tier2: $"+{Percent(reaper.CritChance.Tier2)}% Crit Chance & +{Percent(reaper.CritMultiplier.Tier2)}% Crit Damage");

    private static TieredBonus<string> Forge(ForgeBonuses forge) => forge.PulseGift switch
    {
        ForgePulseGift.Stars => new(
            Inactive: Preview(
                $"+{Amount(forge.ArmamentShield.Tier1)} Forge Shield/+{Amount(forge.PulseGiftAmount.Tier1)} Star",
                $"+{Amount(forge.PulseGiftAmount.Tier2)} Stars & {ForgeOffense(forge)}"),
            Tier1: $"+{Amount(forge.ArmamentShield.Tier1)} Shield on Armament/Forge & +{Amount(forge.PulseGiftAmount.Tier1)} Star/Pulse",
            Tier2: $"+{Amount(forge.ArmamentShield.Tier2)} Forge Shield, +{Amount(forge.PulseGiftAmount.Tier2)} Stars/Pulse & {ForgeOffense(forge)}"),
        ForgePulseGift.ForgeUnitShield => new(
            Inactive: Preview(
                $"+{Amount(forge.PulseGiftAmount.Tier1)} Forge Unit Shield",
                $"+{Amount(forge.PulseGiftAmount.Tier2)} Shield & {ForgeOffense(forge)}"),
            Tier1: $"+{Amount(forge.PulseGiftAmount.Tier1)} Shield/Pulse on Forge Units",
            Tier2: $"+{Amount(forge.PulseGiftAmount.Tier2)} Shield/Pulse on Forge Units & {ForgeOffense(forge)}"),
        _ => throw new ArgumentOutOfRangeException(nameof(forge), forge.PulseGift, $"{forge.PulseGift} is not a Forge pulse gift."),
    };

    private static string ForgeOffense(ForgeBonuses forge) => forge.OffenseFromUnitTier > 1
        ? $"+{PercentOver(forge.Offense.Tier2)}% Tier {Amount(forge.OffenseFromUnitTier)}+ ATK/Flux"
        : $"+{PercentOver(forge.Offense.Tier2)}% ATK/Flux";

    private static TieredBonus<string> Eclipse(EclipseBonuses eclipse) => new(
        Inactive: Preview(
            EclipsePreview(eclipse.ShiftConduit.Tier1, eclipse.SolarBurn.Tier1, eclipse.UmbralShield.Tier1),
            EclipsePreview(eclipse.ShiftConduit.Tier2, eclipse.SolarBurn.Tier2, eclipse.UmbralShield.Tier2)),
        Tier1: EclipseTier(eclipse.ShiftConduit.Tier1, eclipse.SolarBurn.Tier1, eclipse.UmbralShield.Tier1),
        Tier2: EclipseTier(eclipse.ShiftConduit.Tier2, eclipse.SolarBurn.Tier2, eclipse.UmbralShield.Tier2));

    private static string EclipsePreview(int conduit, int burn, int shield) => (conduit > 0, burn > 0 || shield > 0) switch
    {
        (true, false) => $"+{Amount(conduit)} Conduit/Shift",
        (true, true) => $"+{Amount(conduit)} Conduit & +{Amount(burn)} Burn / +{Amount(shield)} Shield",
        (false, _) => $"+{Amount(burn)} Burn / +{Amount(shield)} Shield",
    };

    private static string EclipseTier(int conduit, int burn, int shield) => (conduit > 0, burn > 0 || shield > 0) switch
    {
        (true, false) => $"+{Amount(conduit)} Conduit on Polarity Shift",
        (true, true) => $"+{Amount(conduit)} Conduit on Shift & {EclipseTide(burn, shield)}",
        (false, _) => $"{EclipseTide(burn, shield)} on Shift",
    };

    private static string EclipseTide(int burn, int shield) => $"+{Amount(burn)} Solar Burn / +{Amount(shield)} Umbral Shield";

    private static TieredBonus<string> Kinetic(KineticBonuses kinetic) => new(
        Inactive: Preview(
            $"+{Amount(kinetic.ShiftShield.Tier1)} Shield/+{Amount(kinetic.ShiftAttack.Tier1)} ATK on Shift",
            $"+{Amount(kinetic.ShiftShield.Tier2)}/+{Amount(kinetic.ShiftAttack.Tier2)} & +{PercentOver(kinetic.CollisionDamage.Tier2)}% Collision DMG"),
        Tier1: $"+{Amount(kinetic.ShiftShield.Tier1)} Shield & +{Amount(kinetic.ShiftAttack.Tier1)} ATK on Shift",
        Tier2: $"+{Amount(kinetic.ShiftShield.Tier2)} Shield & +{Amount(kinetic.ShiftAttack.Tier2)} ATK on Shift, " +
               $"+{PercentOver(kinetic.CollisionDamage.Tier2)}% Collision DMG");
}
