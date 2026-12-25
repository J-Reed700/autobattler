using System.Collections.Immutable;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Meta;

/// <summary>Lifetime career aggregates across commanders, combat modes, win streaks, and personal best milestones.</summary>
public sealed record CareerProgress(
    IReadOnlyDictionary<CommanderDefId, CommanderRecord> Commanders,
    IReadOnlyDictionary<BattleModeKind, ModeRecord> Modes,
    WinStreaks Streaks,
    CareerRecords Records)
{
    public static CareerProgress Empty { get; } = new(
        ImmutableDictionary<CommanderDefId, CommanderRecord>.Empty,
        ImmutableDictionary<BattleModeKind, ModeRecord>.Empty,
        WinStreaks.Empty,
        CareerRecords.Empty);

    public bool Equals(CareerProgress? other) =>
        other is not null &&
        Streaks == other.Streaks &&
        Records == other.Records &&
        DictionaryEquality.AreEqual(Commanders, other.Commanders) &&
        DictionaryEquality.AreEqual(Modes, other.Modes);

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(Streaks);
        hash.Add(Records);
        foreach (KeyValuePair<CommanderDefId, CommanderRecord> pair in Commanders.OrderBy(static p => p.Key.Value, StringComparer.Ordinal))
        {
            hash.Add(pair.Key);
            hash.Add(pair.Value);
        }

        foreach (KeyValuePair<BattleModeKind, ModeRecord> pair in Modes.OrderBy(static p => p.Key.ToString(), StringComparer.Ordinal))
        {
            hash.Add(pair.Key);
            hash.Add(pair.Value);
        }

        return hash.ToHashCode();
    }
}
