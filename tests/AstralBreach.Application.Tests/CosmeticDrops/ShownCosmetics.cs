using System.Collections;
using System.Reflection;
using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Tests.CosmeticDrops;

/// <summary>
/// Every cosmetic the run's rooms and screens show the player (<see cref="RunPhaseStateSnapshot"/>), wherever it sits.
/// The search reads every member of each snapshot record and every element of each list, so a cosmetic shown in a new
/// place is found without these tests knowing the place.
/// </summary>
internal static class ShownCosmetics
{
    private static readonly string SnapshotNamespace = typeof(RunSnapshot).Namespace!;

    public static IReadOnlyList<CosmeticDefId> In(RunSnapshot snapshot)
    {
        ArgumentNullException.ThrowIfNull(snapshot);
        var found = new List<CosmeticDefId>();
        Search(snapshot.PhaseState, found);
        return found;
    }

    private static void Search(object? value, List<CosmeticDefId> found)
    {
        switch (value)
        {
            case null or string:
                return;
            case CosmeticDefId cosmetic:
                found.Add(cosmetic);
                return;
            case HeroCosmeticDefinition definition:
                found.Add(definition.Id);
                return;
            case IEnumerable elements:
                foreach (object? element in elements)
                {
                    Search(element, found);
                }

                return;
        }

        if (HasMembersToSearch(value.GetType()))
        {
            foreach (PropertyInfo member in value.GetType().GetProperties(BindingFlags.Public | BindingFlags.Instance))
            {
                Search(member.GetIndexParameters().Length == 0 ? member.GetValue(value) : null, found);
            }
        }
    }

    private static bool HasMembersToSearch(Type type) =>
        type.Namespace == SnapshotNamespace || (type.IsGenericType && type.GetGenericTypeDefinition() == typeof(KeyValuePair<,>));
}
