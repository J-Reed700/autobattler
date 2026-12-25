using AstralBreach.Domain.Content.Effects;
using AstralBreach.Domain.Content.Effects.Actions;
using AstralBreach.Domain.Content.Effects.Parts;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Content;

/// <summary>What a card is played on and what playing it does: the unit it deploys, the augment it attaches or the order it runs.</summary>
/// <param name="CardType">The card's type.</param>
/// <param name="TargetRule">What the card is played on.</param>
/// <param name="DeployUnitDefId">The unit the card deploys; null for a card that deploys none.</param>
/// <param name="AugmentDefId">The augment the card attaches; null for a card that attaches none.</param>
/// <param name="OrderEffects">The steps an order card runs when it is played; null on every other card, which runs none.</param>
/// <param name="ExhaustsOnPlay">Whether the card leaves the battle once played, rather than going to the discard pile.</param>
/// <param name="EmbersGranted">The Embers a successful play of the card adds.</param>
public sealed record CardPlay(
    CardType CardType,
    CardTargetRule TargetRule,
    UnitDefId? DeployUnitDefId = null,
    AugmentDefId? AugmentDefId = null,
    IReadOnlyList<EffectStep>? OrderEffects = null,
    bool ExhaustsOnPlay = false,
    int EmbersGranted = 0)
{
    /// <summary>Every part of the card's order effects, nested parts included, depth first; none without them.</summary>
    public IEnumerable<EffectPart> OrderEffectParts() => (OrderEffects ?? []).SelectMany(step => step.Flatten());

    /// <summary>The construct units the card's order effects can forge or summon, in order of appearance; none for other cards.</summary>
    public IEnumerable<UnitDefId> ForgedConstructs() =>
        OrderEffectParts().OfType<ForgeConstructStep>().Select(static step => step.Construct);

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
