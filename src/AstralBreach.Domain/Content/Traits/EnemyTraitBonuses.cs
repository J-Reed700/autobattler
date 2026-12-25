using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Content.Traits;

/// <summary>
/// The trait synergy bonuses an enemy squad earns, calibrated below the player's. Where the player's bonus feeds a
/// resource only the player has, the enemy's feeds its counterpart: Forge shields the enemy's Forge units each pulse
/// in place of Stars, and its offense reaches every enemy, since enemies are not promoted; Eclipse gathers no
/// Conduit but burns and shields from the first tier, its burn reaching the player's first unit; Swarm leaves mites
/// in place of drones; Chrono's stasis holds the player's frontline, not their commander.
/// </summary>
internal static class EnemyTraitBonuses
{
    public static TraitBonusTable Table { get; } = new(
        bastion: new(
            Aegis: new(
                shielding: new(Inactive: 1.0, Tier1: 1.20, Tier2: 1.40),
                pulseTeamShield: TieredBonus.FromTier2(inactive: 0, value: 8)),
            Forge: new(
                armamentShield: new(Inactive: 0, Tier1: 0, Tier2: 0),
                pulseGift: ForgePulseGift.ForgeUnitShield,
                pulseGiftAmount: new(Inactive: 0, Tier1: 5, Tier2: 8),
                offense: TieredBonus.FromTier2(inactive: 1.0, value: 1.12),
                offenseFromUnitTier: PromotionTiers.Base),
            Kinetic: new(
                shiftShield: new(Inactive: 0, Tier1: 5, Tier2: 10),
                shiftAttack: new(Inactive: 0, Tier1: 1, Tier2: 2),
                collisionDamage: TieredBonus.FromTier2(inactive: 1.0, value: 1.30))),
        arcane: new(
            Flux: new(
                manaRegen: new(Inactive: 1.0, Tier1: 1.25, Tier2: 1.50),
                fluxPower: new(Inactive: 1.0, Tier1: 1.12, Tier2: 1.25)),
            Chrono: new(
                haste: new(Inactive: 1.0, Tier1: 1.12, Tier2: 1.24),
                pulseFoeStasis: TieredBonus.FromTier2(inactive: 0, value: 1),
                stasisReach: FoeReach.FrontlineFoes),
            Eclipse: new(
                shiftConduit: new(Inactive: 0, Tier1: 0, Tier2: 0),
                solarBurn: new(Inactive: 0, Tier1: 1, Tier2: 2),
                burnReach: FoeReach.FirstFoe,
                umbralShield: new(Inactive: 0, Tier1: 6, Tier2: 12))),
        predator: new(
            Swarm: new(
                attack: new(Inactive: 0, Tier1: 3, Tier2: 6),
                deathSummonsPerPulse: new(Inactive: 0, Tier1: 1, Tier2: 2)),
            Blight: new(
                damagePerStack: new(Inactive: 0, Tier1: 3, Tier2: 5)),
            Reaper: new(
                critChance: new(Inactive: 0.0, Tier1: 0.15, Tier2: 0.30),
                critMultiplier: new(Inactive: 0.0, Tier1: 0.20, Tier2: 0.35))));
}
