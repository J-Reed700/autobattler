using AstralBreach.Domain.Content.Effects;
using AstralBreach.Domain.Content.Effects.Actions;
using AstralBreach.Domain.Content.Effects.Parts;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Content;

/// <summary>A kind of card: what it costs, what it targets and what playing it does.</summary>
/// <param name="Id">The card's ID.</param>
/// <param name="Name">The name the card is shown by.</param>
/// <param name="Description">What the card does, in words.</param>
/// <param name="CardType">The card's type.</param>
/// <param name="EnergyCost">The Energy the card costs before upgrades; unused by an X-cost card.</param>
/// <param name="TargetRule">What the card is played on.</param>
/// <param name="FactionTag">The faction the card belongs to, or <see cref="FactionTags.Neutral"/>.</param>
/// <param name="DeployUnitDefId">The unit the card deploys; null for a card that deploys none.</param>
/// <param name="AugmentDefId">The augment the card attaches; null for a card that attaches none.</param>
/// <param name="OrderEffects">The steps an order card runs when it is played; null on every other card, which runs none.</param>
/// <param name="Rarity">How rare the card is.</param>
/// <param name="IsXCost">Whether the card spends all the Energy there is, which sets its X.</param>
/// <param name="ExhaustsOnPlay">Whether the card leaves the battle once played, rather than going to the discard pile.</param>
/// <param name="StarCost">The Stars the card costs.</param>
/// <param name="StarsGranted">The Stars a successful play of the card adds.</param>
public sealed record CardDefinition(
    CardDefId Id,
    string Name,
    string Description,
    CardType CardType,
    int EnergyCost,
    CardTargetRule TargetRule,
    string FactionTag,
    UnitDefId? DeployUnitDefId = null,
    AugmentDefId? AugmentDefId = null,
    IReadOnlyList<EffectStep>? OrderEffects = null,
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
