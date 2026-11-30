using AstralBreach.Domain.Content;
using AstralBreach.Domain.Meta;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Infrastructure.Persistence.MetaSaves;

/// <summary>
/// Save-file shape of the meta-progression profile (<see cref="MetaProfile"/>), members in file order. JSON object keys
/// are strings, so commanders are keyed by their ID's value and cosmetic slots by their name.
/// </summary>
internal sealed class MetaProfileDto
{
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
            HighestDepthByCommander = profile.HighestDepthByCommander.ToDictionary(static byCommander => byCommander.Key.Value, static byCommander => byCommander.Value),
            TotalRuns = profile.TotalRuns,
            TotalVictories = profile.TotalVictories,
            RecentRuns = [.. profile.RecentRuns.Select(RunHistoryEntryDto.FromDomain)],
            UnlockedCosmeticIds = profile.UnlockedCosmeticIds,
            EquippedCosmeticsByCommander = profile.EquippedCosmeticsByCommander.ToDictionary(
                static byCommander => byCommander.Key.Value,
                static byCommander => (IReadOnlyDictionary<string, CosmeticDefId>)byCommander.Value.ToDictionary(
                    static bySlot => bySlot.Key.ToString(),
                    static bySlot => bySlot.Value))
        };
    }

    /// <summary>Rebuilds the profile through <see cref="MetaProfile.Restore"/>.</summary>
    /// <exception cref="InvalidDataException">
    /// The history holds a null entry, or a commander's cosmetic slots are null or name something that isn't a slot.
    /// </exception>
    /// <exception cref="InvalidIdException">A commander key is blank.</exception>
    /// <exception cref="UnreachableStateException">The profile is not one the game can produce.</exception>
    /// <exception cref="UnknownContentException">The profile refers to content <paramref name="content"/> doesn't define.</exception>
    public MetaProfile ToDomain(IContentDefinitions content) => MetaProfile.Restore(
        HighestDepthByCommander.ToDictionary(static byCommander => new CommanderDefId(byCommander.Key), static byCommander => byCommander.Value),
        TotalRuns,
        TotalVictories,
        SaveDtoLists.ToDomain(RecentRuns, static entry => entry.ToDomain(), "run history"),
        UnlockedCosmeticIds,
        EquippedByCommander(EquippedCosmeticsByCommander),
        content);

    private static Dictionary<CommanderDefId, IReadOnlyDictionary<CosmeticSlot, CosmeticDefId>> EquippedByCommander(
        IReadOnlyDictionary<string, IReadOnlyDictionary<string, CosmeticDefId>> equippedByCommander)
    {
        var restored = new Dictionary<CommanderDefId, IReadOnlyDictionary<CosmeticSlot, CosmeticDefId>>();
        // The serializer's null checks stop at members, so a null slot map can still arrive here.
        foreach ((string commanderKey, IReadOnlyDictionary<string, CosmeticDefId>? slots) in
                 equippedByCommander)
        {
            restored[new CommanderDefId(commanderKey)] = slots is null
                ? throw new InvalidDataException($"Meta profile has null cosmetic slots for '{commanderKey}'.")
                : slots.ToDictionary(bySlot => Slot(commanderKey, bySlot.Key), static bySlot => bySlot.Value);
        }

        return restored;
    }

    /// <summary>
    /// The profile writes each slot by its exact name, so any other key (another case, a number) is damage, not a slot.
    /// </summary>
    private static CosmeticSlot Slot(string commanderKey, string slotName) =>
        Enum.GetNames<CosmeticSlot>().Contains(slotName, StringComparer.Ordinal)
            ? Enum.Parse<CosmeticSlot>(slotName)
            : throw new InvalidDataException($"Meta profile has '{commanderKey}' wearing a cosmetic in '{slotName}', which is not a cosmetic slot.");
}
