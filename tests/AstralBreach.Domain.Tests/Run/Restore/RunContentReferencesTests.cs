using System.Collections.Immutable;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;

namespace AstralBreach.Domain.Tests.Run.Restore;

/// <summary>
/// One case per content reference RunContentReferences checks: each is refused as unknown content, naming its role, so
/// a save made before content was removed is reported as out of date rather than damaged.
/// </summary>
public sealed class RunContentReferencesTests
{
    private const string Missing = "content_missing";

    private static readonly ImmutableArray<RestoreCase> Cases =
    [
        RestoreCase.OnMap("commander", $"commander {Missing}", static () => RestoreFixture.Started().WithIdentity(static identity => identity with
        {
            CommanderId = new CommanderDefId(Missing),
            RunId = RunIds.For(RestoreFixture.Seed, new CommanderDefId(Missing), TestRuns.Stamp),
        })),
        RestoreCase.OnMap("relic", $"relic {Missing}",
            static () => RestoreFixture.Started().WithLoadout(static loadout => loadout with { Relics = [RestoreContent.StartingRelic, new RelicDefId(Missing)] })),
        RestoreCase.OnMap("stashed item", $"stashed item {Missing}",
            static () => RestoreFixture.Started().WithLoadout(static loadout => loadout with { ItemStash = [new ItemDefId(Missing)] })),
        RestoreCase.OnMap("commander item", $"commander item {Missing}",
            static () => RestoreFixture.Started().WithLoadout(static loadout => loadout with { CommanderItems = [new ItemDefId(Missing)] })),
        RestoreCase.OnMap("deck card", $"deck card {Missing}",
            static () => RestoreFixture.StartedWithFirstCard(static card => card with { CardDefId = new CardDefId(Missing) })),
        RestoreCase.OnMap("deck card enchantment", $"deck card enchantment {Missing}",
            static () => RestoreFixture.StartedWithFirstCard(static card => card with { EnchantmentId = new EnchantmentDefId(Missing) })),
        RestoreCase.OnMap("deck card item", $"deck card item {Missing}",
            static () => RestoreFixture.StartedWithFirstCard(static card => card with { EquippedItemIds = [new ItemDefId(Missing)] })),
        RestoreCase.OnMap("reward card choice", $"reward card choice {Missing}",
            static () => RestoreFixture.AtReward(static reward => reward with { CardDraft = reward.CardDraft with { Choices = [.. reward.CardDraft.Choices.SkipLast(1), new CardDefId(Missing)] } })),
        RestoreCase.OnMap("reward relic", $"reward relic {Missing}",
            static () => RestoreFixture.AtReward(static reward => reward with { MajorSpoils = reward.MajorSpoils with { Relic = new RelicDefId(Missing) } })),
        RestoreCase.OnMap("reward item", $"reward item {Missing}",
            static () => RestoreFixture.AtReward(static reward => reward with { MajorSpoils = reward.MajorSpoils with { Item = new ItemDefId(Missing) } })),
        RestoreCase.OnMap("reward cosmetic", $"reward cosmetic {Missing}",
            static () => RestoreFixture.AtReward(static reward => reward with { CosmeticReward = new CosmeticDefId(Missing) })),
        RestoreCase.OnMap("shop card", $"shop card {Missing}",
            static () => RestoreFixture.AtShop(static shop => shop with { Cards = [shop.Cards[0] with { CardDefId = new CardDefId(Missing) }] })),
        RestoreCase.OnMap("shop relic", $"shop relic {Missing}",
            static () => RestoreFixture.AtShop(static shop => shop with { Relics = [shop.Relics[0] with { RelicDefId = new RelicDefId(Missing) }] })),
        RestoreCase.OnMap("shop item", $"shop item {Missing}",
            static () => RestoreFixture.AtShop(static shop => shop with { Items = [shop.Items[0] with { ItemDefId = new ItemDefId(Missing) }] })),
        RestoreCase.OnMap("act transition relic choice", $"act transition relic choice {Missing}",
            static () => RestoreFixture.AtTransition(static transition => transition with { RelicChoices = [.. transition.RelicChoices.SkipLast(1), new RelicDefId(Missing)] })),
        RestoreCase.OnMap("act transition claimed relic", $"act transition claimed relic {Missing}",
            static () => RestoreFixture.AtTransition(static transition => transition with
            {
                RelicChoices = [.. transition.RelicChoices.SkipLast(1), new RelicDefId(Missing)],
                ClaimedRelicId = new RelicDefId(Missing)
            })),
        new("act transition bounty relic", $"act transition bounty relic {Missing}", static () => BountyRelicRemoved()),
        RestoreCase.OnMap("act transition cosmetic", $"act transition cosmetic {Missing}",
            static () => RestoreFixture.AtTransition(static transition => transition with { CosmeticReward = new CosmeticDefId(Missing) })),
        RestoreCase.OnMap("vault item", $"vault item {Missing}",
            static () => RestoreFixture.AtVault().WithRoom(static room => room with { Stops = room.Stops with { Vault = RestoreFixture.Vault with { OfferedItemId = new ItemDefId(Missing) } } })),
        RestoreCase.OnMap("vault relic", $"vault relic {Missing}",
            static () => RestoreFixture.AtVault().WithRoom(static room => room with { Stops = room.Stops with { Vault = RestoreFixture.Vault with { OfferedRelicId = new RelicDefId(Missing) } } })),
        RestoreCase.OnMap("armory item", $"armory item {Missing}",
            static () => RestoreFixture.AtArmory().WithRoom(static room => room with { Stops = room.Stops with { Armory = RestoreFixture.Armory with { GearChoices = [new ItemDefId(Missing)] } } })),
        RestoreCase.OnMap("armory card", $"armory card {Missing}",
            static () => RestoreFixture.AtArmory().WithRoom(static room => room with
            {
                Stops = room.Stops with
                {
                    Armory = RestoreFixture.Armory with { RequisitionCards = [new CardDefId(Missing)], RequisitionStartingTiers = [PromotionTiers.Base] }
                }
            }))
    ];

    // The relic an awakened boss's bounty granted, removed from content since: the run owns it and the bounty names it.
    private static (RunMemento Memento, ActMap Map) BountyRelicRemoved()
    {
        (RunMemento memento, ActMap map) = RestoreFixture.AtTransitionFromAnAwakenedBoss();
        ActTransitionState transition = memento.Position.Room.PendingActTransition!;
        RelicDefId granted = transition.Awards.AwakenedBounty?.RelicId
            ?? throw new InvalidOperationException("The fixture's bounty paid Salvage, not a relic.");
        var removed = new RelicDefId(Missing);
        RunMemento saved = memento
            .WithLoadout(loadout => loadout with { Relics = [.. loadout.Relics.Select(relic => relic == granted ? removed : relic)] })
            .WithRoom(room => room with
            {
                PendingActTransition = transition with { Awards = transition.Awards with { AwakenedBounty = new AwakenedBossBounty(removed) } }
            });
        return (saved, map);
    }

    public static TheoryData<string> CaseNames() => new(Cases.Select(static c => c.Name));

    [Theory]
    [MemberData(nameof(CaseNames))]
    public void AReferenceToRemovedContentIsRefusedAsUnknown(string caseName) =>
        Cases.Single(c => c.Name == caseName).AssertRefusedAsUnknownContent();

    /// <summary>The map's encounters and events come with the content, so the map is checked against the run's content.</summary>
    [Fact]
    public void AMapNodeWhoseEncounterWasRemovedIsRefusedAsUnknown()
    {
        ActMap map = RestoreFixture.MapWithNode(MapNodeType.Skirmish, static node => node with { EncounterId = new EncounterDefId(Missing) });

        UnknownContentException error = Assert.Throws<UnknownContentException>(
            () => RunAggregate.FromMemento(RestoreFixture.Started(), map, RestoreContent.For(RestoreFixture.Map)));

        Assert.Contains($"map node {RestoreFixture.NodeOf(MapNodeType.Skirmish).Id.Value} encounter {Missing}", error.Message, StringComparison.Ordinal);
    }

    /// <summary>A shrine's event is the one on its node, so a removed event is missing from both; the message names each.</summary>
    [Fact]
    public void AShrineWhoseEventWasRemovedIsRefusedAsUnknown()
    {
        var removed = new AnomalyEventDefId(Missing);
        ActMap map = RestoreFixture.MapWithNode(MapNodeType.AnomalyShrine, node => node with { EventId = removed });

        UnknownContentException error = Assert.Throws<UnknownContentException>(() => RunAggregate.FromMemento(
            RestoreFixture.AtShrine().WithRoom(room => room with { ActiveEventId = removed }), map, RestoreContent.For(RestoreFixture.Map)));

        Assert.Contains($"active event {Missing}", error.Message, StringComparison.Ordinal);
        Assert.Contains($"map node {RestoreFixture.NodeOf(MapNodeType.AnomalyShrine).Id.Value} event {Missing}", error.Message, StringComparison.Ordinal);
    }

    /// <summary>The offer history only lowers the odds of offering a card again, so a removed card there is harmless.</summary>
    [Fact]
    public void ARemovedCardInTheOfferHistoryStillRestores()
    {
        RunMemento memento = RestoreFixture.Started().WithOffers(static offers => offers with { RecentlyOffered = [new CardDefId(Missing)] });

        RunAggregate restored = RestoreFixture.Restore(memento, RestoreFixture.Map);

        Assert.Equal(RunPhase.MapNavigation, restored.Phase);
    }
}
