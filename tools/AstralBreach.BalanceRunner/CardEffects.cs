using AstralBreach.Domain.Content;
using AstralBreach.Domain.Content.Effects;
using AstralBreach.Domain.Content.Effects.Actions;
using AstralBreach.Domain.Content.Effects.Amounts;
using AstralBreach.Domain.Content.Effects.Parts;
using AstralBreach.Domain.Content.Effects.Riders;
using AstralBreach.Domain.Content.Effects.Targeting;

namespace AstralBreach.BalanceRunner;

/// <summary>
/// The questions the battle bot asks about what an order card's effects do, answered from the effect steps'
/// types. Parts are searched depth first, nested parts included, so a polarity step's sides count too.
/// </summary>
internal static class CardEffects
{
    /// <summary>Whether any of the card's effect parts is a <typeparamref name="TPart"/>.</summary>
    public static bool Has<TPart>(CardDefinition card)
        where TPart : EffectPart => card.OrderEffectParts().OfType<TPart>().Any();

    /// <summary>The card's first <typeparamref name="TPart"/>, or null when it has none.</summary>
    public static TPart? First<TPart>(CardDefinition card)
        where TPart : EffectPart => card.OrderEffectParts().OfType<TPart>().FirstOrDefault();

    /// <summary>Whether a targeted step aims a <typeparamref name="TAction"/> at the units a <typeparamref name="TSelector"/> chooses.</summary>
    public static bool Aims<TSelector, TAction>(CardDefinition card)
        where TSelector : TargetSelector
        where TAction : UnitAction => FirstAimed<TSelector, TAction>(card) is not null;

    /// <summary>
    /// The first <typeparamref name="TAction"/> a targeted step aims with a <typeparamref name="TSelector"/>, with
    /// that selector; null when no step does.
    /// </summary>
    public static (TSelector Selector, TAction Action)? FirstAimed<TSelector, TAction>(CardDefinition card)
        where TSelector : TargetSelector
        where TAction : UnitAction =>
        card.OrderEffectParts()
            .OfType<TargetedStep>()
            .Where(step => step.Targets is TSelector)
            .SelectMany(step => step.Actions.OfType<TAction>().Select(action => ((TSelector)step.Targets, action)))
            .Select(static aimed => ((TSelector Selector, TAction Action)?)aimed)
            .FirstOrDefault();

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
        card.OrderEffectParts().OfType<PolarityStep>().Any(step => step.Solar is TargetedStep { Targets: TSelector });

    /// <summary>
    /// The base damage and damage per star of a hit that grows with the stars spent, or null when the card has none.
    /// </summary>
    public static (int Base, int PerStar)? DamagePerStar(CardDefinition card) =>
        card.OrderEffectParts()
            .OfType<DamageAction>()
            .Select(action => action.Amount)
            .OfType<PlusPerStarAmount>()
            .Where(amount => amount.Base is FluxScaledAmount)
            .Select(amount => ((int Base, int PerStar)?)(((FluxScaledAmount)amount.Base).Base, amount.BonusPerStar))
            .FirstOrDefault();

    /// <summary>The energy the card's steps grant.</summary>
    public static int EnergyGranted(CardDefinition card) => card.OrderEffectParts().OfType<GrantEnergyStep>().Sum(step => step.Energy);

    /// <summary>The radius of the card's first area selector, or 1 when it has none.</summary>
    public static int AreaRadius(CardDefinition card) =>
        card.OrderEffectParts().OfType<WithinRadiusSelector>().Select(selector => selector.Radius).DefaultIfEmpty(1).First();

    /// <summary>Whether the card picks enemies in an area.</summary>
    public static bool HitsEnemyArea(CardDefinition card) =>
        card.OrderEffectParts().OfType<WithinRadiusSelector>().Any(selector => selector.Side == TargetSide.Enemies);

    private static bool RefundsKillOnTarget(CardDefinition card) =>
        card.OrderEffectParts().OfType<TargetedStep>().Any(step =>
            step.Targets is PrimaryTargetSelector &&
            step.Actions.OfType<DamageAction>().Any() &&
            step.Riders.OfType<RewardOnKillRider>().Any());
}
