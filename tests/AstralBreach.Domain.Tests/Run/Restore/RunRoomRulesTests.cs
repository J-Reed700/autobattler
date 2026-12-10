using System.Collections.Immutable;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;

namespace AstralBreach.Domain.Tests.Run.Restore;

/// <summary>One case per clause in RunRoomRules: the Void Market's offers and prices, the act transition and the vault.</summary>
public sealed class RunRoomRulesTests
{
    private const int BelowMinimumPrice = ShopPricing.MinimumPrice - 1;

    private static readonly string NeverBelowMinimumPrice = $"it never asks less than {ShopPricing.MinimumPrice}.";

    private static readonly ImmutableArray<RestoreCase> Cases =
    [
        RestoreCase.OnMap("card offer out of place", "Saved Void Market card offer 0 is numbered 1; offers are numbered by their place.",
            static () => RestoreFixture.AtShop(static shop => shop with { Cards = [shop.Cards[0] with { OfferIndex = 1 }] })),
        RestoreCase.OnMap("relic offer out of place", "Saved Void Market relic offer 0 is numbered 1; offers are numbered by their place.",
            static () => RestoreFixture.AtShop(static shop => shop with { Relics = [shop.Relics[0] with { OfferIndex = 1 }] })),
        RestoreCase.OnMap("item offer out of place", "Saved Void Market item offer 0 is numbered 1; offers are numbered by their place.",
            static () => RestoreFixture.AtShop(static shop => shop with { Items = [shop.Items[0] with { OfferIndex = 1 }] })),
        RestoreCase.OnMap("exotic offer out of its slot", $"Saved Void Market card offer 0 is exotic; only offer {ShopState.ExoticCardSlot} is.",
            static () => RestoreFixture.AtShop(static shop => shop with { Cards = [shop.Cards[0] with { IsExotic = true }, .. shop.Cards.Skip(1)] })),
        RestoreCase.OnMap("offer below the lowest price", $"Saved Void Market asks {BelowMinimumPrice} Salvage for its card offer 0; {NeverBelowMinimumPrice}",
            static () => RestoreFixture.AtShop(static shop => shop with { Cards = [shop.Cards[0] with { Price = BelowMinimumPrice }] })),
        RestoreCase.OnMap("card removal below the lowest price", $"Saved Void Market asks {BelowMinimumPrice} Salvage for its card removal; {NeverBelowMinimumPrice}",
            static () => RestoreFixture.AtShop(static shop => shop with { CardRemovalPrice = BelowMinimumPrice })),
        RestoreCase.OnMap("reroll below the lowest price", $"Saved Void Market asks {BelowMinimumPrice} Salvage for its reroll; {NeverBelowMinimumPrice}",
            static () => RestoreFixture.AtShop(static shop => shop with { RerollPrice = BelowMinimumPrice })),
        RestoreCase.OnMap("negative reroll count", "Saved Void Market has been rerolled -1 times; the count only counts up.",
            static () => RestoreFixture.AtShop(static shop => shop with { RerollCount = -1 })),
        new("transition out of the last act", $"Saved run is in a transition in Act {RunActs.Total}; beating the last act's boss wins the run instead.",
            static () =>
            {
                (RunMemento onTheLastBoss, ActMap map) = RestoreFixture.OnTheLastBoss();
                ActTransitionState transition = RestoreFixture.Transition with
                {
                    CompletedActNumber = RunActs.Total,
                    NextActNumber = RunActs.Total + 1
                };
                RunMemento atTransition = onTheLastBoss
                    .WithPosition(static position => position with { Phase = RunPhase.ActTransition })
                    .WithRoom(room => room with { PendingActTransition = transition });
                return (atTransition, map);
            }),
        RestoreCase.OnMap("transition out of another act", "Saved transition completes Act 2 in Act 1; it completes the act the run is in.",
            static () => RestoreFixture.AtTransition(static transition => transition with { CompletedActNumber = 2 })),
        RestoreCase.OnMap("transition skipping an act", "Saved transition leads to Act 3 from Act 1; it leads to the next act.",
            static () => RestoreFixture.AtTransition(static transition => transition with { NextActNumber = 3 })),
        RestoreCase.OnMap("transition taking Salvage away", "Saved transition awards -1 Salvage; a transition never takes Salvage away.",
            static () => RestoreFixture.AtTransition(static transition => transition with { Awards = transition.Awards with { SalvageAwarded = -1 } })),
        RestoreCase.OnMap("transition taking HP away", "Saved transition awards -1 HP; a transition never takes HP away.",
            static () => RestoreFixture.AtTransition(static transition => transition with { Awards = transition.Awards with { HpRestored = -1 } })),
        RestoreCase.OnMap("transition taking max HP away", "Saved transition awards -1 max HP; a transition never takes max HP away.",
            static () => RestoreFixture.AtTransition(static transition => transition with { Awards = transition.Awards with { MaxHpBonus = -1 } })),
        RestoreCase.OnMap("transition relic claimed but not offered", $"Saved transition has relic {RestoreContent.StartingRelic} claimed, which it didn't offer.",
            static () => RestoreFixture.AtTransition(static transition => transition with { ClaimedRelicId = RestoreContent.StartingRelic })),
        RestoreCase.OnMap("forge camp offering no tributes",
            $"Saved forge camp offers 0 ascension tributes; it offers at least {ForgeCampState.MinimumTributeOfferCount}.",
            static () => AtForgeOffering([])),
        RestoreCase.OnMap("forge camp offering fewer tributes than it always can",
            $"Saved forge camp offers {ForgeCampState.MinimumTributeOfferCount - 1} ascension tributes; it offers at least {ForgeCampState.MinimumTributeOfferCount}.",
            static () => AtForgeOffering([.. Enum.GetValues<ForgeAscensionTributeKind>().Take(ForgeCampState.MinimumTributeOfferCount - 1)])),
        RestoreCase.OnMap("forge camp offering too many tributes",
            $"Saved forge camp offers {ForgeCampState.TributeOfferCount + 1} ascension tributes; it offers at most {ForgeCampState.TributeOfferCount}.",
            static () => AtForgeOffering([.. Enum.GetValues<ForgeAscensionTributeKind>().Take(ForgeCampState.TributeOfferCount + 1)])),
        RestoreCase.OnMap("forge camp offering an unknown tribute", "Saved forge camp holds unknown ascension tribute '99'.",
            static () => AtForgeOffering([.. Enum.GetValues<ForgeAscensionTributeKind>().Take(ForgeCampState.MinimumTributeOfferCount - 1), (ForgeAscensionTributeKind)99])),
        RestoreCase.OnMap("forge camp offering a tribute twice", "Saved forge camp offers duplicate ascension tribute 'BloodTithe'.",
            static () => AtForgeOffering([ForgeAscensionTributeKind.BloodTithe, ForgeAscensionTributeKind.BloodTithe])),
        RestoreCase.OnMap("bounty for a boss left asleep", "Saved transition pays a bounty for a boss that was not awakened.",
            static () => RestoreFixture.AtTransition(static transition => transition with
            {
                Awards = transition.Awards with { AwakenedBounty = new AwakenedBossBounty(RelicId: null) }
            })),
        new("no bounty for an awakened boss", "Saved transition pays no bounty for an awakened boss.",
            static () => RestoreFixture.AtTransitionFromAnAwakenedBoss(static transition => transition with
            {
                Awards = transition.Awards with { AwakenedBounty = null }
            })),
        new("bounty relic not owned", $"Saved transition's bounty granted relic {RestoreContent.BossRelic}, which the run does not own.",
            static () => RestoreFixture.AtTransitionFromAnAwakenedBoss(static transition => transition with
            {
                Awards = transition.Awards with { AwakenedBounty = new AwakenedBossBounty(RestoreContent.BossRelic) }
            })),
        RestoreCase.OnMap("vault taking Salvage away", "Saved vault offers -1 Salvage; a cache never takes Salvage away.",
            static () => RestoreFixture.AtVault().WithRoom(static room => room with { Stops = room.Stops with { Vault = RestoreFixture.Vault with { SalvageOffer = -1 } } })),
        RestoreCase.OnMap("armory starting tier count mismatch", "Saved armory has 0 starting tiers for 3 requisition cards.",
            static () => RestoreFixture.AtArmory().WithRoom(static room => room with { Stops = room.Stops with { Armory = RestoreFixture.Armory with { RequisitionStartingTiers = [] } } }))
    ];

    private static RunMemento AtForgeOffering(IReadOnlyList<ForgeAscensionTributeKind> tributes) =>
        RestoreFixture.AtForge().WithRoom(room => room with { Stops = room.Stops with { Forge = new ForgeCampState(tributes) } });

    public static TheoryData<string> CaseNames() => new(Cases.Select(static c => c.Name));

    [Fact]
    public void AForgeCampOfferingTheFewestTributesRestores()
    {
        RunMemento memento = AtForgeOffering([.. Enum.GetValues<ForgeAscensionTributeKind>().Take(ForgeCampState.MinimumTributeOfferCount)]);

        Assert.Equal(ForgeCampState.MinimumTributeOfferCount, RestoreFixture.Restore(memento, RestoreFixture.Map).ActiveForge!.AscensionTributes.Count);
    }

    [Fact]
    public void AForgeCampOfferingTheMostTributesRestores()
    {
        RunMemento memento = AtForgeOffering([.. Enum.GetValues<ForgeAscensionTributeKind>().Take(ForgeCampState.TributeOfferCount)]);

        Assert.Equal(ForgeCampState.TributeOfferCount, RestoreFixture.Restore(memento, RestoreFixture.Map).ActiveForge!.AscensionTributes.Count);
    }

    [Theory]
    [MemberData(nameof(CaseNames))]
    public void TheRestoreRefusesAStateNoRunReaches(string caseName) => Cases.Single(c => c.Name == caseName).AssertRefused();
}
