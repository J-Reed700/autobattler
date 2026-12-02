using AstralBreach.Domain.Battle;
using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Content.Stats;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Tests.Battle;

/// <summary>The stats an augment adds reach the unit it is attached to.</summary>
public sealed class AugmentStatsTests
{
    private static readonly AugmentDefId OpticId = new("aug_net_optic");

    /// <summary>The armaments that add a hex of range add it as they are attached.</summary>
    [Fact]
    public void AnAttachedAugmentsRangeReachesItsUnit()
    {
        var optic = new TriggerDefinition(
            OpticId,
            "Net Optic",
            "",
            new TriggerReaction("", TriggerPriority.Augment, false, false, []),
            new TriggerAttachment(StatBonuses: new StatModifier { Range = 1 }));
        BattleAggregate battle = new BattleBuilder().WithAugment(OpticId, optic).Build();
        Unit enemy = Assert.Single(battle.GetAliveUnits(Faction.Enemy));
        int range = enemy.Stats.Range;

        Assert.True(battle.AttachAugment(enemy.Id, OpticId));

        Assert.Equal(range + 1, enemy.Stats.Range);
    }
}
