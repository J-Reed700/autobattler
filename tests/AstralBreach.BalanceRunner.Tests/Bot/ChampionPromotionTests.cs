using System.Collections.Immutable;
using AstralBreach.Application.Snapshots;
using AstralBreach.BalanceRunner.Bot;
using AstralBreach.BalanceRunner.Bot.Orders;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Content.Effects.Actions;
using AstralBreach.Domain.Primitives;
using AstralBreach.TestSupport;

namespace AstralBreach.BalanceRunner.Tests.Bot;

// In every case the unit the bot should pick stands on the cheaper card, so the rank, not the card cost, picks it.
public sealed class ChampionPromotionTests
{
    private const string AnyCard = "card_gravity_hook";

    private static readonly CardDefinition Promote = ShippedContent.Catalog.Cards.Values.First(card => CardEffects.Has<PromoteAction>(card));

    private static readonly UnitBaseStats BaseStats = new(ShippedContent.Catalog);

    private static readonly ImmutableArray<UnitDefId> DefsByCost =
    [
        .. ShippedContent.Catalog.Cards.Values
            .Where(card => card.Play.CardType == CardType.Unit && card.Play.DeployUnitDefId is not null)
            .Select(card => card.Play.DeployUnitDefId!.Value)
            .Distinct()
            .OrderBy(BaseStats.CardEnergyCost)
    ];

    private static readonly UnitDefId Cheap = DefsByCost[0];

    private static readonly UnitDefId Dear = DefsByCost[^1];

    [Theory]
    [InlineData(1, UnitClass.Champion, 2, UnitClass.Champion)]
    [InlineData(1, UnitClass.Champion, 1, UnitClass.Commander)]
    [InlineData(1, UnitClass.Commander, 2, UnitClass.Champion)]
    [InlineData(1, UnitClass.Commander, 1, UnitClass.Swarm)]
    [InlineData(2, UnitClass.Champion, 1, UnitClass.Swarm)]
    [InlineData(1, UnitClass.Swarm, 3, UnitClass.Champion)]
    [InlineData(1, UnitClass.Swarm, 2, UnitClass.Swarm)]
    [InlineData(1, UnitClass.Swarm, 4, UnitClass.Champion)]
    public void ARankOutweighsTheCardCostOfAnotherRank(int tier, UnitClass unitClass, int otherTier, UnitClass otherClass)
    {
        StagedBattle battle = StagedBattle.With(AnyCard);
        BoardView view = ViewOf(battle, commanderTier: 3, (tier, unitClass, Cheap), (otherTier, otherClass, Dear));

        TargetChoice choice = new ChampionPromotion(BaseStats).Choose(new OrderPlay(CardIn(battle), Promote, view));

        Assert.Equal(TargetChoice.At(PositionOf(1)), choice);
    }

    [Fact]
    public void OfEqualRankTheDearerCardIsPromotedFirst()
    {
        StagedBattle battle = StagedBattle.With(AnyCard);
        BoardView view = ViewOf(battle, commanderTier: 3, (1, UnitClass.Swarm, Cheap), (1, UnitClass.Swarm, Dear));

        TargetChoice choice = new ChampionPromotion(BaseStats).Choose(new OrderPlay(CardIn(battle), Promote, view));

        Assert.Equal(TargetChoice.At(PositionOf(2)), choice);
    }

    [Fact]
    public void WhenOnlyTheCommanderAndABannerStandTheCommanderIsPromoted()
    {
        StagedBattle battle = StagedBattle.With(AnyCard);
        BoardView view = ViewOf(battle, commanderTier: 1, (1, UnitClass.Banner, Dear));

        Assert.Equal(TargetChoice.At(view.Commander.Position), new ChampionPromotion(BaseStats).Choose(new OrderPlay(CardIn(battle), Promote, view)));
    }

    [Fact]
    public void ATier1SwarmOutranksAnApexCommander()
    {
        StagedBattle battle = StagedBattle.With(AnyCard);
        BoardView view = ViewOf(battle, commanderTier: 3, (1, UnitClass.Swarm, Cheap));

        Assert.Equal(TargetChoice.At(PositionOf(1)), new ChampionPromotion(BaseStats).Choose(new OrderPlay(CardIn(battle), Promote, view)));
    }

    // The order's card in hand does not matter to the rule, so any card of the opening hand stands in.
    private static CardSnapshot CardIn(StagedBattle battle) => battle.InHand(AnyCard);

    private static HexCoord PositionOf(int index) => HexCoord.FromOffset(index, 0);

    // The commander (at the given tier) plus the units given, the first at index 1 of the row and so on, each with the
    // tier, class and unit definition it is given; the unit given first is the one the tests expect when it is picked "first".
    private static BoardView ViewOf(StagedBattle battle, int commanderTier, params (int Tier, UnitClass Class, UnitDefId Def)[] units)
    {
        BattleSnapshot snapshot = battle.Session.GetSnapshot();
        UnitSnapshot baseCommander = snapshot.CommanderUnit ?? throw new InvalidOperationException("The battle has no commander unit.");
        UnitSnapshot commander = baseCommander with { Loadout = baseCommander.Loadout with { Tier = commanderTier } };
        IEnumerable<UnitSnapshot> made = units.Select((unit, i) => commander with
        {
            Id = new UnitId(1000 + i),
            Position = PositionOf(i + 1),
            Profile = commander.Profile with { DefId = unit.Def, UnitClass = unit.Class },
            Loadout = commander.Loadout with { Tier = unit.Tier },
        });
        BattleSnapshot edited = snapshot with { Battlefield = snapshot.Battlefield with { Units = [commander, .. made] } };
        return new BoardView(edited, battle.Session.Board);
    }
}
