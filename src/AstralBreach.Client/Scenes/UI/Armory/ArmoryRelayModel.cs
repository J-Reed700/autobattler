namespace AstralBreach.Client.Scenes.UI.Armory;

/// <summary>What the armory relay shows besides the run's own readouts: the deck's size, and its three tabs' offers.</summary>
/// <param name="DeckCount">The deck's size, as the top bar's DECK readout shows it.</param>
/// <param name="Gear">The gear modules on offer, in the armory's order; none without an armory.</param>
/// <param name="Requisitions">The schematics on offer, in the armory's order; none without an armory.</param>
/// <param name="Replicate">The deck cards the replicate tab lists.</param>
internal sealed record ArmoryRelayModel(
    string DeckCount,
    IReadOnlyList<ArmoryGearModel> Gear,
    IReadOnlyList<ArmoryRequisitionModel> Requisitions,
    ArmoryReplicateModel Replicate);
