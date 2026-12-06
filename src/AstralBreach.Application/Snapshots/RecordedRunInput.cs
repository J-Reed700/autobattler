using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Snapshots;

/// <summary>Input specification for recording a deterministic expedition into an unsaved <see cref="Services.MetaProgression"/>.</summary>
public sealed record RecordedRunInput(
    ulong Seed,
    Guid RunStamp,
    CommanderDefId CommanderId,
    BattleModeKind Mode,
    int BreachDepth,
    RecordedRunDetailsInput Details);
