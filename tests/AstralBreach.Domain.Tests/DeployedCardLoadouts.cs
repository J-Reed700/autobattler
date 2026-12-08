using AstralBreach.Domain.Battle;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Tests;

/// <summary>Deployed-card loadouts as the battle tests state them.</summary>
internal static class DeployedCardLoadouts
{
    /// <summary>An unmodified base-tier card carrying no upgrade, enchantment, or gear.</summary>
    public static DeployedCardLoadout Plain { get; } = new(UpgradeLevel: 0, PromotionTiers.Base, Enchantment: null, EquippedItems: []);
}
