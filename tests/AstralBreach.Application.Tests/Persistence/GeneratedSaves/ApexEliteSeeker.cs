using AstralBreach.Application.Services;
using AstralBreach.Application.Snapshots;
using AstralBreach.Application.Tests.GoldenMaster;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Tests.Persistence.GeneratedSaves;

/// <summary>
/// Only Overclocked (apex) elites grant a reward that allows both major spoils, and the golden master's
/// <see cref="RunPolicy"/> rarely chooses one, so a run that seeks them travels to any it can reach once the policy has
/// nothing to equip.
/// </summary>
internal static class ApexEliteSeeker
{
    /// <returns>The action taken, or null when the run can't travel to an apex elite now.</returns>
    public static string? TryEnter(RunSession session, RunSnapshot snapshot)
    {
        ArgumentNullException.ThrowIfNull(session);
        ArgumentNullException.ThrowIfNull(snapshot);
        if (snapshot.Phase != RunPhase.MapNavigation || snapshot.Inventory.ItemStash.Count > 0)
        {
            return null;
        }

        MapNodeSnapshot? apex = snapshot.Map.Route.ReachableNodeIds
            .Select(snapshot.Map.GetNode)
            .FirstOrDefault(static node => node.Threat.Modifier == SectorModifier.Overclocked);
        return apex is null ? null : RunPolicy.Do(session.SelectMapNode(apex.Id), "travel to apex elite");
    }
}
