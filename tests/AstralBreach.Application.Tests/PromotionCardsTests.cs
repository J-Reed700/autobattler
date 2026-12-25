using System.Collections.Immutable;
using AstralBreach.Application.Commands;
using AstralBreach.Application.Services;
using AstralBreach.Application.Snapshots;
using AstralBreach.Application.Validation;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Content.Effects.Actions;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;
using AstralBreach.Infrastructure.Catalogs;
using AstralBreach.Infrastructure.Persistence;
using AstralBreach.TestSupport;

namespace AstralBreach.Application.Tests;

/// <summary>
/// Verifies the shipped neutral promotion cards, faction promotion cards, and faction parity cards:
/// clean content validation, Void Market shelf eligibility and shop appearances across all six
/// commander factions, and actual in-battle unit promotion from both Orders and Augments.
/// </summary>
public sealed class PromotionCardsTests(RealContentFixture content) : IClassFixture<RealContentFixture>
{
    private static readonly HexCoord DeployHex = HexCoord.FromOffset(2, 2);

    private static readonly ImmutableArray<string> NeutralPromotionOrderIds =
    [
        "card_neutral_field_chevron",
        "card_neutral_battlefield_drill",
        "card_neutral_vanguard_commendation",
        "card_neutral_bastion_medallion",
        "card_neutral_tactical_redeploy",
        "card_neutral_veteran_surge",
        "card_neutral_frontline_uplift",
        "card_neutral_blood_oath_rank",
        "card_neutral_breach_commission",
        "card_neutral_grand_convocation"
    ];

    private static readonly ImmutableArray<string> NeutralPromotionAugmentIds =
    [
        "card_neutral_aug_chevron_plate",
        "card_neutral_aug_veteran_edge",
        "card_neutral_aug_siphon_insignia",
        "card_neutral_aug_drill_banner",
        "card_neutral_aug_warlord_crest",
        "card_neutral_aug_apex_signet"
    ];

    private static readonly ImmutableArray<(string CardId, FactionTag FactionTag)> FactionPromotionCards =
    [
        ("card_aegis_phalanx_citation", FactionTag.Aegis),
        ("card_aegis_radiant_investiture", FactionTag.Aegis),
        ("card_ossuary_marrow_evolution", FactionTag.Ossuary),
        ("card_ossuary_blight_apotheosis", FactionTag.Ossuary),
        ("card_chrono_temporal_fast_forward", FactionTag.Chrono),
        ("card_chrono_paradox_promotion", FactionTag.Chrono),
        ("card_forge_anvil_tempering", FactionTag.Forge),
        ("card_forge_starforged_crest", FactionTag.Forge),
        ("card_eclipse_umbra_elevation", FactionTag.Eclipse),
        ("card_eclipse_syzygy_mantle", FactionTag.Eclipse),
        ("card_kinetic_impact_promotion", FactionTag.Kinetic),
        ("card_kinetic_overboost_rig", FactionTag.Kinetic)
    ];

    private static readonly ImmutableArray<(string CardId, FactionTag FactionTag, CardRarity Rarity)> FactionParityCards =
    [
        ("card_forge_slag_cinder_burst", FactionTag.Forge, CardRarity.Common),
        ("card_forge_tempering_hammer", FactionTag.Forge, CardRarity.Common),
        ("card_forge_aug_slag_furnace_coil", FactionTag.Forge, CardRarity.Common),
        ("card_forge_solar_crucible", FactionTag.Forge, CardRarity.Heroic),
        ("card_eclipse_penumbra_rend", FactionTag.Eclipse, CardRarity.Common),
        ("card_eclipse_lunar_channel", FactionTag.Eclipse, CardRarity.Common),
        ("card_eclipse_aug_twilight_prism", FactionTag.Eclipse, CardRarity.Common),
        ("card_eclipse_total_syzygy", FactionTag.Eclipse, CardRarity.Heroic),
        ("card_kinetic_slipstream_bank", FactionTag.Kinetic, CardRarity.Common),
        ("card_kinetic_repulsor_slam", FactionTag.Kinetic, CardRarity.Common),
        ("card_kinetic_aug_momentum_coil", FactionTag.Kinetic, CardRarity.Common),
        ("card_kinetic_hypervelocity_blitz", FactionTag.Kinetic, CardRarity.Heroic)
    ];

    private readonly RealContentFixture _content = content;

    [Fact]
    public void AllPromotionAndParityCardsValidateWithZeroProblems()
    {
        ContentValidationReport report =
            ContentValidator.CreateDefault().Validate(JsonContentCatalog.LoadFromDirectory(ShippedContent.DataDirectory));

        Assert.True(report.IsValid, string.Join(Environment.NewLine, report.Problems));
        AssertNeutralPromotionCardsRegistered();
        AssertFactionPromotionCardsRegistered();
        AssertFactionParityCardsRegistered();
    }

    [Fact]
    public void EveryNeutralPromotionCardIsEligibleOnVoidMarketShelvesForAllSixFactions()
    {
        ImmutableArray<CommanderDefinition> commanders = [.. _content.Catalog.Commanders.Values];
        Assert.Equal(6, commanders.Length);

        foreach (CommanderDefinition commander in commanders)
        {
            Assert.Empty(ShopShelfCoverage.ShortShelves(_content.Catalog.Cards.Values, commander.FactionTag));
        }

        foreach (string id in NeutralPromotionOrderIds)
        {
            CardDefinition card = _content.Catalog.GetCard(new CardDefId(id));
            Assert.False(card.IsStarter);
            Assert.True(FactionTags.IsNeutral(card.FactionTag));
            Assert.Equal(CardType.Order, card.Play.CardType);
        }

        foreach (string id in NeutralPromotionAugmentIds)
        {
            CardDefinition card = _content.Catalog.GetCard(new CardDefId(id));
            Assert.False(card.IsStarter);
            Assert.True(FactionTags.IsNeutral(card.FactionTag));
            Assert.Equal(CardType.Augment, card.Play.CardType);
        }
    }

    [Fact]
    public void SeededVoidMarketRunsOfferNeutralPromotionCardsForEveryCommanderFaction()
    {
        HashSet<CardDefId> neutralPromotionIds =
        [
            .. NeutralPromotionOrderIds.Concat(NeutralPromotionAugmentIds).Select(static id => new CardDefId(id))
        ];

        foreach (CommanderDefinition commander in _content.Catalog.Commanders.Values)
        {
            bool offered = WasAnyNeutralPromotionOffered(commander.Id.Value, neutralPromotionIds);
            Assert.True(offered, $"Expected at least one neutral promotion card in Void Market for {commander.Id.Value}.");
        }
    }

    [Fact]
    public void PlayingANeutralPromotionOrderIncrementsTargetUnitTier()
    {
        BattleSession session = CreatePromotionBattle("card_neutral_field_chevron");

        PlayFirstMatching(session, "card_flux_battery");
        Assert.Equal(1, UnitAtDeployHex(session).Loadout.Tier);

        PlayFirstMatching(session, "card_neutral_field_chevron");
        Assert.Equal(2, UnitAtDeployHex(session).Loadout.Tier);
    }

    [Fact]
    public void AttachingANeutralPromotionAugmentIncrementsTargetUnitTier()
    {
        BattleSession session = CreatePromotionBattle("card_neutral_aug_chevron_plate");

        PlayFirstMatching(session, "card_flux_battery");
        Assert.Equal(1, UnitAtDeployHex(session).Loadout.Tier);

        PlayFirstMatching(session, "card_neutral_aug_chevron_plate");
        Assert.Equal(2, UnitAtDeployHex(session).Loadout.Tier);
    }

    private void AssertNeutralPromotionCardsRegistered()
    {
        foreach (string id in NeutralPromotionOrderIds)
        {
            CardDefinition card = _content.Catalog.GetCard(new CardDefId(id));
            Assert.True(FactionTags.IsNeutral(card.FactionTag));
            Assert.Equal(CardType.Order, card.Play.CardType);
            Assert.True(HasPromoteAction(card), $"{id} must execute a PromoteAction.");
        }

        foreach (string id in NeutralPromotionAugmentIds)
        {
            CardDefinition card = _content.Catalog.GetCard(new CardDefId(id));
            Assert.True(FactionTags.IsNeutral(card.FactionTag));
            Assert.Equal(CardType.Augment, card.Play.CardType);
            TriggerDefinition augment = _content.Catalog.GetAugment(card.Play.AugmentDefId!.Value);
            Assert.True(augment.Attachment.PromotesTarget, $"{id} augment must promote target on attach.");
        }
    }

    private void AssertFactionPromotionCardsRegistered()
    {
        foreach ((string cardId, FactionTag factionTag) in FactionPromotionCards)
        {
            CardDefinition card = _content.Catalog.GetCard(new CardDefId(cardId));
            Assert.Equal(factionTag, card.FactionTag);
            Assert.False(card.IsStarter);
            bool promotes = card.Play.CardType == CardType.Order
                ? HasPromoteAction(card)
                : _content.Catalog.GetAugment(card.Play.AugmentDefId!.Value).Attachment.PromotesTarget;
            Assert.True(promotes, $"{cardId} must promote its target.");
        }
    }

    private void AssertFactionParityCardsRegistered()
    {
        foreach ((string cardId, FactionTag factionTag, CardRarity rarity) in FactionParityCards)
        {
            CardDefinition card = _content.Catalog.GetCard(new CardDefId(cardId));
            Assert.Equal(factionTag, card.FactionTag);
            Assert.Equal(rarity, card.Rarity);
        }
    }

    private bool WasAnyNeutralPromotionOffered(string commanderId, HashSet<CardDefId> neutralPromotionIds)
    {
        for (ulong seed = 1001UL; seed <= 1040UL; seed++)
        {
            ShopSnapshot shop = OpenVoidMarket(commanderId, seed);
            if (shop.Cards.Any(offer => !offer.IsExotic && neutralPromotionIds.Contains(offer.Card.CardDefId)))
            {
                return true;
            }
        }

        return false;
    }

    private ShopSnapshot OpenVoidMarket(string commanderId, ulong seed)
    {
        var repository = new InMemoryRunRepository();
        _content.StartRun(repository, seed, commanderId);
        MapNodeId marketNode = TestHelpers.SaveRunNextToRoom(repository, MapNodeType.VoidMarket);
        RunSession session = _content.Resume(repository);
        Assert.Equal(RunOperationError.None, session.SelectMapNode(marketNode).Error);
        return session.GetSnapshot().PhaseState.Stops.ActiveShop!;
    }

    private static BattleSession CreatePromotionBattle(string promotionCardId)
    {
        CardDefId unit = new("card_flux_battery");
        CardDefId promo = new(promotionCardId);
        CardDefId[] deck = [unit, promo, unit, promo, unit, promo];
        return TestHelpers.CreateBattle(
            ShippedContent.Catalog,
            TestHelpers.VaelisSetup(TestHelpers.SkirmishEncounterId).WithDeck(deck));
    }

    private static bool HasPromoteAction(CardDefinition card) =>
        card.Play.OrderEffects is not null
        && card.Play.OrderEffects.SelectMany(static step => step.Flatten()).OfType<PromoteAction>().Any();

    private static void PlayFirstMatching(BattleSession session, string cardDefId)
    {
        CardSnapshot card = session.GetSnapshot().Deck.Hand.First(c => c.DefId.Value == cardDefId);
        Assert.True(session.Execute(new PlayCardCommand(card.InstanceId, DeployHex)).Succeeded);
    }

    private static UnitSnapshot UnitAtDeployHex(BattleSession session) =>
        Assert.Single(session.GetSnapshot().Battlefield.Units, unit => unit.Position == DeployHex);
}
