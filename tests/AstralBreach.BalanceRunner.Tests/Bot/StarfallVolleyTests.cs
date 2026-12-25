using AstralBreach.Application.Snapshots;
using AstralBreach.BalanceRunner.Bot;
using AstralBreach.BalanceRunner.Bot.Orders;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Content.Effects;
using AstralBreach.Domain.Content.Effects.Actions;
using AstralBreach.Domain.Content.Effects.Amounts;
using AstralBreach.Domain.Content.Effects.Targeting;
using AstralBreach.Domain.Content.Promotions;
using AstralBreach.Domain.Primitives;
using AstralBreach.TestSupport;

namespace AstralBreach.BalanceRunner.Tests.Bot;

// Starfall Barrage costs two stars; its hit grows with the stars left after paying them. The skirmish has three enemies.
public sealed class StarfallVolleyTests
{
    private const string StarfallBarrage = "card_starfall_barrage";

    private static readonly CardDefinition Barrage = ShippedContent.Catalog.GetCard(new(StarfallBarrage));

    [Theory]
    [InlineData(2, false)]
    [InlineData(3, true)]
    public void SeveralEnemiesAreWorthAVolleyWithStarsToSpare(int stars, bool fires)
    {
        StagedBattle battle = StagedBattle.With(StarfallBarrage);

        Assert.Equal(fires, Volley(battle, battle.View(s => s.WithEmbers(stars))).ShouldPlay);
    }

    [Theory]
    [InlineData(0, true)]
    [InlineData(1, false)]
    public void AVolleyThatKillsEveryEnemyFiresEvenWithoutStarsToSpare(int hpAboveTheHit, bool fires)
    {
        StagedBattle battle = StagedBattle.With(StarfallBarrage);
        (int baseDamage, double fluxRatio, _) = CardEffects.DamagePerStar(Barrage);
        int hit = baseDamage + (int)Math.Round(battle.View().Commander.Stats.Flux * fluxRatio);

        BoardView view = battle.View(s => battle.View().Enemies.Aggregate(
            s.WithEmbers(Barrage.Cost.Ember),
            (edited, enemy) => edited.WithHealth(enemy, hit + hpAboveTheHit - enemy.Condition.Shield)));

        Assert.Equal(fires, Volley(battle, view).ShouldPlay);
    }

    [Theory]
    [InlineData(0, false)]
    [InlineData(10, true)]
    public void CommanderFluxAddsFluxRatioDamageWhenJudgingKillThreshold(int commanderFlux, bool fires)
    {
        StagedBattle battle = StagedBattle.With(StarfallBarrage);
        CardDefinition scaledBarrage = Barrage with
        {
            Play = Barrage.Play with
            {
                OrderEffects =
                [
                    new TargetedStep(
                        new AllSelector(TargetSide.Enemies),
                        [new DamageAction(DamageType.Flux, new PlusPerEmberAmount(new FluxScaledAmount(10, 0.5), 4))],
                        []),
                ],
            },
        };

        BoardView baseView = battle.View();
        BoardView view = battle.View(s => baseView.Enemies.Aggregate(
            s.WithEmbers(Barrage.Cost.Ember).WithFlux(baseView.Commander, commanderFlux),
            (edited, enemy) => edited.WithHealth(enemy, 15 - enemy.Condition.Shield)));

        TargetChoice choice = new StarfallVolley().Choose(new OrderPlay(battle.InHand(StarfallBarrage), scaledBarrage, view));
        Assert.Equal(fires, choice.ShouldPlay);
    }

    [Theory]
    [InlineData(false, false)]
    [InlineData(true, true)]
    public void ApexCommanderAppliesApexAbilityMultiplierWhenJudgingKillThreshold(bool apex, bool fires)
    {
        StagedBattle battle = StagedBattle.With(StarfallBarrage);
        CardDefinition scaledBarrage = ScaledBarrage();
        BoardView baseView = battle.View();
        // Base 10 + (10 * 0.5) = 15; at Apex (1.35x) = 20 (rounded).
        BoardView view = battle.View(s =>
        {
            BattleSnapshot edited = baseView.Enemies.Aggregate(
                s.WithEmbers(Barrage.Cost.Ember).WithFlux(baseView.Commander, 10),
                (acc, enemy) => acc.WithHealth(enemy, 20 - enemy.Condition.Shield));
            return apex ? PromoteToApex(edited, baseView.Commander.Id) : edited;
        });

        TargetChoice choice = new StarfallVolley().Choose(new OrderPlay(battle.InHand(StarfallBarrage), scaledBarrage, view));
        Assert.Equal(fires, choice.ShouldPlay);
    }

    private static CardDefinition ScaledBarrage() => Barrage with
    {
        Play = Barrage.Play with
        {
            OrderEffects =
            [
                new TargetedStep(
                    new AllSelector(TargetSide.Enemies),
                    [new DamageAction(DamageType.Flux, new PlusPerEmberAmount(new FluxScaledAmount(10, 0.5), 4))],
                    []),
            ],
        },
    };

    private static BattleSnapshot PromoteToApex(BattleSnapshot snapshot, UnitId commanderId) => snapshot with
    {
        Battlefield = snapshot.Battlefield with
        {
            Units =
            [
                .. snapshot.Battlefield.Units.Select(u => u.Id == commanderId
                    ? u with
                    {
                        Loadout = u.Loadout with
                        {
                            Tier = PromotionTiers.Apex,
                            UnlockedTierBonuses = u.Loadout.UnlockedTierBonuses with { Apex = ApexBonus.Standard }
                        }
                    }
                    : u)
            ]
        }
    };

    private static TargetChoice Volley(StagedBattle battle, BoardView view) =>
        new StarfallVolley().Choose(new OrderPlay(battle.InHand(StarfallBarrage), Barrage, view));
}
