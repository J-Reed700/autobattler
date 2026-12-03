using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;
using AstralBreach.Domain.Tests.Run;
using AstralBreach.Domain.Tests.Run.Restore;

namespace AstralBreach.Domain.Tests.Systems;

public sealed class ItemSlotTests
{
    [Fact]
    public void RunAggregateEnforcesMaxTwoItemsPerTargetAndReturnsItemsToStashOnShopRemoval()
    {
        ItemDefId item1 = RestoreContent.Items[0].Id;
        ItemDefId item2 = RestoreContent.Items[1].Id;
        ItemDefId item3 = RestoreContent.Items[2].Id;

        // A run played to the Void Market, holding a stash to equip from.
        RunMemento atShop = RestoreFixture.AtShop().WithLoadout(loadout => loadout with { ItemStash = [item1, item2, item3, item1, item2, item3] });
        RunAggregate run = RestoreFixture.Restore(atShop, RestoreFixture.Map);

        RunCardId unitRunCardId = run.Deck.First(static card => card.CardDefId == RestoreContent.StarterUnit).RunCardId;
        RunCardId orderRunCardId = run.Deck.First(static card => card.CardDefId == RestoreContent.StarterOrder).RunCardId;

        // Order cards cannot equip items.
        Assert.Equal(RunOperationError.CardCannotEquipItems, run.EquipItemOnCard(orderRunCardId, item1));

        // Unit card accepts up to MaxItemsPerUnit (2), rejects 3rd.
        Assert.Equal(RunOperationError.None, run.EquipItemOnCard(unitRunCardId, item1));
        Assert.Equal(RunOperationError.None, run.EquipItemOnCard(unitRunCardId, item2));
        Assert.Equal(RunOperationError.ItemSlotsFull, run.EquipItemOnCard(unitRunCardId, item3));
        Assert.Equal(2, run.Deck.Single(card => card.RunCardId == unitRunCardId).EquippedItemIds.Count);

        // Commander also enforces MaxItemsPerUnit (2), rejects 3rd.
        Assert.Equal(RunOperationError.None, run.EquipItemOnCommander(item1));
        Assert.Equal(RunOperationError.None, run.EquipItemOnCommander(item2));
        Assert.Equal(RunOperationError.ItemSlotsFull, run.EquipItemOnCommander(item3));
        Assert.Equal(2, run.CommanderEquippedItemIds.Count);

        // Removing the equipped Unit card at VoidMarket returns both its items to ItemStash!
        int stashBeforeRemoval = run.ItemStash.Count;
        Assert.Equal(RunOperationError.None, run.RemoveCardAtShop(unitRunCardId));
        Assert.Equal(stashBeforeRemoval + 2, run.ItemStash.Count);
        Assert.Contains(item1, run.ItemStash);
        Assert.Contains(item2, run.ItemStash);
    }
}
