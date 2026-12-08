using System.Collections.Immutable;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;

namespace AstralBreach.Domain.Tests.Run.Restore;

/// <summary>One case per clause in RunRewardRules: what a won battle drops, and which of its spoils can be claimed.</summary>
public sealed class RunRewardRulesTests
{
    private static readonly ImmutableArray<RestoreCase> Cases =
    [
        RestoreCase.OnMap("upgrade levels not one per card choice", $"Saved reward has 1 upgrade levels for {RestoreFixture.Reward.CardDraft.Choices.Count} card choices.",
            static () => RestoreFixture.AtReward(static reward => reward with { CardDraft = reward.CardDraft with { UpgradeLevels = [0] } })),
        RestoreCase.OnMap("starting tiers fewer than card choices", $"Saved reward has 1 starting tiers for {RestoreFixture.Reward.CardDraft.Choices.Count} card choices.",
            static () => RestoreFixture.AtReward(static reward => reward with { CardDraft = reward.CardDraft with { StartingTiers = [PromotionTiers.Base] } })),
        RestoreCase.OnMap("starting tiers more than card choices", $"Saved reward has {RestoreFixture.Reward.CardDraft.Choices.Count + 1} starting tiers for {RestoreFixture.Reward.CardDraft.Choices.Count} card choices.",
            static () => RestoreFixture.AtReward(static reward => reward with { CardDraft = reward.CardDraft with { StartingTiers = [.. reward.CardDraft.StartingTiers, PromotionTiers.Base] } })),
        RestoreCase.OnMap("reward taking Salvage away", "Saved reward pays -1 Salvage; a reward never takes Salvage away.",
            static () => RestoreFixture.AtReward(static reward => reward with { SalvageReward = -1 })),
        RestoreCase.OnMap("both spoils allowed off an apex", $"Saved reward allows both major spoils after a battle on node {RestoreFixture.NodeOf(MapNodeType.Skirmish).Id}, which is not an apex.",
            static () => RestoreFixture.AtReward(static reward => reward with { MajorSpoils = reward.MajorSpoils with { AllowBoth = true } })),
        RestoreCase.OnMap("both spoils refused on an apex", $"Saved reward refuses both major spoils after a battle on apex node {RestoreFixture.ApexElite.Id}.",
            static () => WithMajorSpoils(RestoreFixture.AtApexReward(), static spoils => spoils with { AllowBoth = false, ItemClaimed = false })),
        RestoreCase.OnMap("card claimed but none dropped", "Saved reward has its card claimed but dropped none.",
            static () => RestoreFixture.AtReward(static reward => reward with { CardDraft = new CardDraft([], [], [], Claimed: true) })),
        RestoreCase.OnMap("relic claimed but none dropped", "Saved reward has its relic claimed but dropped none.",
            static () => RestoreFixture.AtReward(static reward => reward with { MajorSpoils = reward.MajorSpoils with { Relic = null, RelicClaimed = true } })),
        RestoreCase.OnMap("item claimed but none dropped", "Saved reward has its item claimed but dropped none.",
            static () => RestoreFixture.AtReward(static reward => reward with { MajorSpoils = reward.MajorSpoils with { Item = null, ItemClaimed = true } })),
        RestoreCase.OnMap("relic and item both claimed when one was allowed", "Saved reward has both its relic and its item claimed, but only one of them was allowed.",
            static () => WithMajorSpoils(RestoreFixture.AtEliteReward(), static spoils => spoils with { RelicClaimed = true, ItemClaimed = true }))
    ];

    public static TheoryData<string> CaseNames() => new(Cases.Select(static c => c.Name));

    [Theory]
    [MemberData(nameof(CaseNames))]
    public void TheRestoreRefusesAStateNoRunReaches(string caseName) => Cases.Single(c => c.Name == caseName).AssertRefused();

    /// <summary><paramref name="memento"/> with the major spoils of its pending reward changed.</summary>
    private static RunMemento WithMajorSpoils(RunMemento memento, Func<MajorSpoils, MajorSpoils> change) =>
        memento.WithRoom(room => room with { PendingReward = room.PendingReward! with { MajorSpoils = change(room.PendingReward.MajorSpoils) } });
}
