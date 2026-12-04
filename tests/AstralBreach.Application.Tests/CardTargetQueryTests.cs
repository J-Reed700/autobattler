using AstralBreach.Application.Commands;
using AstralBreach.Application.Services;
using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using AstralBreach.TestSupport;

namespace AstralBreach.Application.Tests;

/// <summary>
/// The session's card-target query, which the board lights a selected card's targets by. It must answer exactly what
/// playing the card does, so a card of every type and target rule is judged and then played at each hex of the board,
/// each in a fresh battle with an ally deployed and the encounter's enemies on the field. No content card is an order
/// for any unit or a unit card for a unit the enemy fields, so one of each is made from content.
/// </summary>
public sealed class CardTargetQueryTests
{
    private const string Commander = "the commander";
    private const string Ally = "an ally";
    private const string Enemy = "an enemy";
    private const string OpenDeployHex = "an open deploy hex";
    private const string OpenEnemyHex = "an open hex in the enemy zone";
    private const string OffBoard = "a hex off the board";

    private const string AnyUnitOrderId = "card_test_any_unit_order";
    private const string EnemyUnitCardId = "card_test_enemy_unit";

    private static readonly CardDefId BoneDroneId = new("card_bone_drone");
    private static readonly HexCoord AllyHex = HexCoord.FromOffset(1, 1);

    private readonly SyntheticContentCatalog _catalog = CatalogWithTestCards();

    [Theory]
    [InlineData("card_bone_drone")]
    [InlineData("card_flux_battery")]
    [InlineData("card_hardlight_pylon")]
    [InlineData("card_hardlight_link")]
    [InlineData("card_ritual_sacrifice")]
    [InlineData("card_emergency_repair")]
    [InlineData("card_stasis_bolt")]
    [InlineData(AnyUnitOrderId)]
    [InlineData("card_aegis_dome")]
    [InlineData("card_overclocked_relay")]
    [InlineData("card_phase_step")]
    public void JudgeCardTargetAnswersWhatPlayingTheCardDoesAtEveryHex(string cardId)
    {
        int allowed = 0;
        foreach (HexCoord hex in BattleFactory.Board.Hexes)
        {
            BattleSession session = BattleWithAnAlly(cardId);
            CardSnapshot card = InHand(session, cardId);

            CardTargetSnapshot target = session.JudgeCardTarget(card.Profile.Targeting, hex);
            CommandResult play = session.Execute(new PlayCardCommand(card.InstanceId, hex));

            Assert.Equal(play.Error, target.Refusal);
            Assert.Equal(play.WasPromotion, target.Promotes);
            allowed += target.IsAllowed ? 1 : 0;
        }

        Assert.InRange(allowed, 1, BattleFactory.Board.Hexes.Count);
    }

    [Theory]
    [InlineData("card_bone_drone", Commander, BattleCommandError.HexHeldByOtherUnit)]
    [InlineData("card_bone_drone", Enemy, BattleCommandError.HexHeldByOtherUnit)]
    [InlineData("card_bone_drone", OpenDeployHex, BattleCommandError.None)]
    [InlineData("card_bone_drone", OpenEnemyHex, BattleCommandError.HexOutsideDeployZone)]
    [InlineData("card_flux_battery", Ally, BattleCommandError.HexHeldByOtherUnit)]
    [InlineData("card_hardlight_pylon", OpenDeployHex, BattleCommandError.None)]
    [InlineData("card_hardlight_pylon", Ally, BattleCommandError.HexNotOpenDeployHex)]
    [InlineData("card_hardlight_pylon", OpenEnemyHex, BattleCommandError.HexNotOpenDeployHex)]
    [InlineData("card_hardlight_link", Commander, BattleCommandError.None)]
    [InlineData("card_hardlight_link", Ally, BattleCommandError.None)]
    [InlineData("card_hardlight_link", Enemy, BattleCommandError.AugmentNeedsLivingAlly)]
    [InlineData("card_hardlight_link", OpenDeployHex, BattleCommandError.AugmentNeedsLivingAlly)]
    [InlineData("card_ritual_sacrifice", Commander, BattleCommandError.CannotSacrificeCommander)]
    [InlineData("card_ritual_sacrifice", Ally, BattleCommandError.None)]
    [InlineData("card_ritual_sacrifice", Enemy, BattleCommandError.OrderNeedsLivingAlly)]
    [InlineData("card_emergency_repair", Commander, BattleCommandError.None)]
    [InlineData("card_emergency_repair", Ally, BattleCommandError.None)]
    [InlineData("card_emergency_repair", OpenDeployHex, BattleCommandError.OrderNeedsLivingAlly)]
    [InlineData("card_stasis_bolt", Enemy, BattleCommandError.None)]
    [InlineData("card_stasis_bolt", Ally, BattleCommandError.OrderNeedsLivingEnemy)]
    [InlineData("card_stasis_bolt", OpenEnemyHex, BattleCommandError.OrderNeedsLivingEnemy)]
    [InlineData(AnyUnitOrderId, Enemy, BattleCommandError.None)]
    [InlineData(AnyUnitOrderId, Commander, BattleCommandError.None)]
    [InlineData(AnyUnitOrderId, OpenDeployHex, BattleCommandError.OrderNeedsLivingUnit)]
    [InlineData("card_aegis_dome", Enemy, BattleCommandError.None)]
    [InlineData("card_aegis_dome", OpenEnemyHex, BattleCommandError.None)]
    [InlineData("card_aegis_dome", OffBoard, BattleCommandError.OrderNeedsBoardHex)]
    [InlineData("card_overclocked_relay", Commander, BattleCommandError.None)]
    [InlineData("card_overclocked_relay", OpenEnemyHex, BattleCommandError.None)]
    [InlineData("card_phase_step", OpenDeployHex, BattleCommandError.None)]
    [InlineData("card_phase_step", OpenEnemyHex, BattleCommandError.None)]
    [InlineData("card_phase_step", Commander, BattleCommandError.OrderNeedsOpenHexForCommander)]
    [InlineData("card_phase_step", Enemy, BattleCommandError.OrderNeedsOpenHexForCommander)]
    [InlineData("card_phase_step", OffBoard, BattleCommandError.OrderNeedsOpenHexForCommander)]
    public void EachRuleAllowsOnlyTheTargetsItNames(string cardId, string spot, BattleCommandError refusal)
    {
        BattleSession session = BattleWithAnAlly(cardId);
        CardSnapshot card = InHand(session, cardId);

        CardTargetSnapshot target = session.JudgeCardTarget(card.Profile.Targeting, SpotIn(session, spot));

        Assert.Equal(refusal, target.Refusal);
        Assert.False(target.Promotes);
    }

    [Fact]
    public void AUnitCardOverALivingCopyOfItsUnitPromotesIt()
    {
        BattleSession session = BattleWithAnAlly(BoneDroneId.Value);

        CardTargetSnapshot target = session.JudgeCardTarget(InHand(session, BoneDroneId.Value).Profile.Targeting, AllyHex);

        Assert.Equal(CardTargetSnapshot.Allowed(promotes: true), target);
    }

    [Fact]
    public void AUnitCardOverAnEnemyOfItsUnitIsRefusedRatherThanPromotingIt()
    {
        BattleSession session = BattleWithAnAlly(EnemyUnitCardId);
        CardSnapshot card = InHand(session, EnemyUnitCardId);
        HexCoord enemy = session.GetSnapshot().Battlefield.Units
            .First(u => u.Faction == Faction.Enemy && u.Profile.DefId == card.Profile.Targeting.DeployUnitDefId).Position;

        Assert.Equal(CardTargetSnapshot.Refused(BattleCommandError.HexHeldByOtherUnit), session.JudgeCardTarget(card.Profile.Targeting, enemy));
        Assert.Equal(BattleCommandError.HexHeldByOtherUnit, session.Execute(new PlayCardCommand(card.InstanceId, enemy)).Error);
    }

    [Theory]
    [InlineData("card_ritual_sacrifice")]
    [InlineData("card_recycle_protocol")]
    public void ACardThatSacrificesItsTargetMayNotBeAimedAtTheCommander(string cardId)
    {
        BattleSession session = BattleWithAnAlly(cardId);
        CardSnapshot card = InHand(session, cardId);
        HexCoord commander = SpotIn(session, Commander);

        Assert.True(card.Profile.Targeting.SacrificesTarget);
        Assert.Equal(CardTargetRule.AnyAlly, card.Profile.TargetRule);
        Assert.False(session.JudgeCardTarget(card.Profile.Targeting, commander).IsAllowed);
        Assert.True(session.JudgeCardTarget(card.Profile.Targeting, AllyHex).IsAllowed);
        Assert.Equal(BattleCommandError.CannotSacrificeCommander, session.Execute(new PlayCardCommand(card.InstanceId, commander)).Error);
    }

    [Fact]
    public void JudgingTargetsChangesNothing()
    {
        BattleSession session = BattleWithAnAlly("card_ritual_sacrifice");
        CardTargeting card = InHand(session, "card_ritual_sacrifice").Profile.Targeting;
        session.DrainVisualEvents();
        ulong before = session.ComputeStateHash();

        foreach (HexCoord hex in BattleFactory.Board.Hexes)
        {
            session.JudgeCardTarget(card, hex);
        }

        Assert.Equal(before, session.ComputeStateHash());
        Assert.Empty(session.DrainVisualEvents());
    }

    /// <summary>
    /// The content, with an order for any unit made from an enemy order, and a bone drone card that deploys the unit
    /// the encounter's first enemy is.
    /// </summary>
    private static SyntheticContentCatalog CatalogWithTestCards()
    {
        SyntheticContentCatalog catalog = SyntheticContentCatalog.CopyOf(ShippedContent.Catalog);
        CardDefinition enemyOrder = catalog.Cards[new CardDefId("card_stasis_bolt")];
        catalog.Put(enemyOrder with { Id = new CardDefId(AnyUnitOrderId), Play = enemyOrder.Play with { TargetRule = CardTargetRule.AnyUnit } });
        UnitDefId enemyUnit = catalog.Encounters[TestHelpers.SkirmishEncounterId].Spawns[0].UnitDefId;
        CardDefinition boneDrone = catalog.Cards[BoneDroneId];
        catalog.Put(boneDrone with { Id = new CardDefId(EnemyUnitCardId), Play = boneDrone.Play with { DeployUnitDefId = enemyUnit } });
        return catalog;
    }

    /// <summary>A fresh battle with the hand holding cards of <paramref name="cardId"/>, and a bone drone deployed on <see cref="AllyHex"/>.</summary>
    private BattleSession BattleWithAnAlly(string cardId)
    {
        CardDefId[] deck = [BoneDroneId, BoneDroneId, .. Enumerable.Repeat(new CardDefId(cardId), 4)];
        BattleSession session = new BattleFactory(_catalog).CreateBattle(
            TestHelpers.VaelisSetup(TestHelpers.SkirmishEncounterId).WithDeck(deck) with { Seed = 101UL });
        CommandResult deploy = session.Execute(new PlayCardCommand(InHand(session, BoneDroneId.Value).InstanceId, AllyHex));
        Assert.True(deploy.Succeeded, $"The ally's deploy failed with {deploy.Error}.");
        return session;
    }

    private static CardSnapshot InHand(BattleSession session, string cardId) =>
        session.GetSnapshot().Deck.Hand.First(c => c.DefId.Value == cardId);

    private static HexCoord SpotIn(BattleSession session, string spot)
    {
        BattlefieldSnapshot field = session.GetSnapshot().Battlefield;
        return spot switch
        {
            Commander => field.Units.Single(u => u.Faction == Faction.Player && u.Profile.UnitClass == UnitClass.Commander).Position,
            Ally => AllyHex,
            Enemy => field.Units.First(u => u.Faction == Faction.Enemy).Position,
            OpenDeployHex => session.Board.Hexes.First(session.IsValidPlayerDeployHex),
            OpenEnemyHex => session.Board.Hexes.First(h => session.Board.IsInStartingZone(Faction.Enemy, h) && field.UnitAt(h) is null),
            OffBoard => HexCoord.FromOffset(40, 40),
            _ => throw new ArgumentOutOfRangeException(nameof(spot), spot, "The test names no such spot."),
        };
    }
}
