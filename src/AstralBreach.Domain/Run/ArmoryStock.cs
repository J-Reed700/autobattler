using System.Collections.Immutable;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Deck;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run.Picking;

namespace AstralBreach.Domain.Run;

/// <summary>
/// What the Armory Relay offers when it is entered: distinct items leaning rare, and cards drawn at elite odds without
/// moving the rare pity. From act 2 on its cards come upgraded and the first is heroic when one can be.
/// </summary>
internal static class ArmoryStock
{
    private const ulong ArmorySalt = 0x3C6EF372FE94F82BUL;
    private const int GearChoiceCount = 2;
    private const int CardChoiceCount = 3;

    /// <summary>From this act on, the armory's cards come upgraded and lead with a heroic card.</summary>
    private const int UpgradedCardsFromAct = 2;

    /// <summary>From this act on, the armory's items lean mythic.</summary>
    private const int MythicGearFromAct = 3;

    public static (RunState State, RunRoom Room) Open(RunState state, RunContent content)
    {
        (RunState stepped, DeterministicRng rng) = state.Step(ArmorySalt);
        int actNumber = stepped.ActNumber;
        ImmutableArray<ItemDefId> gear = Gear(content.ItemPool, rng, actNumber);
        bool upgraded = actNumber >= UpgradedCardsFromAct;
        CardPicks cards = RewardCardPicks.Pick(
            RunPickers.CardOffers(stepped, rng),
            content.CardPool,
            new RewardCardDraw(CardChoiceCount, EliteOdds: true, HeroicFirst: upgraded, TracksPity: false));
        var armory = new ArmoryRelayState(
            gear,
            [.. cards.Cards.Select(static card => card.Id)],
            upgraded ? CardInstance.UpgradedLevel : 0);
        return (stepped with { Offers = cards.History }, new ArmoryRoom(armory));
    }

    private static ImmutableArray<ItemDefId> Gear(ImmutableArray<ItemDefinition> itemPool, DeterministicRng rng, int actNumber)
    {
        var remaining = new List<ItemDefinition>(itemPool);
        int gearCount = Math.Min(GearChoiceCount, remaining.Count);
        var draw = new ItemDraw(AlwaysPreferHighRarity: true, actNumber, BoostMythic: actNumber >= MythicGearFromAct);
        ImmutableArray<ItemDefId>.Builder gear = ImmutableArray.CreateBuilder<ItemDefId>(gearCount);
        for (int i = 0; i < gearCount && remaining.Count > 0; i++)
        {
            ItemDefId picked = ItemPicker.PickWeighted(remaining, rng, draw).Id;
            gear.Add(picked);
            remaining.RemoveAll(item => item.Id == picked);
        }

        return gear.ToImmutable();
    }
}
