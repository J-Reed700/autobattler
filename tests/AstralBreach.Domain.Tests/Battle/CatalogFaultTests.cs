using AstralBreach.Domain.Battle;
using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Tests.Combat;

namespace AstralBreach.Domain.Tests.Battle;

/// <summary>
/// Content validation guarantees that every unit and augment a summons, a forge or a unit's tier unlock names is in
/// the battle's catalogs, so a battle asked for one that is missing faults and names it.
/// </summary>
public sealed class CatalogFaultTests
{
    private static readonly UnitDefId MissingUnitId = new("unit_net_missing");
    private static readonly AugmentDefId MissingAugmentId = new("aug_net_missing");

    [Fact]
    public void ASummonsOfAUnitMissingFromTheUnitCatalogIsAFault()
    {
        BattleAggregate battle = new BattleBuilder().Build();

        InvalidOperationException fault = Assert.Throws<InvalidOperationException>(
            () => battle.SummonUnitNear(MissingUnitId, Faction.Player, HexCoord.FromOffset(0, 2)));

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
        UnitDefinition ally = new UnitDefinitionBuilder().Named(allyId, "Net Ally").Build() with { Tier2UnlockTriggerId = MissingAugmentId };
        BattleAggregate battle = new BattleBuilder().WithUnit(ally).Build();
        Unit? unit = battle.DeployUnitFromCard(allyId, Faction.Player, HexCoord.FromOffset(0, 2), new CardInstanceId(1));
        Assert.NotNull(unit);

        InvalidOperationException fault = Assert.Throws<InvalidOperationException>(() => battle.PromoteUnit(unit.Id));

        Assert.Contains($"'{MissingAugmentId}'", fault.Message, StringComparison.Ordinal);
    }
}
