using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Scenes.UI.Armory;

/// <summary>What the armory relay tells its screen, as the screen's public events do.</summary>
/// <param name="ClaimGear">The player pressed CLAIM MODULE on the gear module with this id.</param>
/// <param name="ClaimCard">The player pressed DRAFT SCHEMATIC on the schematic with this id.</param>
/// <param name="ReplicateCard">The player pressed REPLICATE on the deck card with this run card id.</param>
/// <param name="Leave">The player pressed SKIP &amp; DEPART.</param>
internal sealed record ArmoryRelaySignals(
    Action<ItemDefId> ClaimGear,
    Action<CardDefId> ClaimCard,
    Action<RunCardId> ReplicateCard,
    Action Leave);
