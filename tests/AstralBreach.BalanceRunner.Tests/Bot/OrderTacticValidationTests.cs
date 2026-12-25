using AstralBreach.BalanceRunner.Bot.Orders;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Content.Effects;
using AstralBreach.Domain.Content.Effects.Actions;
using AstralBreach.Domain.Content.Effects.Amounts;
using AstralBreach.Domain.Content.Effects.Targeting;
using AstralBreach.Domain.Primitives;
using AstralBreach.TestSupport;

namespace AstralBreach.BalanceRunner.Tests.Bot;

public sealed class OrderTacticValidationTests
{
    private const string Corona = "card_corona_detonation";
    private const string Ram = "card_kinetic_ram";
    private const string Impact = "card_orbital_impact";

    [Theory]
    [InlineData(0, 6)]
    [InlineData(1, 0)]
    public void PlasmaBurnDetonationRejectsNonPositiveRadiusOrDamage(int splashRadius, int damagePerStack)
    {
        StagedBattle battle = StagedBattle.With(Corona);
        CardDefinition baseCard = ShippedContent.Catalog.GetCard(new(Corona));
        CardDefinition broken = baseCard with
        {
            Play = baseCard.Play with
            {
                OrderEffects =
                [
                    new TargetedStep(
                        new PrimaryTargetSelector(),
                        [new DetonatePlasmaBurnAction(damagePerStack, ConduitPerBonusDamage: 2, DamageType.Flux, splashRadius)],
                        [])
                ]
            }
        };

        Assert.Throws<InvalidOperationException>(() =>
            new PlasmaBurnDetonation().Choose(new OrderPlay(battle.InHand(Corona), broken, battle.View())));
    }

    [Fact]
    public void DashStrikeRejectsNonPositiveDashDistance()
    {
        StagedBattle battle = StagedBattle.With(Ram);
        CardDefinition baseCard = ShippedContent.Catalog.GetCard(new(Ram));
        CardDefinition broken = baseCard with
        {
            Play = baseCard.Play with
            {
                OrderEffects =
                [
                    new TargetedStep(
                        new TargetAllyOrSelfSelector(),
                        [new DashAndCleaveAction(DashDistance: 0, CleaveRadius: 1, DamageType.Kinetic, new FlatAmount(5), KnockbackDistance: 1, CollisionStatus: null)],
                        [])
                ]
            }
        };

        Assert.Throws<InvalidOperationException>(() =>
            new DashStrike().Choose(new OrderPlay(battle.InHand(Ram), broken, battle.View())));
    }

    [Fact]
    public void OrbitalImpactRejectsNonPositiveRadius()
    {
        StagedBattle battle = StagedBattle.With(Impact);
        CardDefinition baseCard = ShippedContent.Catalog.GetCard(new(Impact));
        CardDefinition broken = baseCard with
        {
            Play = baseCard.Play with
            {
                OrderEffects =
                [
                    new TargetedStep(
                        new WithinRadiusSelector(TargetSide.Enemies, new HexPoint([HexAnchor.TargetHex], null), Radius: 0),
                        [new KnockbackAction(new HexPoint([HexAnchor.TargetHex], null), Distance: 1, new FlatAmount(5), CollisionStatus: null)],
                        [])
                ]
            }
        };

        Assert.Throws<InvalidOperationException>(() =>
            new OrbitalImpact().Choose(new OrderPlay(battle.InHand(Impact), broken, battle.View())));
    }
}
