using System.Collections.Immutable;
using AstralBreach.BalanceRunner.Simulation;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.BalanceRunner.Tests.Simulation;

public sealed class RewardRelicPickerTests
{
    private static readonly RewardRelicPools Pools = new(
        Boss: [new RelicDefId("boss_a"), new RelicDefId("boss_b"), new RelicDefId("boss_c")],
        Rare: [new RelicDefId("rare_a"), new RelicDefId("rare_b")]);

    // A seed whose first two draws between two relics differ, so a draw spent in the wrong place changes which relic is picked.
    private static readonly ulong TwoDrawSeed = Enumerable.Range(1, 1000)
        .Select(seed => (ulong)seed)
        .First(seed =>
        {
            var rng = new DeterministicRng(seed);
            return rng.NextInt(2) != rng.NextInt(2);
        });

    [Fact]
    public void ABossRelicTheRunLacksIsPickedBeforeAnyRareOne()
    {
        RelicDefId picked = RewardRelicPicker.Pick([], Pools, "vaelis", fightNumber: 3, new DeterministicRng(5));

        Assert.Equal(Pools.Boss[new DeterministicRng(5).NextInt(Pools.Boss.Length)], picked);
    }

    [Fact]
    public void ABossRelicTheRunOwnsIsNeverPicked()
    {
        RelicDefId picked = RewardRelicPicker.Pick([Pools.Boss[0], Pools.Boss[2]], Pools, "vaelis", fightNumber: 3, new DeterministicRng(5));

        Assert.Equal(Pools.Boss[1], picked);
    }

    [Fact]
    public void ARareRelicTakesTheirPlaceOnceTheRunOwnsEveryBossRelicAndIsTheFirstDrawn()
    {
        RelicDefId picked = RewardRelicPicker.Pick([.. Pools.Boss], Pools, "vaelis", fightNumber: 6, new DeterministicRng(TwoDrawSeed));

        // The boss pool has nothing left to draw from, so it spends none of the generator's draws: the first draw picks the rare relic.
        Assert.Equal(Pools.Rare[new DeterministicRng(TwoDrawSeed).NextInt(Pools.Rare.Length)], picked);
    }

    [Fact]
    public void ARareRelicTheRunOwnsIsNeverPicked()
    {
        RelicDefId picked = RewardRelicPicker.Pick([.. Pools.Boss, Pools.Rare[0]], Pools, "vaelis", fightNumber: 6, new DeterministicRng(5));

        Assert.Equal(Pools.Rare[1], picked);
    }

    [Fact]
    public void ARunOwningEveryBossAndRareRelicIsRefusedWithTheCommanderAndTheFightNamed()
    {
        ImmutableArray<RelicDefId> everything = [.. Pools.Boss, .. Pools.Rare];

        InvalidOperationException error = Assert.Throws<InvalidOperationException>(
            () => RewardRelicPicker.Pick(everything, Pools, "kaelen", fightNumber: 6, new DeterministicRng(5)));

        Assert.Contains("'kaelen'", error.Message, StringComparison.Ordinal);
        Assert.Contains("fight 6", error.Message, StringComparison.Ordinal);
    }
}
