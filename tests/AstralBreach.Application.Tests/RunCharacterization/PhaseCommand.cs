using AstralBreach.Application.Services;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Tests.RunCharacterization;

/// <summary>
/// A command that only works in <paramref name="Owner"/>, with arguments that would be valid there, and the refusal
/// it gets in any other phase.
/// </summary>
internal sealed record PhaseCommand(
    RunPhase Owner,
    FormattableString Label,
    RunOperationError Refusal,
    Func<RunSession, RunOperationResult> Action);
