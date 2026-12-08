using AstralBreach.Application.Ports;
using AstralBreach.Application.Services;
using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;
using AstralBreach.Infrastructure.Persistence;
using AstralBreach.TestSupport;

namespace AstralBreach.Application.Tests;

/// <summary>
/// A card on offer says whether it is a hero, as the Domain judges it, so the reward's draft brasses a hero by the
/// hand's rule and no screen judges it again.
/// </summary>
public sealed class OfferedCardHeroSnapshotTests
{
    private const ulong Seed = 0x5EED1001UL;
    private static readonly CardDefId Seraphina = new("card_seraphina_solar_vanguard");
    private static readonly CardDefId OrbitalBarrage = new("card_orbital_barrage");
    private static readonly CardDefId ManaRelay = new("card_mana_relay");

    private readonly SyntheticContentCatalog _catalog = SyntheticContentCatalog.CopyOf(ShippedContent.Catalog);
    private readonly InMemoryRunRepository _repository = new();

    [Fact]
    public void TheDraftOffersAHeroicOrderAndALegendaryHerosCardAsHeroesWhateverTheirRarity()
    {
        _catalog.Put(_catalog.GetCard(Seraphina) with { Rarity = CardRarity.Rare });

        BattleRewardSnapshot reward = ResumedOnARewardOffering([Seraphina, OrbitalBarrage, ManaRelay]);

        Assert.Equal([true, true, false], reward.CardChoices.Select(card => card.IsHero));
    }

    private BattleRewardSnapshot ResumedOnARewardOffering(IReadOnlyList<CardDefId> cards)
    {
        TestHelpers.StartRun(
            new NewRunRequest(new CommanderDefId("vaelis"), BattleModeKind.TacticalClash, Seed, BreachDepth: 0),
            _catalog,
            new BattleFactory(_catalog),
            _repository);
        TestHelpers.SaveRunEnteringRoom(_repository, MapNodeType.Skirmish, (m, room) => m with
        {
            Position = m.Position with
            {
                Phase = RunPhase.BattleReward,
                Room = m.Position.Room with
                {
                    PendingReward = new BattleRewardState(
                        10,
                        new CardDraft(cards, UpgradeLevels: [.. cards.Select(_ => 0)], StartingTiers: [.. cards.Select(_ => PromotionTiers.Base)], Claimed: false),
                        new MajorSpoils(Relic: null, RelicClaimed: false, Item: null, ItemClaimed: false, AllowBoth: room.IsApex),
                        CosmeticReward: null),
                },
            },
        });
        SaveLoadResult<RunSession> resumed = SavedRunResumer.Resume(_catalog, new BattleFactory(_catalog), _repository, TestHelpers.NewPlayer(_catalog));
        Assert.True(resumed.IsLoaded, resumed.Diagnostic);
        return resumed.Value.GetSnapshot().PhaseState.PendingReward!;
    }
}
