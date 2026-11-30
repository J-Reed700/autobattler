using System.Globalization;
using AstralBreach.Application.Commands;
using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Tests.Presentation;

public sealed class BattleCommandErrorTextTests
{
    private static readonly PlayCardCommand PlayOnHex = new(new CardInstanceId(12), new HexCoord(2, 1));
    private static readonly CardCostSnapshot Cost = new(new EnergyCostSnapshot(EffectiveCost: 3, IsXCost: false, XBonus: 0), StarCost: 2, HasEnoughEnergy: false, HasEnoughStars: false);

    // 1.56 Energy reads 1.5: the player is shown Energy floored to tenths, not rounded up.
    private static readonly PlayerResourcesSnapshot Resources = new(
        Energy: 1.56,
        WholeEnergy: 1,
        MaxEnergy: 5,
        BankedEnergy: 0,
        PreserveUnspentEnergy: false,
        Stars: 1,
        Conduit: 0);

    // Rejections the screen never shows have no text.
    private static readonly IReadOnlyList<BattleCommandError> NeverShown =
        [BattleCommandError.None, BattleCommandError.ClashPulseNotAllowed, BattleCommandError.NegativeTickCount];

    [Theory]
    [InlineData(BattleCommandError.BattleEnded, "Battle has already ended.")]
    [InlineData(BattleCommandError.CardsOnlyInCommandPhase, "Cards can only be played during Command Phase in Tactical Clash mode.")]
    [InlineData(BattleCommandError.CardNotInHand, "Card Card#12 is not in hand.")]
    [InlineData(BattleCommandError.XCostNeedsEnergy, "X-Cost card requires at least 1 Energy.")]
    [InlineData(BattleCommandError.NotEnoughEnergy, "Not enough Energy (need 3, have 1.5).")]
    [InlineData(BattleCommandError.NotEnoughStars, "Not enough Stars (need 2, have 1).")]
    [InlineData(BattleCommandError.InsufficientEnergyOrStars, "Insufficient Energy or Stars.")]
    [InlineData(BattleCommandError.CommanderHpTooLow, "Commander HP too low to pay self-damage cost.")]
    [InlineData(BattleCommandError.UnitCardNeedsTargetHex, "Unit card requires a target hex and unit definition.")]
    [InlineData(BattleCommandError.HexHeldByOtherUnit, "Target hex is occupied by a non-matching unit.")]
    [InlineData(BattleCommandError.HexOutsideDeployZone, "Hex (2,1) is outside your valid deployment zone.")]
    [InlineData(BattleCommandError.UnitDeployFailed, "Failed to deploy unit on hex.")]
    [InlineData(BattleCommandError.BannerNeedsTargetHex, "Banner card requires an open target hex.")]
    [InlineData(BattleCommandError.HexNotOpenDeployHex, "Hex (2,1) is not a valid open deployment hex.")]
    [InlineData(BattleCommandError.BannerDeployFailed, "Failed to deploy banner.")]
    [InlineData(BattleCommandError.AugmentNeedsTarget, "Augment card requires a target allied unit.")]
    [InlineData(BattleCommandError.AugmentNeedsLivingAlly, "Augment must target a living allied unit.")]
    [InlineData(BattleCommandError.AugmentAttachFailed, "Failed to attach augment.")]
    [InlineData(BattleCommandError.OrderNeedsLivingAlly, "Order requires a living allied unit target.")]
    [InlineData(BattleCommandError.CannotSacrificeCommander, "Cannot sacrifice your Commander.")]
    [InlineData(BattleCommandError.OrderNeedsLivingEnemy, "Order requires a living enemy unit target.")]
    [InlineData(BattleCommandError.OrderNeedsLivingUnit, "Order requires a living unit target.")]
    [InlineData(BattleCommandError.OrderNeedsBoardHex, "Order requires a valid hex on the board.")]
    [InlineData(BattleCommandError.OrderNeedsOpenHexForCommander, "Order requires an open hex to blink the Commander.")]
    public void WordsEachCardPlayRejection(BattleCommandError error, string expected)
    {
        // The mapper formats Energy in the player's culture; pin one so the expected decimal point holds.
        CultureInfo playerCulture = CultureInfo.CurrentCulture;
        CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
        try
        {
            Assert.Equal(expected, BattleCommandErrorText.ForCardPlay(error, PlayOnHex, Cost, Resources));
        }
        finally
        {
            CultureInfo.CurrentCulture = playerCulture;
        }
    }

    [Fact]
    public void WordsARejectedCommanderStep() =>
        Assert.Equal(
            "Commander cannot step to that hex (must be Command Phase, adjacent open hex, unused step).",
            BattleCommandErrorText.ForCommanderStep(BattleCommandError.CommanderStepNotAllowed));

    [Fact]
    public void WordsARejectedReposition() =>
        Assert.Equal(
            "Unit can only be moved to an open deploy hex or swapped with another unit placed this round.",
            BattleCommandErrorText.ForReposition(BattleCommandError.RepositionNotAllowed));

    [Theory]
    [InlineData(BattleCommandError.HexOutsideDeployZone)]
    [InlineData(BattleCommandError.HexNotOpenDeployHex)]
    public void ATargetHexRejectionOfAPlayWithoutATargetThrows(BattleCommandError error) =>
        Assert.Throws<ArgumentException>(() =>
            BattleCommandErrorText.ForCardPlay(error, PlayOnHex with { TargetHex = null }, Cost, Resources));

    [Theory]
    [InlineData(BattleCommandError.None)]
    [InlineData(BattleCommandError.CommanderStepNotAllowed)]
    [InlineData(BattleCommandError.ClashPulseNotAllowed)]
    public void ACardPlayCannotBeWordedWithAnotherCommandsReason(BattleCommandError error) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => BattleCommandErrorText.ForCardPlay(error, PlayOnHex, Cost, Resources));

    [Fact]
    public void BoardCommandsCannotBeWordedWithAnotherCommandsReason()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => BattleCommandErrorText.ForCommanderStep(BattleCommandError.RepositionNotAllowed));
        Assert.Throws<ArgumentOutOfRangeException>(() => BattleCommandErrorText.ForReposition(BattleCommandError.CommanderStepNotAllowed));
    }

    [Fact]
    public void EveryShownRejectionIsWordedForExactlyOneCommand()
    {
        foreach (BattleCommandError error in Enum.GetValues<BattleCommandError>().Except(NeverShown))
        {
            int worded = Worded(() => BattleCommandErrorText.ForCardPlay(error, PlayOnHex, Cost, Resources))
                + Worded(() => BattleCommandErrorText.ForCommanderStep(error))
                + Worded(() => BattleCommandErrorText.ForReposition(error));
            Assert.True(worded == 1, $"{error} is worded for {worded} commands.");
        }
    }

    private static int Worded(Func<string> word)
    {
        try
        {
            _ = word();
            return 1;
        }
        catch (ArgumentOutOfRangeException)
        {
            return 0;
        }
    }
}
