using System.Collections.Immutable;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;

namespace AstralBreach.Domain.Tests.Run.Restore;

/// <summary>
/// The rule in RunUpgradeLevelRules, for each place a run holds a card's upgrade level: the card rules throw on any
/// level but 0 and <see cref="CardUpgradeLevel.Upgraded"/>, so the restore refuses one before they see it.
/// </summary>
public sealed class RunUpgradeLevelRulesTests
{
    private static readonly ImmutableArray<(string Name, string Holder, Func<int, RunMemento> AtLevel)> Holders =
    [
        ("deck card", $"deck card {RunCardId.First}", static level => RestoreFixture.StartedWithFirstCard(card => card with { UpgradeLevel = level })),
        ("reward card choice", "reward card choice 1", static level => RestoreFixture.AtReward(reward => reward with
        {
            CardDraft = reward.CardDraft with { UpgradeLevels = [reward.CardDraft.UpgradeLevels[0], level, .. reward.CardDraft.UpgradeLevels.Skip(2)] }
        })),
        ("Void Market card offer", "Void Market card offer 0", static level => RestoreFixture.AtShop(shop => shop with
        {
            Cards = [shop.Cards[0] with { UpgradeLevel = level }, .. shop.Cards.Skip(1)]
        })),
        ("armory requisition", "armory requisition", static level => RestoreFixture.AtArmory().WithRoom(room => room with { Stops = room.Stops with { Armory = RestoreFixture.Armory with { RequisitionUpgradeLevel = level } } }))
    ];

    public static TheoryData<string, int> Cases()
    {
        var cases = new TheoryData<string, int>();
        foreach ((string name, _, _) in Holders)
        {
            cases.Add(name, -1);
            cases.Add(name, CardUpgradeLevel.Upgraded + 1);
        }

        return cases;
    }

    [Theory]
    [MemberData(nameof(Cases))]
    public void TheRestoreRefusesACardAtALevelTheCardRulesDoNotHave(string holderName, int level)
    {
        (_, string holder, Func<int, RunMemento> atLevel) = Holders.Single(h => h.Name == holderName);

        RestoreCase.OnMap(holderName, $"Saved {holder} is at upgrade level {level};", () => atLevel(level)).AssertRefused();
    }
}
