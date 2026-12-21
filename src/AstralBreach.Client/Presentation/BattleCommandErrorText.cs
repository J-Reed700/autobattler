using AstralBreach.Application.Commands;
using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Presentation;

/// <summary>
/// Words the battle's rejections the way the battle screen toasts them. Each command words only the reasons it can
/// be rejected for; any other reason throws rather than showing the player a vague message.
/// </summary>
public static class BattleCommandErrorText
{
    /// <summary>
    /// Why the play of <paramref name="card"/> on <paramref name="targetHex"/> was rejected. <paramref name="cost"/> is the played card's cost as the hand
    /// shows it, and <paramref name="resources"/> what the player holds after the rejection: the Energy and Ember
    /// checks reject a play before anything is spent.
    /// </summary>
    public static string ForCardPlay(
        BattleCommandError error,
        CardInstanceId card,
        HexCoord? targetHex,
        CardCostSnapshot cost,
        PlayerResourcesSnapshot resources) => error switch
    {
        BattleCommandError.BattleEnded => "Battle has already ended.",
        BattleCommandError.CardsOnlyInCommandPhase => "Only playable during Command Phase.",
        BattleCommandError.CardNotInHand => $"Card {card} is not in hand.",
        BattleCommandError.XCostNeedsEnergy => "X-Cost card needs at least 1 Energy.",
        BattleCommandError.NotEnoughEnergy => $"Not enough Energy (need {cost.Energy.EffectiveCost}, have {resources.ShownEnergy:F1}).",
        BattleCommandError.NotEnoughStars => $"Not enough Ember (need {cost.StarCost}, have {resources.Stars}).",
        BattleCommandError.CommanderHpTooLow => "Not enough Commander HP.",
        _ => PlacementText(error, card, targetHex),
    };

    /// <summary>Why a <see cref="MoveCommanderCommand"/> was rejected.</summary>
    public static string ForCommanderStep(BattleCommandError error) => error switch
    {
        BattleCommandError.CommanderStepNotAllowed =>
            "Can only step to an adjacent open hex once per Command Phase.",
        _ => throw Unworded(error, "a Commander step"),
    };

    /// <summary>Why a <see cref="RepositionUnitCommand"/> was rejected.</summary>
    public static string ForReposition(BattleCommandError error) => error switch
    {
        BattleCommandError.RepositionNotAllowed =>
            "Move to an open deploy hex, or swap with a unit placed this phase.",
        _ => throw Unworded(error, "a unit reposition"),
    };

    private static string PlacementText(BattleCommandError error, CardInstanceId card, HexCoord? targetHex) => error switch
    {
        BattleCommandError.UnitCardNeedsTargetHex => "Pick a target hex to deploy this unit.",
        BattleCommandError.HexHeldByOtherUnit => "Hex is occupied by a different unit.",
        BattleCommandError.HexOutsideDeployZone => $"Hex {TargetOf(card, targetHex)} is outside your deploy zone.",
        BattleCommandError.BannerNeedsTargetHex => "Pick an open hex for this Banner.",
        BattleCommandError.HexNotOpenDeployHex => $"Hex {TargetOf(card, targetHex)} is not an open deploy hex.",
        BattleCommandError.AugmentNeedsTarget => "Pick an allied unit to attach this Augment.",
        BattleCommandError.AugmentNeedsLivingAlly => "Must target a living allied unit.",
        _ => OrderTargetText(error),
    };

    private static string OrderTargetText(BattleCommandError error) => error switch
    {
        BattleCommandError.OrderNeedsLivingAlly => "Must target a living ally.",
        BattleCommandError.CannotSacrificeCommander => "Cannot sacrifice your Commander.",
        BattleCommandError.OrderNeedsLivingEnemy => "Must target a living enemy.",
        BattleCommandError.OrderNeedsLivingUnit => "Must target a living unit.",
        BattleCommandError.OrderNeedsBoardHex => "Must target a hex on the board.",
        BattleCommandError.OrderNeedsOpenHexForCommander => "Must target an open hex for your Commander.",
        _ => throw Unworded(error, "a card play"),
    };

    private static HexCoord TargetOf(CardInstanceId card, HexCoord? targetHex) =>
        targetHex ?? throw new ArgumentException($"{card} was rejected for its target hex, but the play named none.", nameof(targetHex));

    private static ArgumentOutOfRangeException Unworded(BattleCommandError error, string command) =>
        new(nameof(error), error, $"The battle screen has no text for {command} rejected with {error}.");
}
