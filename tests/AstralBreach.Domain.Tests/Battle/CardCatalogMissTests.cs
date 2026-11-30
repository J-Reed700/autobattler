using AstralBreach.Domain.Battle;
using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Tests.Battle;

/// <summary>
/// A unit a card deploys, or an augment a card, an item or an enchantment attaches, that is missing from the battle's
/// catalogs fails without a fault. Content validation keeps it from happening, but card play reports the failure
/// after the card's costs are paid, a known bug CardPlayRefusalTests pins, so the battle keeps it as it is.
/// </summary>
public sealed class CardCatalogMissTests
{
    [Fact]
    public void PinsKnownBugADeployOfAUnitMissingFromTheUnitCatalogPlacesNothing()
    {
        BattleAggregate battle = new BattleBuilder().Build();
        int unitsBefore = battle.GetAliveUnits().Count;

        Unit? unit = battle.DeployUnitFromCard(new UnitDefId("unit_net_missing"), Faction.Player, HexCoord.FromOffset(0, 2), new CardInstanceId(1));

        Assert.Null(unit);
        Assert.Equal(unitsBefore, battle.GetAliveUnits().Count);
    }

    [Fact]
    public void PinsKnownBugAnAttachOfAnAugmentMissingFromTheAugmentCatalogFitsNothing()
    {
        BattleAggregate battle = new BattleBuilder().Build();
        int augmentsBefore = battle.PlayerCommander.AttachedAugments.Count;

        bool attached = battle.AttachAugment(battle.PlayerCommanderId, new AugmentDefId("aug_net_missing"));

        Assert.False(attached);
        Assert.Equal(augmentsBefore, battle.PlayerCommander.AttachedAugments.Count);
    }
}
