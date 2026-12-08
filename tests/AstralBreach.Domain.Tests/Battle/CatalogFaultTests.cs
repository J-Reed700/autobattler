using AstralBreach.Domain.Battle;
using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Tests.Combat;

namespace AstralBreach.Domain.Tests.Battle;

/// <summary>
/// Content validation guarantees that every unit and augment a card, an item, a summons, a forge or a unit's tier
/// unlock names is in the battle's catalogs, so a battle asked for one that is missing faults, names it and places or
/// fits nothing.
/// </summary>
public sealed class CatalogFaultTests
{
    private static readonly UnitDefId MissingUnitId = new("unit_net_missing");
    private static readonly AugmentDefId MissingAugmentId = new("aug_net_missing");

    [Fact]
    public void ADeployOfAUnitMissingFromTheUnitCatalogIsAFault()
    {
        BattleAggregate battle = new BattleBuilder().Build();
        int unitsBefore = battle.GetAliveUnits().Count;

        InvalidOperationException fault = Assert.Throws<InvalidOperationException>(
            () => battle.TryDeployUnitFromCard(MissingUnitId, Faction.Player, HexCoord.FromOffset(0, 2), new CardInstanceId(1), DeployedCardLoadouts.Plain));

        Assert.Contains($"'{MissingUnitId}'", fault.Message, StringComparison.Ordinal);
        Assert.Equal(unitsBefore, battle.GetAliveUnits().Count);
    }

    [Fact]
    public void AnAttachOfAnAugmentMissingFromTheAugmentCatalogIsAFault()
    {
        BattleAggregate battle = new BattleBuilder().Build();
        int augmentsBefore = battle.PlayerCommander.AttachedAugments.Count;

        InvalidOperationException fault = Assert.Throws<InvalidOperationException>(
            () => battle.TryAttachAugment(battle.PlayerCommanderId, MissingAugmentId));

        Assert.Contains($"'{MissingAugmentId}'", fault.Message, StringComparison.Ordinal);
        Assert.Equal(augmentsBefore, battle.PlayerCommander.AttachedAugments.Count);
    }

    [Fact]
    public void AnItemGrantingAnAugmentMissingFromTheAugmentCatalogIsAFaultWhenTheCommanderTakesTheField()
    {
        var item = new ItemDefinition(new ItemDefId("item_net_missing_augment"), "Net Item", string.Empty, Opening: new LoadoutOpening(GrantedAugmentId: MissingAugmentId));

        InvalidOperationException fault = Assert.Throws<InvalidOperationException>(() => new BattleBuilder().WithCommanderItem(item).Build());

        Assert.Contains($"'{MissingAugmentId}'", fault.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void ASummonsOfAUnitMissingFromTheUnitCatalogIsAFault()
    {
        BattleAggregate battle = new BattleBuilder().Build();

        InvalidOperationException fault = Assert.Throws<InvalidOperationException>(
            () => battle.TrySummonUnitNear(MissingUnitId, Faction.Player, HexCoord.FromOffset(0, 2)));

        Assert.Contains($"'{MissingUnitId}'", fault.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void AConstructMissingFromTheUnitCatalogIsAFaultWhenFirstForged()
    {
        BattleAggregate battle = new BattleBuilder().Build();

        InvalidOperationException fault = Assert.Throws<InvalidOperationException>(
            () => battle.ForgeConstruct(MissingUnitId, attackBonus: 0, hpBonus: 0, shieldBonus: 0));

        Assert.Contains($"'{MissingUnitId}'", fault.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void ATier2UnlockMissingFromTheAugmentCatalogIsAFaultWhenTheUnitIsPromoted()
    {
        UnitDefId allyId = new("unit_net_ally");
        UnitDefinition ally = new UnitDefinitionBuilder().Named(allyId, "Net Ally").UnlockingAtTier2(MissingAugmentId).Build();
        BattleAggregate battle = new BattleBuilder().WithUnit(ally).Build();
        Unit? unit = battle.TryDeployUnitFromCard(allyId, Faction.Player, HexCoord.FromOffset(0, 2), new CardInstanceId(1), DeployedCardLoadouts.Plain);
        Assert.NotNull(unit);

        InvalidOperationException fault = Assert.Throws<InvalidOperationException>(() => battle.TryPromoteUnit(unit.Id));

        Assert.Contains($"'{MissingAugmentId}'", fault.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void ATier2UnlockTheCatalogLacksForTheUnitsArchetypeIsAFaultWhenTheUnitIsPromoted()
    {
        UnitDefId allyId = new("unit_net_ally");
        BattleAggregate battle = new BattleBuilder().WithUnit(new UnitDefinitionBuilder().Named(allyId, "Net Ally").Build()).Build();
        Unit? unit = battle.TryDeployUnitFromCard(allyId, Faction.Player, HexCoord.FromOffset(0, 2), new CardInstanceId(1), DeployedCardLoadouts.Plain);
        Assert.NotNull(unit);

        InvalidOperationException fault = Assert.Throws<InvalidOperationException>(() => battle.TryPromoteUnit(unit.Id));

        Assert.Contains("tier 2 unlock", fault.Message, StringComparison.Ordinal);
    }
}
