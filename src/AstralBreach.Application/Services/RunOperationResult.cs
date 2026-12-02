using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Services;

/// <summary>Outcome of a <see cref="RunSession"/> operation: <see cref="Error"/> is <see cref="RunOperationError.None"/> on success.</summary>
public readonly record struct RunOperationResult(RunOperationError Error)
{
    public bool Succeeded => Error == RunOperationError.None;
}
