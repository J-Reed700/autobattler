using AstralBreach.Application.Commands;
using AstralBreach.Application.Services;
using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Content.Effects;
using AstralBreach.Domain.Content.Effects.Actions;
using AstralBreach.Domain.Content.Effects.Parts;
using AstralBreach.Domain.Content.Effects.Targeting;
using AstralBreach.Domain.Primitives;
using AstralBreach.Infrastructure.Catalogs;
using AstralBreach.TestSupport;

namespace AstralBreach.Application.Tests;

/// <summary>
/// An order whose target rule names no target is played at no hex and on no unit, so none of its steps may hang on
/// either: it chooses no unit by a target it is never given, and every hex it reaches for has an anchor it always has.
/// </summary>
public sealed class UntargetedOrderTests
{
    private const int DeckCopies = 8;
    private const int PhalanxShield = 12;

    [Fact]
    public void NoUntargetedOrderReachesForATargetOrAHexItIsNeverGiven()
    {
        JsonContentCatalog catalog = ShippedContent.Catalog;

        string[] aimedParts = catalog.Cards.Values
            .Where(card => card.Play.CardType == CardType.Order && card.Play.TargetRule == CardTargetRule.None)
            .SelectMany(card => (card.Play.OrderEffects ?? []).SelectMany((step, i) => step.FlattenAt($"{card.Id}[{i}]")))
            .Where(part => NeedsAnAim(part.Part))
            .Select(part => part.Name)
            .ToArray();

        Assert.Empty(aimedParts);
    }

    /// <summary>Phalanx Protocol's text: "Grant all allies +2 Armor, +3 Attack, and 12 Shield."</summary>
    [Fact]
    public void PhalanxProtocolPlayedAtNoHexShieldsEveryAlly()
    {
        JsonContentCatalog catalog = ShippedContent.Catalog;
        BattleSession session = TestHelpers.CreateBattle(
            catalog,
            TestHelpers.VaelisSetup(TestHelpers.SkirmishEncounterId).WithDeck(Enumerable.Repeat(new CardDefId("card_aegis_phalanx_surge"), DeckCopies)));
        BattleSnapshot before = session.GetSnapshot();
        CardSnapshot phalanx = before.Deck.Hand[0];

        CommandResult result = session.Execute(new PlayCardCommand(phalanx.InstanceId, null));

        Assert.True(result.Succeeded, result.Error.ToString());
        IReadOnlyList<UnitSnapshot> allies = [.. session.GetSnapshot().Battlefield.Units.Where(unit => unit.Faction == Faction.Player)];
        Assert.NotEmpty(allies);
        Assert.All(allies, ally => Assert.Equal(ShieldOf(before, ally.Id) + PhalanxShield, ally.Condition.Shield));
    }

    private static int ShieldOf(BattleSnapshot snapshot, UnitId unitId) =>
        snapshot.Battlefield.Units.Single(unit => unit.Id == unitId).Condition.Shield;

    private static bool NeedsAnAim(EffectPart part) => part switch
    {
        PrimaryTargetSelector or TargetNonCommanderAllySelector or HexLineSelector or BlinkAction => true,
        WithinRadiusSelector selector => IsAimed(selector.Center),
        AdjacentSelector selector => IsAimed(selector.Center),
        NearestFirstSelector selector => IsAimed(selector.Center),
        SummonStep summon => IsAimed(summon.At),
        KnockbackAction knockback => IsAimed(knockback.AwayFrom),
        PullAction pull => IsAimed(pull.Toward),
        SiphonManaAction siphon => IsAimed(siphon.RecipientsNear),
        _ => false,
    };

    // A hex an untargeted order always has comes from the source, the commander or the frontline ally, or else a fixed fallback.
    private static bool IsAimed(HexPoint point) =>
        point.Fallback is null && !point.FirstOf.Any(anchor => anchor is HexAnchor.SourceHex or HexAnchor.Commander or HexAnchor.FrontlineAlly);
}
