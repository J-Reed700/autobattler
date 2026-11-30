using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Run;

public sealed record ArmoryRelayState(
    IReadOnlyList<ItemDefId> GearChoices,
    IReadOnlyList<CardDefId> RequisitionCards,
    int RequisitionUpgradeLevel = 0);
