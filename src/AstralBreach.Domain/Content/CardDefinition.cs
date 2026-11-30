using AstralBreach.Domain.Content.Effects;
using AstralBreach.Domain.Content.Effects.Actions;
using AstralBreach.Domain.Content.Effects.Parts;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Content;

public sealed record CardDefinition(
    CardDefId Id,
    string Name,
    string Description,
    CardType CardType,
    int EnergyCost,
    CardTargetRule TargetRule,
    UnitDefId? DeployUnitDefId = null,
    AugmentDefId? AugmentDefId = null,
    IReadOnlyList<EffectStep>? OrderEffects = null,
    string FactionTag = "neutral",
    CardRarity Rarity = CardRarity.Common,
    bool IsXCost = false,
    bool ExhaustsOnPlay = false,
    int StarCost = 0,
    int StarsGranted = 0)
{
    /// <summary>Every part of the card's order effects, nested parts included, depth first; none without them.</summary>
    public IEnumerable<EffectPart> OrderEffectParts() => (OrderEffects ?? []).SelectMany(step => step.Flatten());

    /// <summary>What the battle reads of the card to judge where it may be played.</summary>
    public CardTargeting Targeting() => new(
        CardType,
        TargetRule,
        DeployUnitDefId,
        CarriesAugment: AugmentDefId.HasValue,
        SacrificesTarget: OrderEffectParts().OfType<SacrificeAction>().Any());

    /// <summary>
    /// The most Commander health the card's order effects can pay, counting steps nested in other steps. A polarity
    /// step runs one side only, but which is not known before the card resolves: a shift-polarity step or rider
    /// earlier in the card, or a trigger an earlier step sets off, can turn the polarity mid-effect. So it counts the
    /// side that pays more, and a card whose cost could kill the commander is never let through.
    /// </summary>
    public int CommanderHealthCost() => (OrderEffects ?? []).Sum(MostHealthPaid);

    private static int MostHealthPaid(EffectPart part) => part switch
    {
        PayCommanderHealthStep pay => pay.Health,
        PolarityStep polarity => Math.Max(MostHealthPaid(polarity.Solar), MostHealthPaid(polarity.Umbral)),
        _ => part.Parts.Sum(child => MostHealthPaid(child.Part))
    };
}
