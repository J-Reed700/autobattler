using AstralBreach.Domain.Content;
using AstralBreach.Domain.Content.Effects;
using AstralBreach.Domain.Content.Effects.Actions;
using AstralBreach.Domain.Content.Effects.Amounts;
using AstralBreach.Domain.Content.Effects.Parts;
using AstralBreach.Domain.Content.Effects.Riders;
using AstralBreach.Domain.Content.Effects.Targeting;

namespace AstralBreach.BalanceRunner.Bot;

/// <summary>
/// The questions the battle bot asks about what an order card's effects do, answered from the effect steps'
/// types. Parts are searched depth first, nested parts included, so a polarity step's sides count too. Each getter
/// has a matching test, and a tactic asks for a part only once the test has said the card has it, so a missing part
/// throws.
/// </summary>
internal static class CardEffects
{
    private const int DefaultAreaRadius = 1;

    /// <summary>Whether any of the card's effect parts is a <typeparamref name="TPart"/>.</summary>
    public static bool Has<TPart>(CardDefinition card)
        where TPart : EffectPart => card.Play.OrderEffectParts().OfType<TPart>().Any();

    /// <summary>The card's first <typeparamref name="TPart"/>.</summary>
    /// <exception cref="InvalidOperationException">The card has none.</exception>
    public static TPart First<TPart>(CardDefinition card)
        where TPart : EffectPart =>
        card.Play.OrderEffectParts().OfType<TPart>().FirstOrDefault() ?? throw Missing(card, typeof(TPart).Name);

    /// <summary>Whether a targeted step aims a <typeparamref name="TAction"/> at the units a <typeparamref name="TSelector"/> chooses.</summary>
    public static bool Aims<TSelector, TAction>(CardDefinition card)
        where TSelector : TargetSelector
        where TAction : UnitAction => Aimed<TSelector, TAction>(card).Any();

    /// <summary>The first <typeparamref name="TAction"/> a targeted step aims with a <typeparamref name="TSelector"/>, with that selector.</summary>
    /// <exception cref="InvalidOperationException">No step does.</exception>
    public static (TSelector Selector, TAction Action) FirstAimed<TSelector, TAction>(CardDefinition card)
        where TSelector : TargetSelector
        where TAction : UnitAction =>
        Aimed<TSelector, TAction>(card)
            .Select(static aimed => ((TSelector Selector, TAction Action)?)aimed)
            .FirstOrDefault() ?? throw Missing(card, $"{typeof(TAction).Name} aimed by a {typeof(TSelector).Name}");

    /// <summary>
    /// Whether the card pays the player back: it grants energy, draws cards, or damages its primary target and
    /// rewards the player if that kills it.
    /// </summary>
    public static bool GrantsResources(CardDefinition card) =>
        Has<GrantEnergyStep>(card) || Has<DrawCardsStep>(card) || RefundsKillOnTarget(card);

    /// <summary>Whether the card also shields its primary target, buffs the ally it targets or refills its mana.</summary>
    public static bool SupportsTargetAlly(CardDefinition card) =>
        Aims<PrimaryTargetSelector, GrantShieldAction>(card) ||
        Aims<TargetAllyOrSelfSelector, BuffAction>(card) ||
        Has<FillManaAction>(card);

    /// <summary>Whether a polarity step's Solar side targets with a <typeparamref name="TSelector"/>.</summary>
    public static bool HasPolarityStrikeWith<TSelector>(CardDefinition card)
        where TSelector : TargetSelector =>
        card.Play.OrderEffectParts().OfType<PolarityStep>().Any(step => step.Solar is TargetedStep { Targets: TSelector });

    /// <summary>Whether a targeted step, a polarity side's included, damages every enemy.</summary>
    public static bool StrikesEveryEnemy(CardDefinition card) =>
        card.Play.OrderEffectParts().OfType<TargetedStep>().Any(step =>
            step.Targets is AllSelector { Side: TargetSide.Enemies } && step.Actions.OfType<DamageAction>().Any());

    /// <summary>Whether the card has a hit that grows with the stars spent.</summary>
    public static bool HasDamagePerStar(CardDefinition card) => StarScaledHits(card).Any();

    /// <summary>The base damage, commander flux scaling ratio and damage per star of the card's first hit that grows with the stars spent.</summary>
    /// <exception cref="InvalidOperationException">The card has none.</exception>
    public static (int Base, double FluxRatio, int PerStar) DamagePerStar(CardDefinition card) =>
        StarScaledHits(card)
            .Select(amount => amount.Base is FluxScaledAmount flux
                ? ((int Base, double FluxRatio, int PerStar)?)(flux.Base, flux.FluxRatio, amount.BonusPerEmber)
                : throw new InvalidOperationException($"Card {card.Id} star-scaled hit uses {amount.Base.GetType().Name} instead of FluxScaledAmount."))
            .FirstOrDefault() ?? throw Missing(card, "hit that grows with the stars spent");

    /// <summary>The energy the card's steps grant.</summary>
    public static int EnergyGranted(CardDefinition card) => card.Play.OrderEffectParts().OfType<GrantEnergyStep>().Sum(step => step.Energy);

    /// <summary>The radius of the card's first area selector; a card without one counts as hitting the hexes beside the aimed one.</summary>
    public static int AreaRadius(CardDefinition card) =>
        card.Play.OrderEffectParts().OfType<WithinRadiusSelector>().Select(selector => selector.Radius).DefaultIfEmpty(DefaultAreaRadius).First();

    /// <summary>Whether the card picks enemies in an area.</summary>
    public static bool HitsEnemyArea(CardDefinition card) =>
        card.Play.OrderEffectParts().OfType<WithinRadiusSelector>().Any(selector => selector.Side == TargetSide.Enemies);

    private static IEnumerable<(TSelector Selector, TAction Action)> Aimed<TSelector, TAction>(CardDefinition card)
        where TSelector : TargetSelector
        where TAction : UnitAction =>
        card.Play.OrderEffectParts()
            .OfType<TargetedStep>()
            .Where(step => step.Targets is TSelector)
            .SelectMany(step => step.Actions.OfType<TAction>().Select(action => ((TSelector)step.Targets, action)));

    private static IEnumerable<PlusPerEmberAmount> StarScaledHits(CardDefinition card) =>
        card.Play.OrderEffectParts()
            .OfType<DamageAction>()
            .Select(action => action.Amount)
            .OfType<PlusPerEmberAmount>()
            .Where(amount => amount.Base is FluxScaledAmount);

    private static bool RefundsKillOnTarget(CardDefinition card) =>
        card.Play.OrderEffectParts().OfType<TargetedStep>().Any(step =>
            step.Targets is PrimaryTargetSelector &&
            step.Actions.OfType<DamageAction>().Any() &&
            step.Riders.OfType<RewardOnKillRider>().Any());

    private static InvalidOperationException Missing(CardDefinition card, string part) =>
        new($"Card {card.Id} has no {part}; ask whether it has one first.");
}
