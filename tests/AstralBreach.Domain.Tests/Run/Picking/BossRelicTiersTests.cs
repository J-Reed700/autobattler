using System.Collections.Immutable;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run.Picking;

namespace AstralBreach.Domain.Tests.Run.Picking;

public sealed class BossRelicTiersTests
{
    private static readonly ImmutableArray<RelicDefinition> Pool =
    [
        Relic("boss_a", RelicRarity.Boss), Relic("rare_a", RelicRarity.Rare), Relic("common_a", RelicRarity.Common), Relic("starter_a", RelicRarity.Starter), Relic("boss_b", RelicRarity.Boss)
    ];

    [Fact]
    public void TheTiersAreBossThenRareThenAnyNonStarterRelicInPoolOrder()
    {
        ImmutableArray<ImmutableArray<RelicDefinition>> tiers = BossRelicTiers.Unowned(Pool, []);

        Assert.Equal(["boss_a", "boss_b"], Ids(tiers[0]));
        Assert.Equal(["rare_a"], Ids(tiers[1]));
        Assert.Equal(["boss_a", "rare_a", "common_a", "boss_b"], Ids(tiers[2]));
    }

    [Fact]
    public void ARelicTheRunOwnsIsInNoTier()
    {
        ImmutableArray<ImmutableArray<RelicDefinition>> tiers = BossRelicTiers.Unowned(Pool, [new RelicDefId("boss_a"), new RelicDefId("rare_a")]);

        Assert.Equal(["boss_b"], Ids(tiers[0]));
        Assert.Empty(tiers[1]);
        Assert.Equal(["common_a", "boss_b"], Ids(tiers[2]));
    }

    private static string[] Ids(IEnumerable<RelicDefinition> relics) => [.. relics.Select(r => r.Id.Value)];

    private static RelicDefinition Relic(string id, RelicRarity rarity) => new(new RelicDefId(id), id, "", FactionTags.Neutral, Rarity: rarity);
}
