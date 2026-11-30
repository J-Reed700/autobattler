using AstralBreach.Domain.Meta;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Infrastructure.Persistence.MetaSaves;

/// <summary>
/// Save-file shape of the meta-progression profile (<see cref="MetaProfile"/>), members in file order.
/// </summary>
internal sealed class MetaProfileDto
{
    public required int HighestBreachDepthCleared { get; init; }
    public required IReadOnlyDictionary<string, int> HighestDepthByCommander { get; init; }
    public required int TotalRuns { get; init; }
    public required int TotalVictories { get; init; }
    public required IReadOnlyList<RunHistoryEntryDto> RecentRuns { get; init; }
    public required IReadOnlyList<CosmeticDefId> UnlockedCosmeticIds { get; init; }
    public required IReadOnlyDictionary<string, IReadOnlyDictionary<string, CosmeticDefId>> EquippedCosmeticsByCommander { get; init; }

    public static MetaProfileDto FromDomain(MetaProfile profile)
    {
        ArgumentNullException.ThrowIfNull(profile);
        return new MetaProfileDto
        {
            HighestBreachDepthCleared = profile.HighestBreachDepthCleared,
            HighestDepthByCommander = profile.HighestDepthByCommander,
            TotalRuns = profile.TotalRuns,
            TotalVictories = profile.TotalVictories,
            RecentRuns = [.. profile.RecentRuns.Select(RunHistoryEntryDto.FromDomain)],
            UnlockedCosmeticIds = profile.SafeUnlockedCosmeticIds,
            EquippedCosmeticsByCommander = profile.SafeEquippedCosmeticsByCommander
        };
    }

    /// <summary>
    /// Rebuilds the profile. JSON dictionaries deserialize with the default comparer, so the comparers
    /// <see cref="MetaProfile.Empty"/> uses are restored and lookups behave the same before and after a reload
    /// (cosmetic slots are case-insensitive).
    /// </summary>
    /// <exception cref="InvalidDataException">
    /// The history or a commander's cosmetic slots are null entries, or a commander has two slots whose names
    /// differ only in case.
    /// </exception>
    public MetaProfile ToDomain() => new(
        HighestBreachDepthCleared,
        new Dictionary<string, int>(HighestDepthByCommander, StringComparer.Ordinal),
        TotalRuns,
        TotalVictories,
        SaveDtoLists.ToDomain(RecentRuns, static entry => entry.ToDomain(), "run history"),
        UnlockedCosmeticIds,
        WithSlotComparers(EquippedCosmeticsByCommander));

    private static Dictionary<string, IReadOnlyDictionary<string, CosmeticDefId>> WithSlotComparers(
        IReadOnlyDictionary<string, IReadOnlyDictionary<string, CosmeticDefId>> equippedByCommander)
    {
        var restored = new Dictionary<string, IReadOnlyDictionary<string, CosmeticDefId>>(StringComparer.Ordinal);
        // The serializer's null checks stop at members, so a null slot map can still arrive here.
        foreach ((string commanderKey, IReadOnlyDictionary<string, CosmeticDefId>? slots) in
                 equippedByCommander)
        {
            restored[commanderKey] = slots is null
                ? throw new InvalidDataException($"Meta profile has null cosmetic slots for '{commanderKey}'.")
                : CaseInsensitiveSlots(commanderKey, slots);
        }

        return restored;
    }

    /// <summary>JSON keys are case-sensitive, so a file can name one slot twice in different case.</summary>
    private static Dictionary<string, CosmeticDefId> CaseInsensitiveSlots(
        string commanderKey,
        IReadOnlyDictionary<string, CosmeticDefId> slots)
    {
        var caseInsensitive = new Dictionary<string, CosmeticDefId>(slots.Count, StringComparer.OrdinalIgnoreCase);
        foreach ((string slot, CosmeticDefId cosmeticId) in slots)
        {
            if (!caseInsensitive.TryAdd(slot, cosmeticId))
            {
                throw new InvalidDataException($"Meta profile names cosmetic slot '{slot}' twice for '{commanderKey}'.");
            }
        }

        return caseInsensitive;
    }
}
