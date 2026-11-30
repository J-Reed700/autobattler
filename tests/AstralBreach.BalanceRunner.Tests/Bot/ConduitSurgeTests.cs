using AstralBreach.BalanceRunner.Bot;
using AstralBreach.BalanceRunner.Bot.Orders;
using AstralBreach.BalanceRunner.Tests.Support;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.BalanceRunner.Tests.Bot;

// The commander (88 health) uses mana; a Spore Skitterer and the Tactician's Guidon banner (104 health) do not.
public sealed class ConduitSurgeTests
{
    private const string Surge = "card_conduit_surge";
    private const string BoneDrone = "card_bone_drone";
    private const string Guidon = "card_neutral_tactician_standard";

    private static readonly CardDefinition Order = ShippedCatalog.Instance.GetCard(new(Surge));

    [Fact]
    public void TheSurgeAimsAtTheAllyWithTheMostManaUsersBesideIt()
    {
        StagedBattle battle = StagedBattle.With(Surge, BoneDrone);

        // Beside the commander: the drone has a mana user next to it, the commander only an ally without mana.
        battle.Deploy(BoneDrone, 1, 3);

        Assert.Equal(TargetChoice.At(HexCoord.FromOffset(1, 3)), Aim(battle));
    }

    [Fact]
    public void BetweenAlliesWithNoManaUserBesideThemAManaUserComesBeforeATougherAlly()
    {
        StagedBattle battle = StagedBattle.With(Surge, Guidon);
        battle.Deploy(Guidon, 2, 0);

        Assert.Equal(TargetChoice.At(battle.View().Commander.Position), Aim(battle));
    }

    private static TargetChoice Aim(StagedBattle battle) =>
        new ConduitSurge().Choose(new OrderPlay(battle.InHand(Surge), Order, battle.View()));
}
