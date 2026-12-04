using AstralBreach.Application.Commands;
using AstralBreach.Application.Services;
using AstralBreach.Application.Snapshots;
using AstralBreach.Application.Tests.Persistence;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;

namespace AstralBreach.Application.Tests.Sessions;

/// <summary>
/// Items equipped on the commander and on a unit card in a run, carried into a battle: they show in the units' loadouts and
/// add their stats, shield and mana.
/// </summary>
public sealed class EquippedItemsInBattleTests : IClassFixture<RealContentFixture>, IDisposable
{
    private static readonly CommanderDefId VaelisId = new("vaelis");
    private static readonly CardDefId BulwarkCardId = new("card_aegis_bulwark");
    private static readonly ItemDefId AegisCoreId = new("item_aegis_core"); // +25 MaxHp, 25 StartingShield
    private static readonly ItemDefId ManaPrismId = new("item_mana_prism"); // +5.0 ManaRegen, 50% StartingMana
    private static readonly ItemDefId ThornsCarapaceId = new("item_thorns_carapace"); // +30 MaxHp, +4 Armor, 6 Thorns

    private readonly RealContentFixture _content;
    private readonly RunSaveFile _save = new();
    private readonly IReadOnlyList<ItemDefId> _stashOnceEquipped;
    private readonly BattleSession _battle;
    private readonly BattleSnapshot _opening;

    public EquippedItemsInBattleTests(RealContentFixture content)
    {
        try
        {
            _content = content;
            content.StartRun(_save.Repository, seed: 314159UL);

            // The deck is six Bulwark cards, all drawn into the opening hand, so the card that carries items is in it.
            List<RunCardEntry> deck = [.. Enumerable.Range(1, 6).Select(static i => RunCardEntry.Joining(new RunCardId(i), BulwarkCardId, upgradeLevel: 0))];
            TestHelpers.SaveEditedRun(_save.Repository, m => m with
            {
                Deck = new RunDeck([.. deck], NextRunCardId: new RunCardId(deck.Count + 1)),
                Loadout = m.Loadout with { ItemStash = [AegisCoreId, ManaPrismId, ThornsCarapaceId], CommanderItems = [] },
            });

            RunSession session = content.Resume(_save.Repository);
            Assert.Equal(RunOperationError.None, session.EquipItemOnCommander(AegisCoreId).Error);
            Assert.Equal(RunOperationError.None, session.EquipItemOnCard(deck[0].RunCardId, ManaPrismId).Error);
            Assert.Equal(RunOperationError.None, session.EquipItemOnCard(deck[0].RunCardId, ThornsCarapaceId).Error);
            _stashOnceEquipped = session.GetSnapshot().Inventory.ItemStash;

            Assert.Equal(RunOperationError.None, session.SelectMapNode(session.GetSnapshot().Map.Route.ReachableNodeIds[0]).Error);
            Assert.NotNull(session.ActiveBattle);
            _battle = session.ActiveBattle;
            _opening = _battle.GetSnapshot();
        }
        catch
        {
            _save.Dispose();
            throw;
        }
    }

    public void Dispose() => _save.Dispose();

    [Fact]
    public void EquippingEveryItemEmptiesTheStash()
    {
        Assert.Empty(_stashOnceEquipped);
    }

    [Fact]
    public void TheCommanderEntersBattleWithItsItem()
    {
        UnitSnapshot commander = OpeningCommander();

        Assert.NotNull(commander.Loadout.EquippedItemIds);
        Assert.Contains(AegisCoreId, commander.Loadout.EquippedItemIds);
        Assert.Equal([AegisCoreId], commander.Loadout.EquippedItemIds);
    }

    [Fact]
    public void TheCommanderGainsTheItemsMaxHp()
    {
        // The battle takes the run's Max HP for the commander, and the item's bonus goes on top of it.
        UnitDefinition baseCommander = _content.Catalog.GetUnit(_content.Catalog.GetCommander(VaelisId).UnitDefId);

        Assert.Equal(baseCommander.BaseStats.MaxHp + 25, OpeningCommander().Stats.MaxHp);
    }

    [Fact]
    public void TheCommanderStartsWithTheItemsShield()
    {
        UnitSnapshot commander = OpeningCommander();

        Assert.True(commander.Condition.Shield >= 25, $"Expected Commander Shield >= 25, got {commander.Condition.Shield}.");
    }

    [Fact]
    public void TheOpeningHandHoldsTheCardCarryingBothItems()
    {
        CardSnapshot equippedCard = Assert.Single(
            _opening.Deck.Hand,
            c => c.Loadout.EquippedItemIds is { Count: 2 });

        Assert.Equal([ManaPrismId, ThornsCarapaceId], equippedCard.Loadout.EquippedItemIds);
    }

    [Fact]
    public void TheDeployedUnitGainsTheItemsMaxHp()
    {
        Assert.Equal(BaseBulwark().BaseStats.MaxHp + 30, DeployEquippedCard().Stats.MaxHp);
    }

    [Fact]
    public void TheDeployedUnitGainsTheItemsArmor()
    {
        Assert.Equal(BaseBulwark().BaseStats.Armor + 4, DeployEquippedCard().Stats.Armor);
    }

    [Fact]
    public void TheDeployedUnitGainsTheItemsThorns()
    {
        Assert.Equal(6, DeployEquippedCard().Stats.ThornsDamage);
    }

    [Fact]
    public void TheDeployedUnitStartsWithHalfItsMana()
    {
        UnitSnapshot deployed = DeployEquippedCard();

        Assert.Equal(BaseBulwark().BaseStats.Mana.Max * 0.50, deployed.Condition.Mana, precision: 6);
    }

    [Fact]
    public void TheDeployedUnitKeepsBothItsItems()
    {
        UnitSnapshot deployed = DeployEquippedCard();

        Assert.Equal(6, deployed.Stats.ThornsDamage);
        Assert.Equal([ManaPrismId, ThornsCarapaceId], deployed.Loadout.EquippedItemIds);
    }

    private UnitSnapshot OpeningCommander() =>
        Assert.Single(_opening.Battlefield.Units, u => u.Profile.UnitClass == UnitClass.Commander);

    private UnitDefinition BaseBulwark() => _content.Catalog.GetUnit(new UnitDefId("aegis_bulwark"));

    private UnitSnapshot DeployEquippedCard()
    {
        CardSnapshot equippedCard = Assert.Single(_opening.Deck.Hand, c => c.Loadout.EquippedItemIds is { Count: 2 });
        CommandResult played = _battle.Execute(new PlayCardCommand(equippedCard.InstanceId, HexCoord.FromOffset(1, 2)));
        Assert.True(played.Succeeded);

        UnitId deployedId = played.AffectedUnitId!.Value;
        return Assert.Single(_battle.GetSnapshot().Battlefield.Units, u => u.Id == deployedId);
    }
}
