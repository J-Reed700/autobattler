using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;

namespace AstralBreach.Infrastructure.Persistence.RunSaves;

/// <summary>
/// Save-file shape of an open Armory Relay (<see cref="ArmoryRelayState"/>).
/// </summary>
internal sealed class ArmoryRelayDto
{
    public required IReadOnlyList<ItemDefId> GearChoices { get; init; }
    public required IReadOnlyList<CardDefId> RequisitionCards { get; init; }
    public required int RequisitionUpgradeLevel { get; init; }
    public required IReadOnlyList<int> RequisitionStartingTiers { get; init; }

    public static ArmoryRelayDto FromDomain(ArmoryRelayState armory)
    {
        ArgumentNullException.ThrowIfNull(armory);
        return new ArmoryRelayDto
        {
            GearChoices = armory.GearChoices,
            RequisitionCards = armory.RequisitionCards,
            RequisitionUpgradeLevel = armory.RequisitionUpgradeLevel,
            RequisitionStartingTiers = armory.RequisitionStartingTiers
        };
    }

    public ArmoryRelayState ToDomain() => new(GearChoices, RequisitionCards, RequisitionUpgradeLevel, RequisitionStartingTiers);
}
