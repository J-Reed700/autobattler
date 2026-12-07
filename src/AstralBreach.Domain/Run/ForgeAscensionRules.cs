using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Run;

/// <summary>
/// Single owner of every Astral Forge Ascension tribute rule: Salvage and Hull costs by target tier, asset sacrifice
/// requirements, eligible sacrifice queries, and affordability verdicts.
/// </summary>
public static class ForgeAscensionRules
{
    public const int BullionVeteranSalvage = 280;
    public const int BullionApexSalvage = 560;
    public const int LiquidationVeteranSalvage = 180;
    public const int LiquidationApexSalvage = 360;
    public const int StandardSacrificeVeteranSalvage = 120;
    public const int StandardSacrificeApexSalvage = 280;
    public const int PremiumSacrificeVeteranSalvage = 100;
    public const int PremiumSacrificeApexSalvage = 240;
    public const int BloodTitheVeteranSalvage = 80;
    public const int BloodTitheApexSalvage = 180;
    public const int BloodTitheVeteranHull = 20;
    public const int BloodTitheApexHull = 30;
    public const int BloodTitheVeteranMaxHp = 7;
    public const int BloodTitheApexMaxHp = 12;

    /// <summary>Whether <paramref name="targetTier"/> is a tier a Forge Ascension can raise a unit to (Veteran or Apex).</summary>
    public static bool IsAscensionTargetTier(int targetTier) => targetTier is PromotionTiers.Veteran or PromotionTiers.Apex;

    /// <summary>Salvage demanded by <paramref name="kind"/> to ascend a unit to <paramref name="targetTier"/>.</summary>
    public static int SalvageCost(ForgeAscensionTributeKind kind, int targetTier)
    {
        RequireTargetTier(targetTier);
        bool apex = targetTier == PromotionTiers.Apex;
        return kind switch
        {
            ForgeAscensionTributeKind.AstralBullion => apex ? BullionApexSalvage : BullionVeteranSalvage,
            ForgeAscensionTributeKind.TacticalLiquidation => apex ? LiquidationApexSalvage : LiquidationVeteranSalvage,
            ForgeAscensionTributeKind.UnitCannibalize
                or ForgeAscensionTributeKind.GearSmelt => apex ? StandardSacrificeApexSalvage : StandardSacrificeVeteranSalvage,
            ForgeAscensionTributeKind.RelicOffering
                or ForgeAscensionTributeKind.OverclockedPurge => apex ? PremiumSacrificeApexSalvage : PremiumSacrificeVeteranSalvage,
            ForgeAscensionTributeKind.BloodTithe => apex ? BloodTitheApexSalvage : BloodTitheVeteranSalvage,
            _ => throw UnknownTribute(kind)
        };
    }

    /// <summary>Current Commander Hull HP sacrificed by <paramref name="kind"/> to reach <paramref name="targetTier"/>.</summary>
    public static int HullHpCost(ForgeAscensionTributeKind kind, int targetTier)
    {
        RequireTargetTier(targetTier);
        return kind switch
        {
            ForgeAscensionTributeKind.BloodTithe => targetTier == PromotionTiers.Apex ? BloodTitheApexHull : BloodTitheVeteranHull,
            ForgeAscensionTributeKind.UnitCannibalize
                or ForgeAscensionTributeKind.AstralBullion
                or ForgeAscensionTributeKind.GearSmelt
                or ForgeAscensionTributeKind.RelicOffering
                or ForgeAscensionTributeKind.OverclockedPurge
                or ForgeAscensionTributeKind.TacticalLiquidation => 0,
            _ => throw UnknownTribute(kind)
        };
    }

    /// <summary>Permanent Commander Max HP sacrificed by <paramref name="kind"/> to reach <paramref name="targetTier"/>.</summary>
    public static int MaxHpCost(ForgeAscensionTributeKind kind, int targetTier)
    {
        RequireTargetTier(targetTier);
        return kind switch
        {
            ForgeAscensionTributeKind.BloodTithe => targetTier == PromotionTiers.Apex ? BloodTitheApexMaxHp : BloodTitheVeteranMaxHp,
            ForgeAscensionTributeKind.UnitCannibalize
                or ForgeAscensionTributeKind.AstralBullion
                or ForgeAscensionTributeKind.GearSmelt
                or ForgeAscensionTributeKind.RelicOffering
                or ForgeAscensionTributeKind.OverclockedPurge
                or ForgeAscensionTributeKind.TacticalLiquidation => 0,
            _ => throw UnknownTribute(kind)
        };
    }

    public static bool RequiresCardSacrifice(ForgeAscensionTributeKind kind) => kind switch
    {
        ForgeAscensionTributeKind.UnitCannibalize
            or ForgeAscensionTributeKind.OverclockedPurge
            or ForgeAscensionTributeKind.TacticalLiquidation => true,
        ForgeAscensionTributeKind.BloodTithe
            or ForgeAscensionTributeKind.AstralBullion
            or ForgeAscensionTributeKind.GearSmelt
            or ForgeAscensionTributeKind.RelicOffering => false,
        _ => throw UnknownTribute(kind)
    };

    public static bool RequiresGearSacrifice(ForgeAscensionTributeKind kind) => kind switch
    {
        ForgeAscensionTributeKind.GearSmelt => true,
        ForgeAscensionTributeKind.UnitCannibalize
            or ForgeAscensionTributeKind.BloodTithe
            or ForgeAscensionTributeKind.AstralBullion
            or ForgeAscensionTributeKind.RelicOffering
            or ForgeAscensionTributeKind.OverclockedPurge
            or ForgeAscensionTributeKind.TacticalLiquidation => false,
        _ => throw UnknownTribute(kind)
    };

    public static bool RequiresRelicSacrifice(ForgeAscensionTributeKind kind) => kind switch
    {
        ForgeAscensionTributeKind.RelicOffering => true,
        ForgeAscensionTributeKind.UnitCannibalize
            or ForgeAscensionTributeKind.BloodTithe
            or ForgeAscensionTributeKind.AstralBullion
            or ForgeAscensionTributeKind.GearSmelt
            or ForgeAscensionTributeKind.OverclockedPurge
            or ForgeAscensionTributeKind.TacticalLiquidation => false,
        _ => throw UnknownTribute(kind)
    };

    /// <summary>Whether <paramref name="candidate"/> can be destroyed to pay <paramref name="kind"/> when ascending <paramref name="target"/>.</summary>
    public static bool IsEligibleCardSacrifice(
        ForgeAscensionTributeKind kind,
        RunCardEntry target,
        RunCardEntry candidate,
        CardDefinition candidateDefinition)
    {
        ArgumentNullException.ThrowIfNull(target);
        ArgumentNullException.ThrowIfNull(candidate);
        ArgumentNullException.ThrowIfNull(candidateDefinition);
        if (candidate.RunCardId == target.RunCardId)
        {
            return false;
        }

        return kind switch
        {
            ForgeAscensionTributeKind.UnitCannibalize => candidateDefinition.Play.CardType == CardType.Unit,
            ForgeAscensionTributeKind.OverclockedPurge => candidate.UpgradeLevel >= CardUpgradeLevel.Upgraded,
            ForgeAscensionTributeKind.TacticalLiquidation => candidateDefinition.Play.CardType != CardType.Unit,
            ForgeAscensionTributeKind.BloodTithe
                or ForgeAscensionTributeKind.AstralBullion
                or ForgeAscensionTributeKind.GearSmelt
                or ForgeAscensionTributeKind.RelicOffering => false,
            _ => throw UnknownTribute(kind)
        };
    }

    /// <summary>Whether the commander survives paying <paramref name="hullCost"/> and <paramref name="maxHpCost"/>.</summary>
    public static bool CanPayHealth(RunResources resources, int hullCost, int maxHpCost)
    {
        ArgumentNullException.ThrowIfNull(resources);
        return (hullCost == 0 && maxHpCost == 0)
            || (resources.CurrentHp > hullCost && resources.MaxHp - maxHpCost >= RunResources.MinimumMaxHp);
    }

    /// <summary>Every distinct gear sacrifice target currently owned across stash, commander, and deck cards.</summary>
    public static IReadOnlyList<GearSacrificeTarget> EligibleGearTargets(
        IReadOnlyList<RunCardEntry> deck,
        IReadOnlyList<ItemDefId> stash,
        IReadOnlyList<ItemDefId> commanderItems)
    {
        ArgumentNullException.ThrowIfNull(deck);
        ArgumentNullException.ThrowIfNull(stash);
        ArgumentNullException.ThrowIfNull(commanderItems);
        var targets = new List<GearSacrificeTarget>();
        foreach (ItemDefId itemId in stash.Distinct())
        {
            targets.Add(GearSacrificeTarget.FromStash(itemId));
        }

        foreach (ItemDefId itemId in commanderItems.Distinct())
        {
            targets.Add(GearSacrificeTarget.FromCommander(itemId));
        }

        foreach (RunCardEntry card in deck)
        {
            foreach (ItemDefId itemId in card.EquippedItemIds.Distinct())
            {
                targets.Add(GearSacrificeTarget.FromCard(card.RunCardId, itemId));
            }
        }

        return targets;
    }

    /// <summary>Owned relics eligible for Relic Disassembly: every relic after the commander's protected starter relic.</summary>
    public static IReadOnlyList<RelicDefId> EligibleRelics(IReadOnlyList<RelicDefId> ownedRelics)
    {
        ArgumentNullException.ThrowIfNull(ownedRelics);
        return ownedRelics.Count <= 1 ? [] : ownedRelics.Skip(1).ToList();
    }

    private static void RequireTargetTier(int targetTier)
    {
        if (!IsAscensionTargetTier(targetTier))
        {
            throw new ArgumentOutOfRangeException(
                nameof(targetTier),
                targetTier,
                $"Forge ascension targets tier {PromotionTiers.Veteran} or {PromotionTiers.Apex}.");
        }
    }

    private static ArgumentOutOfRangeException UnknownTribute(ForgeAscensionTributeKind kind) =>
        new(nameof(kind), kind, "Unknown Forge Ascension tribute kind.");
}
