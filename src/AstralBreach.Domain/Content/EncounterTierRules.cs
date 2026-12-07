using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Content;

/// <summary>
/// The single owner of enemy and map-node visual tier escalation across Breach Depths, Awakened Boss pacts, and
/// Overclocked Apex Elites. Visual stages pick higher-tier art and presentation without altering enemy combat stats,
/// which remain owned by sector and Breach Depth scaling.
/// </summary>
public static class EncounterTierRules
{
    /// <summary>The lowest Breach Depth at which an unawakened Act Boss displays its Veteran stage.</summary>
    public const int VeteranBossMinDepth = 2;

    /// <summary>The lowest Breach Depth at which an unawakened Act Boss displays its Apex stage.</summary>
    public const int ApexBossMinDepth = 4;

    /// <summary>The lowest Act at which an Overclocked Apex Elite flagship displays its Apex stage.</summary>
    public const int ApexOverclockedEliteMinAct = 3;

    /// <summary>
    /// The visual stage an Act Boss displays at <paramref name="breachDepth"/> under <paramref name="modifier"/>:
    /// depths 0–1 are Base, 2–3 are Veteran, and 4–5 are Apex; an Apex/Overclocked pact escalates by one stage,
    /// capped at Apex.
    /// </summary>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="breachDepth"/> is outside the played range or <paramref name="modifier"/> is undefined.</exception>
    public static PromotionStage BossVisualStage(int breachDepth, SectorModifier modifier)
    {
        _ = BreachDepthModifiers.ForDepth(breachDepth);
        SectorModifierRule rule = SectorModifierRules.For(modifier);
        PromotionStage baseStage = breachDepth switch
        {
            < VeteranBossMinDepth => PromotionStage.Base,
            < ApexBossMinDepth => PromotionStage.Veteran,
            _ => PromotionStage.Apex
        };
        return rule.IsApex ? EscalateStage(baseStage) : baseStage;
    }

    /// <summary>
    /// The visual stage the flagship doctrine bearer displays in an Overclocked Apex Elite fight in <paramref name="actNumber"/>:
    /// Veteran in Acts 1–2 and Apex in Acts 3–5.
    /// </summary>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="actNumber"/> is outside Acts 1–5.</exception>
    public static PromotionStage OverclockedEliteVisualStage(int actNumber) => actNumber switch
    {
        >= 1 and < ApexOverclockedEliteMinAct => PromotionStage.Veteran,
        >= ApexOverclockedEliteMinAct and <= 5 => PromotionStage.Apex,
        _ => throw new ArgumentOutOfRangeException(nameof(actNumber), actNumber, $"Act {actNumber} has no elite visual tier.")
    };

    /// <summary>
    /// The visual stage an enemy of <paramref name="unitClass"/> displays in an encounter of <paramref name="tier"/>
    /// fought in <paramref name="actNumber"/> at <paramref name="breachDepth"/> under <paramref name="modifier"/>.
    /// </summary>
    /// <exception cref="ArgumentOutOfRangeException">Any enum argument, act number, or breach depth is outside its valid domain.</exception>
    public static PromotionStage EnemyVisualStageFor(
        EncounterTier tier,
        int actNumber,
        int breachDepth,
        SectorModifier modifier,
        UnitClass unitClass,
        bool isDoctrineBearer)
    {
        ValidateUnitClass(unitClass);
        PromotionStage overclockedEliteStage = OverclockedEliteVisualStage(actNumber);
        PromotionStage bossStage = BossVisualStage(breachDepth, modifier);
        bool isApexSector = SectorModifierRules.For(modifier).IsApex;
        return tier switch
        {
            EncounterTier.Skirmish => PromotionStage.Base,
            EncounterTier.Elite => isApexSector && isDoctrineBearer ? overclockedEliteStage : PromotionStage.Base,
            EncounterTier.Boss => unitClass == UnitClass.Boss ? bossStage : PromotionStage.Base,
            _ => throw new ArgumentOutOfRangeException(nameof(tier), tier, "Undefined encounter tier.")
        };
    }

    /// <summary>
    /// The visual stage of the featured enemy previewed for a Star Chart node of <paramref name="nodeType"/>
    /// in <paramref name="actNumber"/> at <paramref name="breachDepth"/> under <paramref name="modifier"/>.
    /// </summary>
    /// <exception cref="ArgumentOutOfRangeException">Any enum argument, act number, or breach depth is outside its valid domain.</exception>
    public static PromotionStage FeaturedUnitStageFor(
        MapNodeType nodeType,
        int actNumber,
        int breachDepth,
        SectorModifier modifier) => nodeType switch
    {
        MapNodeType.Boss => EnemyVisualStageFor(EncounterTier.Boss, actNumber, breachDepth, modifier, UnitClass.Boss, isDoctrineBearer: false),
        MapNodeType.Elite => EnemyVisualStageFor(EncounterTier.Elite, actNumber, breachDepth, modifier, UnitClass.Champion, isDoctrineBearer: true),
        MapNodeType.Skirmish => EnemyVisualStageFor(EncounterTier.Skirmish, actNumber, breachDepth, modifier, UnitClass.Champion, isDoctrineBearer: false),
        MapNodeType.ForgeCamp
            or MapNodeType.VoidMarket
            or MapNodeType.AnomalyShrine
            or MapNodeType.TreasureVault
            or MapNodeType.ArmoryRelay => ValidateNonCombatNode(actNumber, breachDepth, modifier),
        _ => throw new ArgumentOutOfRangeException(nameof(nodeType), nodeType, "Undefined map node type.")
    };

    private static PromotionStage EscalateStage(PromotionStage stage) => stage switch
    {
        PromotionStage.Base => PromotionStage.Veteran,
        PromotionStage.Veteran => PromotionStage.Apex,
        PromotionStage.Apex or PromotionStage.PastApex => PromotionStage.Apex,
        _ => throw new ArgumentOutOfRangeException(nameof(stage), stage, "Undefined promotion stage.")
    };

    private static PromotionStage ValidateNonCombatNode(int actNumber, int breachDepth, SectorModifier modifier)
    {
        _ = OverclockedEliteVisualStage(actNumber);
        _ = BossVisualStage(breachDepth, modifier);
        return PromotionStage.Base;
    }

    private static void ValidateUnitClass(UnitClass unitClass)
    {
        switch (unitClass)
        {
            case UnitClass.Commander:
            case UnitClass.Champion:
            case UnitClass.Swarm:
            case UnitClass.Banner:
            case UnitClass.Boss:
                return;
            default:
                throw new ArgumentOutOfRangeException(nameof(unitClass), unitClass, "Undefined unit class.");
        }
    }
}
