using AstralBreach.Application.Services;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.BalanceRunner.Progression;

/// <summary>A commander's deck, relics, Max HP and items as they stand in one act of a run.</summary>
internal sealed record ProgressionProfile(
    IReadOnlyList<BattleDeckCard> Deck,
    IReadOnlyList<RelicDefId> RelicIds,
    int CommanderMaxHp,
    IReadOnlyList<ItemDefId> CommanderEquippedItemIds)
{
    /// <summary>The battle of this profile's commander, at full HP, against <paramref name="encounter"/>.</summary>
    public BattleRunRequest RequestFor(BattleEncounterSetup encounter, UnitDefId commanderUnitId, BattleModeKind mode, ulong seed) =>
        new(
            Encounter: encounter,
            Commander: new BattleCommanderSetup(commanderUnitId, CommanderMaxHp, CommanderMaxHp, CommanderEquippedItemIds),
            Deck: Deck,
            RelicIds: RelicIds,
            Mode: mode,
            Seed: seed);

    /// <summary>This profile with <paramref name="copies"/> unmodified copies of <paramref name="cardId"/> added to its deck.</summary>
    public ProgressionProfile WithInjectedCopies(CardDefId cardId, int copies)
    {
        List<BattleDeckCard> deck = new(Deck.Count + copies);
        deck.AddRange(Deck);

        for (int i = 0; i < copies; i++)
        {
            deck.Add(BattleDeckCard.Unmodified(cardId));
        }

        return this with { Deck = deck };
    }
}
