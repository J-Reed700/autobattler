using System.Collections.Immutable;
using AstralBreach.BalanceRunner.Simulation;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.BalanceRunner.Tests.Simulation;

public sealed class RewardRelicPickerTests
{
    private static readonly ImmutableArray<RelicDefinition> Relics =
    [
        Relic("boss_a", RelicRarity.Boss),
        Relic("boss_b", RelicRarity.Boss),
        Relic("boss_c", RelicRarity.Boss),
        Relic("rare_a", RelicRarity.Rare),
        Relic("rare_b", RelicRarity.Rare),
        Relic("common_a", RelicRarity.Common),
        Relic("starter_a", RelicRarity.Starter)
    ];

    private static readonly ImmutableArray<RelicDefId> Boss = Ids(RelicRarity.Boss);
    private static readonly ImmutableArray<RelicDefId> Rare = Ids(RelicRarity.Rare);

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
        RelicDefId picked = RewardRelicPicker.Pick([], Relics, "vaelis", fightNumber: 3, new DeterministicRng(5));

        Assert.Equal(Boss[new DeterministicRng(5).NextInt(Boss.Length)], picked);
    }

    [Fact]
    public void ABossRelicTheRunOwnsIsNeverPicked()
    {
        RelicDefId picked = RewardRelicPicker.Pick([Boss[0], Boss[2]], Relics, "vaelis", fightNumber: 3, new DeterministicRng(5));

        Assert.Equal(Boss[1], picked);
    }

    [Fact]
    public void ARareRelicTakesTheirPlaceOnceTheRunOwnsEveryBossRelicAndIsTheFirstDrawn()
    {
        RelicDefId picked = RewardRelicPicker.Pick([.. Boss], Relics, "vaelis", fightNumber: 6, new DeterministicRng(TwoDrawSeed));

        // The boss tier has nothing left to draw from, so it spends none of the generator's draws: the first draw picks the rare relic.
        Assert.Equal(Rare[new DeterministicRng(TwoDrawSeed).NextInt(Rare.Length)], picked);
    }

    [Fact]
    public void ARareRelicTheRunOwnsIsNeverPicked()
    {
        RelicDefId picked = RewardRelicPicker.Pick([.. Boss, Rare[0]], Relics, "vaelis", fightNumber: 6, new DeterministicRng(5));

        Assert.Equal(Rare[1], picked);
    }

    [Fact]
    public void ANonStarterRelicIsPickedOnceTheRunOwnsEveryBossAndRareRelic()
    {
        RelicDefId picked = RewardRelicPicker.Pick([.. Boss, .. Rare], Relics, "vaelis", fightNumber: 9, new DeterministicRng(5));

        Assert.Equal(new RelicDefId("common_a"), picked);
    }

    [Fact]
    public void ARunOwningEveryRelicABossCanOfferIsRefusedWithTheCommanderAndTheFightNamed()
    {
        ImmutableArray<RelicDefId> everything = [.. Boss, .. Rare, new RelicDefId("common_a")];

        InvalidOperationException error = Assert.Throws<InvalidOperationException>(
            () => RewardRelicPicker.Pick(everything, Relics, "kaelen", fightNumber: 6, new DeterministicRng(5)));

        Assert.Contains("'kaelen'", error.Message, StringComparison.Ordinal);
        Assert.Contains("fight 6", error.Message, StringComparison.Ordinal);
    }

    private static RelicDefinition Relic(string id, RelicRarity rarity) => new(new RelicDefId(id), id, "", FactionTags.Neutral, Rarity: rarity);

    private static ImmutableArray<RelicDefId> Ids(RelicRarity rarity) => [.. Relics.Where(r => r.Rarity == rarity).Select(r => r.Id)];
}
