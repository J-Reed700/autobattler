using System.Globalization;
using AstralBreach.Application.Commands;
using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Tests.Presentation;

public sealed class BattleCommandErrorTextTests
{
    private static readonly PlayCardCommand PlayOnHex = new(new CardInstanceId(12), new HexCoord(2, 1));
    private static readonly CardCostSnapshot Cost = new(new EnergyCostSnapshot(EffectiveCost: 3, IsXCost: false, XBonus: 0), StarCost: 2, HasEnoughEnergy: false, HasEnoughStars: false, CanPayHealthCost: true);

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
    [InlineData(BattleCommandError.CardsOnlyInCommandPhase, "Only playable during Command Phase.")]
    [InlineData(BattleCommandError.CardNotInHand, "Card Card#12 is not in hand.")]
    [InlineData(BattleCommandError.XCostNeedsEnergy, "X-Cost card needs at least 1 Energy.")]
    [InlineData(BattleCommandError.NotEnoughEnergy, "Not enough Energy (need 3, have 1.5).")]
    [InlineData(BattleCommandError.NotEnoughStars, "Not enough Ember (need 2, have 1).")]
    [InlineData(BattleCommandError.CommanderHpTooLow, "Not enough Commander HP.")]
    [InlineData(BattleCommandError.UnitCardNeedsTargetHex, "Pick a target hex to deploy this unit.")]
    [InlineData(BattleCommandError.HexHeldByOtherUnit, "Hex is occupied by a different unit.")]
    [InlineData(BattleCommandError.HexOutsideDeployZone, "Hex (2,1) is outside your deploy zone.")]
    [InlineData(BattleCommandError.BannerNeedsTargetHex, "Pick an open hex for this Banner.")]
    [InlineData(BattleCommandError.HexNotOpenDeployHex, "Hex (2,1) is not an open deploy hex.")]
    [InlineData(BattleCommandError.AugmentNeedsTarget, "Pick an allied unit to attach this Augment.")]
    [InlineData(BattleCommandError.AugmentNeedsLivingAlly, "Must target a living allied unit.")]
    [InlineData(BattleCommandError.OrderNeedsLivingAlly, "Must target a living ally.")]
    [InlineData(BattleCommandError.CannotSacrificeCommander, "Cannot sacrifice your Commander.")]
    [InlineData(BattleCommandError.OrderNeedsLivingEnemy, "Must target a living enemy.")]
    [InlineData(BattleCommandError.OrderNeedsLivingUnit, "Must target a living unit.")]
    [InlineData(BattleCommandError.OrderNeedsBoardHex, "Must target a hex on the board.")]
    [InlineData(BattleCommandError.OrderNeedsOpenHexForCommander, "Must target an open hex for your Commander.")]
    public void WordsEachCardPlayRejection(BattleCommandError error, string expected)
    {
        // The mapper formats Energy in the player's culture; pin one so the expected decimal point holds.
        CultureInfo playerCulture = CultureInfo.CurrentCulture;
        CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
        try
        {
            Assert.Equal(expected, BattleCommandErrorText.ForCardPlay(error, PlayOnHex.CardId, PlayOnHex.TargetHex, Cost, Resources));
        }
        finally
        {
            CultureInfo.CurrentCulture = playerCulture;
        }
    }

    [Fact]
    public void WordsARejectedCommanderStep() =>
        Assert.Equal(
            "Can only step to an adjacent open hex once per Command Phase.",
            BattleCommandErrorText.ForCommanderStep(BattleCommandError.CommanderStepNotAllowed));

    [Fact]
    public void WordsARejectedReposition() =>
        Assert.Equal(
            "Move to an open deploy hex, or swap with a unit placed this phase.",
            BattleCommandErrorText.ForReposition(BattleCommandError.RepositionNotAllowed));

    [Theory]
    [InlineData(BattleCommandError.HexOutsideDeployZone)]
    [InlineData(BattleCommandError.HexNotOpenDeployHex)]
    public void ATargetHexRejectionOfAPlayWithoutATargetThrows(BattleCommandError error) =>
        Assert.Throws<ArgumentException>(() =>
            BattleCommandErrorText.ForCardPlay(error, PlayOnHex.CardId, targetHex: null, Cost, Resources));

    [Theory]
    [InlineData(BattleCommandError.None)]
    [InlineData(BattleCommandError.CommanderStepNotAllowed)]
    [InlineData(BattleCommandError.ClashPulseNotAllowed)]
    public void ACardPlayCannotBeWordedWithAnotherCommandsReason(BattleCommandError error) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => BattleCommandErrorText.ForCardPlay(error, PlayOnHex.CardId, PlayOnHex.TargetHex, Cost, Resources));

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
            int worded = Worded(() => BattleCommandErrorText.ForCardPlay(error, PlayOnHex.CardId, PlayOnHex.TargetHex, Cost, Resources))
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
