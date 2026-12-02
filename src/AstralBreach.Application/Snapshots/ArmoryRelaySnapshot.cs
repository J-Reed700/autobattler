using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Snapshots;

/// <summary>What an Armory Relay offers: gear to draft, and cards to requisition, each at the upgrade level it comes with.</summary>
public sealed record ArmoryRelaySnapshot(
    IReadOnlyList<ItemDefId> GearChoices,
    IReadOnlyList<OfferedCardSnapshot> RequisitionCards);
