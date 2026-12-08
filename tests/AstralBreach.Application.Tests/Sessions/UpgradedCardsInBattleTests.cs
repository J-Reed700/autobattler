using AstralBreach.Application.Commands;
using AstralBreach.Application.Services;
using AstralBreach.Application.Snapshots;
using AstralBreach.Application.Tests.Persistence;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;

namespace AstralBreach.Application.Tests.Sessions;

/// <summary>
/// A saved deck of upgraded, enchanted cards, resumed and taken into battle: the deck comes back as saved, and the upgrade
/// and the enchantment reach the card in hand and the unit it deploys.
/// </summary>
public sealed class UpgradedCardsInBattleTests : IClassFixture<RealContentFixture>, IDisposable
{
    private static readonly CardDefId BulwarkCardId = new("card_aegis_bulwark");
    private static readonly EnchantmentDefId BastionEnchantmentId = new("ench_bastion");

    private readonly RunSaveFile _save = new();
    private readonly List<RunCardEntry> _savedDeck;
    private readonly RunSnapshot _resumedRun;
    private readonly BattleSession _battle;
    private readonly UnitDefinition _baseBulwark;

    public UpgradedCardsInBattleTests(RealContentFixture content)
    {
        try
        {
            content.StartRun(_save.Repository, seed: 55555UL);
            _savedDeck = [.. Enumerable.Range(1, 6).Select(static i => RunCardEntry.Joining(new RunCardId(i), BulwarkCardId, upgradeLevel: 1) with { EnchantmentId = BastionEnchantmentId })];
            TestHelpers.SaveEditedRun(_save.Repository, m => m with { Deck = new RunDeck([.. _savedDeck], NextRunCardId: new RunCardId(_savedDeck.Count + 1)) });
            _resumedRun = content.Resume(_save.Reopen()).GetSnapshot();

            CommanderDefinition commander = content.Catalog.GetCommander(new CommanderDefId("vaelis"));
            var setup = new BattleSetupConfig(
                Encounter: TestHelpers.FirstFloorOfActOne(TestHelpers.SkirmishEncounterId),
                Commander: new BattleCommanderSetup(commander.UnitDefId, _resumedRun.Commander.CurrentHp, _resumedRun.Commander.MaxHp, EquippedItemIds: []),
                Deck: [.. _resumedRun.Inventory.Deck.Select(c => new BattleDeckCard(c.Definition.Id, c.Loadout.UpgradeLevel, c.Loadout.StartingTier, c.Loadout.Enchantment?.Id, c.Loadout.Gear.EquippedItemIds))],
                RelicIds: [.. _resumedRun.Inventory.Relics.Select(r => r.Id)],
                Mode: BattleModeKind.TacticalClash,
                PulseDurationTicks: BattlePacing.StandardPulseDurationTicks,
                Seed: 1234UL);
            _battle = content.BattleFactory.CreateBattle(setup);

            // The bonuses are measured against the unit's own stats, which are a heavy unit's: at least 130 Max HP and 6 Armor.
            _baseBulwark = content.Catalog.GetUnit(new UnitDefId("aegis_bulwark"));
            Assert.True(_baseBulwark.BaseStats.MaxHp >= 130);
            Assert.True(_baseBulwark.BaseStats.Armor >= 6);
        }
        catch
        {
            _save.Dispose();
            throw;
        }
    }

    public void Dispose() => _save.Dispose();

    [Fact]
    public void TheResumedDeckKeepsEveryCardsUpgradeAndEnchantment()
    {
        Assert.Equal(
            _savedDeck.Select(c => (c.RunCardId, c.CardDefId, c.UpgradeLevel, c.EnchantmentId)),
            _resumedRun.Inventory.Deck.Select(c => (c.RunCardId, c.Definition.Id, c.Loadout.UpgradeLevel, c.Loadout.Enchantment?.Id)));
        Assert.All(_resumedRun.Inventory.Deck, card => Assert.Empty(card.Loadout.Gear.EquippedItemIds));
    }

    [Fact]
    public void TheCardInHandKeepsItsUpgradeAndEnchantment()
    {
        CardSnapshot cardInHand = _battle.GetSnapshot().Deck.Hand[0];

        Assert.Equal(BulwarkCardId, cardInHand.DefId);
        Assert.Equal(1, cardInHand.Loadout.UpgradeLevel);
        Assert.Equal(BastionEnchantmentId, cardInHand.Loadout.EnchantmentId);
    }

    [Fact]
    public void TheUpgradeLowersTheCardsEnergyCostByOne()
    {
        CardSnapshot cardInHand = _battle.GetSnapshot().Deck.Hand[0];

        Assert.Equal(2, cardInHand.Cost.Energy.EffectiveCost); // Base cost 3 reduced by 1 from upgrade
    }

    [Fact]
    public void TheDeployedUnitHasTheUpgradeAndEnchantmentMaxHp()
    {
        UnitSnapshot deployed = DeployTheCardInHand();

        // The Bastion enchantment adds 25 Max HP, so a Max HP above the base plus 25 means the upgrade added some as well.
        Assert.True(
            deployed.Stats.MaxHp > _baseBulwark.BaseStats.MaxHp + 25,
            $"Expected MaxHp > {_baseBulwark.BaseStats.MaxHp + 25}, got {deployed.Stats.MaxHp}.");
    }

    [Fact]
    public void TheDeployedUnitHasMoreArmorThanItsBase()
    {
        UnitSnapshot deployed = DeployTheCardInHand();

        Assert.True(
            deployed.Stats.Armor > _baseBulwark.BaseStats.Armor,
            $"Expected Armor > {_baseBulwark.BaseStats.Armor}, got {deployed.Stats.Armor}.");
    }

    [Fact]
    public void TheDeployedUnitStartsWithTheEnchantmentsShield()
    {
        UnitSnapshot deployed = DeployTheCardInHand();

        Assert.True(
            deployed.Condition.Shield >= 20,
            $"Expected StartingShield >= 20, got {deployed.Condition.Shield}.");
    }

    private UnitSnapshot DeployTheCardInHand()
    {
        CardSnapshot cardInHand = _battle.GetSnapshot().Deck.Hand[0];
        CommandResult played = _battle.Execute(new PlayCardCommand(cardInHand.InstanceId, HexCoord.FromOffset(2, 2)));
        Assert.True(played.Succeeded);
        Assert.True(played.AffectedUnitId.HasValue);

        return Assert.Single(_battle.GetSnapshot().Battlefield.Units, u => u.Id == played.AffectedUnitId);
    }
}
