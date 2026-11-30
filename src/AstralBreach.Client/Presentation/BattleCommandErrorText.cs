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
    /// Why <paramref name="command"/> was rejected. <paramref name="cost"/> is the played card's cost as the hand
    /// shows it, and <paramref name="resources"/> what the player holds after the rejection: the Energy and Star
    /// checks reject a play before anything is spent.
    /// </summary>
    public static string ForCardPlay(
        BattleCommandError error,
        PlayCardCommand command,
        CardCostSnapshot cost,
        PlayerResourcesSnapshot resources) => error switch
    {
        BattleCommandError.BattleEnded => "Battle has already ended.",
        BattleCommandError.CardsOnlyInCommandPhase => "Cards can only be played during Command Phase in Tactical Clash mode.",
        BattleCommandError.CardNotInHand => $"Card {command.CardId} is not in hand.",
        BattleCommandError.XCostNeedsEnergy => "X-Cost card requires at least 1 Energy.",
        BattleCommandError.NotEnoughEnergy => $"Not enough Energy (need {cost.Energy.EffectiveCost}, have {resources.ShownEnergy:F1}).",
        BattleCommandError.NotEnoughStars => $"Not enough Stars (need {cost.StarCost}, have {resources.Stars}).",
        BattleCommandError.InsufficientEnergyOrStars => "Insufficient Energy or Stars.",
        BattleCommandError.CommanderHpTooLow => "Commander HP too low to pay self-damage cost.",
        _ => PlacementText(error, command),
    };

    /// <summary>Why a <see cref="MoveCommanderCommand"/> was rejected.</summary>
    public static string ForCommanderStep(BattleCommandError error) => error switch
    {
        BattleCommandError.CommanderStepNotAllowed =>
            "Commander cannot step to that hex (must be Command Phase, adjacent open hex, unused step).",
        _ => throw Unworded(error, "a Commander step"),
    };

    /// <summary>Why a <see cref="RepositionUnitCommand"/> was rejected.</summary>
    public static string ForReposition(BattleCommandError error) => error switch
    {
        BattleCommandError.RepositionNotAllowed =>
            "Unit can only be moved to an open deploy hex or swapped with another unit placed this round.",
        _ => throw Unworded(error, "a unit reposition"),
    };

    private static string PlacementText(BattleCommandError error, PlayCardCommand command) => error switch
    {
        BattleCommandError.UnitCardNeedsTargetHex => "Unit card requires a target hex and unit definition.",
        BattleCommandError.HexHeldByOtherUnit => "Target hex is occupied by a non-matching unit.",
        BattleCommandError.HexOutsideDeployZone => $"Hex {TargetOf(command)} is outside your valid deployment zone.",
        BattleCommandError.UnitDeployFailed => "Failed to deploy unit on hex.",
        BattleCommandError.BannerNeedsTargetHex => "Banner card requires an open target hex.",
        BattleCommandError.HexNotOpenDeployHex => $"Hex {TargetOf(command)} is not a valid open deployment hex.",
        BattleCommandError.BannerDeployFailed => "Failed to deploy banner.",
        BattleCommandError.AugmentNeedsTarget => "Augment card requires a target allied unit.",
        BattleCommandError.AugmentNeedsLivingAlly => "Augment must target a living allied unit.",
        BattleCommandError.AugmentAttachFailed => "Failed to attach augment.",
        _ => OrderTargetText(error),
    };

    private static string OrderTargetText(BattleCommandError error) => error switch
    {
        BattleCommandError.OrderNeedsLivingAlly => "Order requires a living allied unit target.",
        BattleCommandError.CannotSacrificeCommander => "Cannot sacrifice your Commander.",
        BattleCommandError.OrderNeedsLivingEnemy => "Order requires a living enemy unit target.",
        BattleCommandError.OrderNeedsLivingUnit => "Order requires a living unit target.",
        BattleCommandError.OrderNeedsBoardHex => "Order requires a valid hex on the board.",
        BattleCommandError.OrderNeedsOpenHexForCommander => "Order requires an open hex to blink the Commander.",
        _ => throw Unworded(error, "a card play"),
    };

    private static HexCoord TargetOf(PlayCardCommand command) =>
        command.TargetHex ?? throw new ArgumentException($"{command.CardId} was rejected for its target hex, but the play named none.", nameof(command));

    private static ArgumentOutOfRangeException Unworded(BattleCommandError error, string command) =>
        new(nameof(error), error, $"The battle screen has no text for {command} rejected with {error}.");
}
