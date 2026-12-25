using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Content.Traits;

/// <summary>The trait synergy bonuses the player's squad earns.</summary>
internal static class PlayerTraitBonuses
{
    public static TraitBonusTable Table { get; } = new(
        bastion: new(
            Aegis: new(
                shielding: new(Inactive: 1.0, Tier1: 1.25, Tier2: 1.60),
                pulseTeamShield: TieredBonus.FromTier2(inactive: 0, value: 12)),
            Forge: new(
                armamentShield: new(Inactive: 0, Tier1: 8, Tier2: 14),
                pulseGift: ForgePulseGift.Embers,
                pulseGiftAmount: new(Inactive: 0, Tier1: 1, Tier2: 2),
                offense: TieredBonus.FromTier2(inactive: 1.0, value: 1.25),
                offenseFromUnitTier: PromotionTiers.Veteran),
            Kinetic: new(
                shiftShield: new(Inactive: 0, Tier1: 6, Tier2: 12),
                shiftAttack: new(Inactive: 0, Tier1: 1, Tier2: 2),
                collisionDamage: TieredBonus.FromTier2(inactive: 1.0, value: 1.50))),
        arcane: new(
            Flux: new(
                manaRegen: new(Inactive: 1.0, Tier1: 1.30, Tier2: 1.65),
                fluxPower: new(Inactive: 1.0, Tier1: 1.15, Tier2: 1.35)),
            Chrono: new(
                haste: new(Inactive: 1.0, Tier1: 1.15, Tier2: 1.30),
                pulseFoeStasis: TieredBonus.FromTier2(inactive: 0, value: 2),
                stasisReach: FoeReach.EveryFoe),
            Eclipse: new(
                shiftConduit: new(Inactive: 0, Tier1: 4, Tier2: 8),
                solarBurn: TieredBonus.FromTier2(inactive: 0, value: 2),
                burnReach: FoeReach.EveryFoe,
                umbralShield: TieredBonus.FromTier2(inactive: 0, value: 12))),
        predator: new(
            Swarm: new(
                attack: new(Inactive: 0, Tier1: 4, Tier2: 10),
                deathSummonsPerPulse: new(Inactive: 0, Tier1: 2, Tier2: 4)),
            Blight: new(
                damagePerStack: new(Inactive: 0, Tier1: 3, Tier2: 5)),
            Reaper: new(
                critChance: new(Inactive: 0.0, Tier1: 0.20, Tier2: 0.40),
                critMultiplier: new(Inactive: 0.0, Tier1: 0.25, Tier2: 0.50))));
}
