using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Content.Stats;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Tests.Combat;

/// <summary>Every way a unit's stats change keeps its health within its maximum, and raises it with a higher maximum.</summary>
public sealed class UnitStatChangeTests
{
    private static Unit Fresh() => new(new UnitId(1), new UnitDefinitionBuilder().Build(), Faction.Player);

    private static ItemDefinition Item(int maxHp) =>
        new(new ItemDefId("item_net_hp"), "Net HP", "", StatBonuses: new StatModifier { MaxHp = maxHp });

    [Fact]
    public void AnItemThatLowersMaxHpCapsCurrentHp()
    {
        Unit unit = Fresh();

        unit.ApplyItem(Item(-30));

        Assert.Equal(70, unit.Stats.MaxHp);
        Assert.Equal(70, unit.CurrentHp);
    }

    [Fact]
    public void AnEnchantmentThatLowersMaxHpCapsCurrentHp()
    {
        Unit unit = Fresh();

        unit.ApplyEnchantmentStats(new CardEnchantmentDefinition(new EnchantmentDefId("ench_net_frail"), "Frail", "", new StatModifier { MaxHp = -40 }));

        Assert.Equal(60, unit.CurrentHp);
    }

    [Fact]
    public void AnItemThatRaisesMaxHpRaisesCurrentHpByTheSameAmount()
    {
        Unit unit = Fresh();

        unit.ApplyItem(Item(25));

        Assert.Equal(125, unit.Stats.MaxHp);
        Assert.Equal(125, unit.CurrentHp);
    }
}
