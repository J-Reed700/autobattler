using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Run;

/// <summary>
/// Taking one thing from the Armory Relay, an offered item, an offered card or a copy of a deck card, which closes it
/// and returns the run to the map; or leaving it with nothing.
/// </summary>
internal static class ArmoryClaims
{
    public static RunChange ClaimGear(RunState state, ItemDefId itemId) => WithArmory(state, armory => armory.GearChoices.Contains(itemId)
        ? RunChange.To((state with { Loadout = state.Loadout.Stashing(itemId) })
            .BackOnMap("Requisitioned Cybernetic Gear module from Armory Relay."))
        : RunChange.Refused(RunOperationError.ItemNotOffered));

    public static RunChange ClaimCard(RunState state, RunContent content, CardDefId cardId) => WithArmory(state, armory =>
        armory.RequisitionCards.Contains(cardId)
            ? RunChange.To(DraftedCards.Joining(state, content, cardId, armory.RequisitionUpgradeLevel)
                .BackOnMap("Drafted high-tier tactical schematic at Armory Relay."))
            : RunChange.Refused(RunOperationError.CardNotOffered));

    /// <summary>The copy keeps the card's upgrade and enchantment, but none of its items.</summary>
    public static RunChange Replicate(RunState state, int runCardId) => WithArmory(state, _ => state.Deck.Find(runCardId) is { } source
        ? RunChange.To((state with { Deck = state.Deck.Replicating(source) })
            .BackOnMap("Replicated a combat schematic at the Armory Relay."))
        : RunChange.Refused(RunOperationError.RunCardNotFound));

    public static RunChange Leave(RunState state) => state.Position.Phase == RunPhase.ArmoryRelay
        ? RunChange.To(state.BackOnMap())
        : RunChange.Refused(RunOperationError.WrongPhase);

    private static RunChange WithArmory(RunState state, Func<ArmoryRelayState, RunChange> claim) =>
        state.Position.Room is ArmoryRoom room ? claim(room.Armory) : RunChange.Refused(RunOperationError.NoActiveArmory);
}
