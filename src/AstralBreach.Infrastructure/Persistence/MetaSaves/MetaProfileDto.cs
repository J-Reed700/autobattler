using AstralBreach.Domain.Content;
using AstralBreach.Domain.Meta;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Infrastructure.Persistence.MetaSaves;

/// <summary>
/// Save-file shape of the meta-progression profile (<see cref="MetaProfile"/>), members in file order. JSON object keys
/// are strings, so commanders, modes, and cosmetic slots are keyed by exact names.
/// </summary>
internal sealed class MetaProfileDto
{
    public required IReadOnlyDictionary<string, CommanderRecordDto?> CommanderRecords { get; init; }
    public required IReadOnlyDictionary<string, ModeRecordDto?> ModeRecords { get; init; }
    public required WinStreaksDto Streaks { get; init; }
    public required CareerRecordsDto CareerRecords { get; init; }
    public required IReadOnlyList<RunHistoryEntryDto?> RecordedRuns { get; init; }
    public required IReadOnlyList<CosmeticDefId> UnlockedCosmeticIds { get; init; }
    public required IReadOnlyDictionary<string, IReadOnlyDictionary<string, CosmeticDefId>> EquippedCosmeticsByCommander { get; init; }

    public static MetaProfileDto FromDomain(MetaProfile profile)
    {
        ArgumentNullException.ThrowIfNull(profile);
        return new MetaProfileDto
        {
            CommanderRecords = profile.CommanderRecords
                .OrderBy(static byCommander => byCommander.Key.Value, StringComparer.Ordinal)
                .ToDictionary(
                    static byCommander => byCommander.Key.Value,
                    static byCommander => (CommanderRecordDto?)CommanderRecordDto.FromDomain(byCommander.Value)),
            ModeRecords = profile.ModeRecords
                .OrderBy(static byMode => byMode.Key.ToString(), StringComparer.Ordinal)
                .ToDictionary(
                    static byMode => byMode.Key.ToString(),
                    static byMode => (ModeRecordDto?)ModeRecordDto.FromDomain(byMode.Value)),
            Streaks = WinStreaksDto.FromDomain(profile.Streaks),
            CareerRecords = CareerRecordsDto.FromDomain(profile.CareerRecords),
            RecordedRuns = [.. profile.RecordedRuns.Select(RunHistoryEntryDto.FromDomain)],
            UnlockedCosmeticIds = profile.UnlockedCosmeticIds,
            EquippedCosmeticsByCommander = profile.EquippedCosmeticsByCommander
                .OrderBy(static byCommander => byCommander.Key.Value, StringComparer.Ordinal)
                .ToDictionary(
                    static byCommander => byCommander.Key.Value,
                    static byCommander => (IReadOnlyDictionary<string, CosmeticDefId>)byCommander.Value
                        .OrderBy(static bySlot => bySlot.Key.ToString(), StringComparer.Ordinal)
                        .ToDictionary(static bySlot => bySlot.Key.ToString(), static bySlot => bySlot.Value))
        };
    }

    /// <summary>Rebuilds the profile through <see cref="MetaProfile.Restore"/>.</summary>
    /// <exception cref="InvalidDataException">
    /// The history, commander records, or mode records hold a null entry or invalid enum key, or a commander's cosmetic slots are null or name something that isn't a slot.
    /// </exception>
    /// <exception cref="InvalidIdException">A commander key is blank.</exception>
    /// <exception cref="UnreachableStateException">The profile is not one the game can produce.</exception>
    /// <exception cref="UnknownContentException">The profile refers to content <paramref name="content"/> doesn't define.</exception>
    public MetaProfile ToDomain(IContentDefinitions content) => MetaProfile.Restore(
        new CareerProgress(
            RecordsByCommander(CommanderRecords),
            RecordsByMode(ModeRecords),
            Streaks.ToDomain(),
            CareerRecords.ToDomain()),
        SaveDtoLists.ToDomain(RecordedRuns, static entry => entry.ToDomain(), "recorded runs"),
        UnlockedCosmeticIds,
        EquippedByCommander(EquippedCosmeticsByCommander),
        content);

    private static Dictionary<CommanderDefId, CommanderRecord> RecordsByCommander(
        IReadOnlyDictionary<string, CommanderRecordDto?> commanderRecords)
    {
        var restored = new Dictionary<CommanderDefId, CommanderRecord>(commanderRecords.Count);
        foreach ((string commanderKey, CommanderRecordDto? record) in commanderRecords)
        {
            restored[new CommanderDefId(commanderKey)] = record is null
                ? throw new InvalidDataException($"Meta profile has null commander record for '{commanderKey}'.")
                : record.ToDomain();
        }

        return restored;
    }

    private static Dictionary<BattleModeKind, ModeRecord> RecordsByMode(
        IReadOnlyDictionary<string, ModeRecordDto?> modeRecords)
    {
        var restored = new Dictionary<BattleModeKind, ModeRecord>(modeRecords.Count);
        foreach ((string modeKey, ModeRecordDto? record) in modeRecords)
        {
            BattleModeKind mode = Enum.GetNames<BattleModeKind>().Contains(modeKey, StringComparer.Ordinal)
                ? Enum.Parse<BattleModeKind>(modeKey)
                : throw new InvalidDataException($"Meta profile has unknown combat mode '{modeKey}'.");
            restored[mode] = record is null
                ? throw new InvalidDataException($"Meta profile has null mode record for '{modeKey}'.")
                : record.ToDomain();
        }

        return restored;
    }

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
