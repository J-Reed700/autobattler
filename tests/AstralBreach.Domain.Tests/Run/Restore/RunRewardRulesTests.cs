using System.Collections.Immutable;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Tests.Run.Restore;

/// <summary>One case per clause in RunRewardRules: what a won battle drops, and which of its spoils can be claimed.</summary>
public sealed class RunRewardRulesTests
{
    private static readonly ImmutableArray<RestoreCase> Cases =
    [
        RestoreCase.OnMap("upgrade levels not one per card choice", $"Saved reward has 1 upgrade levels for {RestoreFixture.Reward.CardChoices.Count} card choices.",
            static () => RestoreFixture.AtReward(static reward => reward with { CardUpgradeLevels = [0] })),
        RestoreCase.OnMap("reward taking Salvage away", "Saved reward pays -1 Salvage; a reward never takes Salvage away.",
            static () => RestoreFixture.AtReward(static reward => reward with { SalvageReward = -1 })),
        RestoreCase.OnMap("both spoils allowed off an apex", $"Saved reward allows both major spoils after a battle on node {RestoreFixture.NodeOf(MapNodeType.Skirmish).Id}, which is not an apex.",
            static () => RestoreFixture.AtReward(static reward => reward with { AllowBothMajorSpoils = true })),
        RestoreCase.OnMap("both spoils refused on an apex", $"Saved reward refuses both major spoils after a battle on apex node {RestoreFixture.ApexElite.Id}.",
            static () => RestoreFixture.AtApexReward() with
            {
                PendingReward = RestoreFixture.AtApexReward().PendingReward! with { AllowBothMajorSpoils = false, ItemClaimed = false }
            }),
        RestoreCase.OnMap("card claimed but none dropped", "Saved reward has its card claimed but dropped none.",
            static () => RestoreFixture.AtReward(static reward => reward with { CardChoices = [], CardUpgradeLevels = [], CardClaimed = true })),
        RestoreCase.OnMap("relic claimed but none dropped", "Saved reward has its relic claimed but dropped none.",
            static () => RestoreFixture.AtReward(static reward => reward with { RelicReward = null, RelicClaimed = true })),
        RestoreCase.OnMap("item claimed but none dropped", "Saved reward has its item claimed but dropped none.",
            static () => RestoreFixture.AtReward(static reward => reward with { ItemReward = null, ItemClaimed = true })),
        RestoreCase.OnMap("cosmetic claimed but none dropped", "Saved reward has its cosmetic claimed but dropped none.",
            static () => RestoreFixture.AtReward(static reward => reward with { CosmeticReward = null, CosmeticClaimed = true })),
        RestoreCase.OnMap("relic and item both claimed when one was allowed", "Saved reward has both its relic and its item claimed, but only one of them was allowed.",
            static () => RestoreFixture.AtEliteReward() with
            {
                PendingReward = RestoreFixture.AtEliteReward().PendingReward! with { RelicClaimed = true, ItemClaimed = true }
            })
    ];

    public static TheoryData<string> CaseNames() => new(Cases.Select(static c => c.Name));

    [Theory]
    [MemberData(nameof(CaseNames))]
    public void TheRestoreRefusesAStateNoRunReaches(string caseName) => Cases.Single(c => c.Name == caseName).AssertRefused();
}
