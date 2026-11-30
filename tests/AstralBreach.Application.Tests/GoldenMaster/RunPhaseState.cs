using System.Runtime.CompilerServices;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Tests.GoldenMaster;

/// <summary>
/// Reads a snapshot field that is only set in one run phase (the shop, the pending reward, the vault...).
/// A missing value means the run broke its own phase invariant, so it fails naming the phase and the field
/// rather than surfacing later as a NullReferenceException.
/// </summary>
internal static class RunPhaseState
{
    public static T Require<T>(T? state, RunPhase phase, [CallerArgumentExpression(nameof(state))] string field = "")
        where T : class =>
        state ?? throw new InvalidOperationException($"Run is in phase {phase} but {field} is not set.");
}
