using AstralBreach.Application.Ports;
using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Diagnostics.Goldens.Widgets;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Diagnostics.Goldens.HandCard;

/// <summary>
/// The cards the lone card shows: every opening-hand card of the four seeded battles, the cards a payment battle
/// leaves short of Energy once it has spent it, and three synthesized states no seeded hand reaches.
/// </summary>
internal sealed class HandCardKinds
{
    private readonly IContentCatalog _catalog;

    public HandCardKinds(IContentCatalog catalog)
    {
        _catalog = catalog;
    }

    /// <summary>Each card with the label its checkpoint carries, in the order the scene shows them.</summary>
    public IEnumerable<(string Label, CardSnapshot Card)> All()
    {
        WidgetBattle payments = WidgetHands.Payments(_catalog);
        IEnumerable<(string, CardSnapshot)> opening = Labelled("opening", payments.Hand)
            .Concat(Labelled("opening", WidgetHands.Heroes(_catalog).Hand))
            .Concat(Labelled("opening", WidgetHands.Loadouts(_catalog).Hand))
            .Concat(Labelled("opening", WidgetHands.Armory(_catalog).Hand));

        // Ember from the bellows pays the hammer's Ember cost; the bulwark and the nova then spend every Energy point.
        payments.Play("card_forge_stoke_bellows");
        IReadOnlyList<CardSnapshot> afterEmber = payments.Hand;
        payments.Play("card_aegis_bulwark");
        payments.Play("card_astral_nova");
        return opening
            .Concat(Labelled("with Ember", afterEmber.Where(c => c.DefId.Value == "card_hammer_of_dawn")))
            .Concat(Labelled("no Energy left", payments.Hand))
            .Concat(Synthesized(afterEmber));
    }

    private static IEnumerable<(string, CardSnapshot)> Labelled(string state, IEnumerable<CardSnapshot> cards) =>
        cards.Select(c => ($"{c.DefId.Value}, {state}", c));

    // No seeded hand holds a fractured card or an order that deploys, so those are the payment hand's cards with one
    // field changed.
    private static IEnumerable<(string, CardSnapshot)> Synthesized(IReadOnlyList<CardSnapshot> hand)
    {
        CardSnapshot pylon = hand.Single(c => c.DefId.Value == "card_hardlight_pylon");
        CardSnapshot hammer = hand.Single(c => c.DefId.Value == "card_hammer_of_dawn");
        CardSnapshot glaive = hand.Single(c => c.DefId.Value == "card_arm_starforged_glaive");
        yield return ("synthesized: the banner fractured", pylon with { IsFractured = true });
        yield return ("synthesized: the hammer as an order for an empty deploy hex", WithRule(hammer, CardTargetRule.EmptyDeployHex));
        yield return ("synthesized: the glaive as an augment that deploys or promotes", WithRule(glaive, CardTargetRule.DeployOrPromoteHex));
    }

    private static CardSnapshot WithRule(CardSnapshot card, CardTargetRule rule) =>
        card with { Profile = card.Profile with { Targeting = card.Profile.Targeting with { TargetRule = rule } } };
}
