using AstralBreach.Application.Ports;

namespace AstralBreach.Application.Services;

/// <summary>
/// Why a well-formed save still can't be resumed.
/// </summary>
/// <param name="Status"><see cref="SaveLoadStatus.Incompatible"/> or <see cref="SaveLoadStatus.Corrupt"/>.</param>
/// <param name="Diagnostic">Developer-facing reason, for logs.</param>
internal sealed record SaveProblem(SaveLoadStatus Status, string Diagnostic)
{
    public static SaveProblem Incompatible(string diagnostic) => new(SaveLoadStatus.Incompatible, diagnostic);

    public static SaveProblem Corrupt(string diagnostic) => new(SaveLoadStatus.Corrupt, diagnostic);

    public SaveLoadResult<T> ToResult<T>()
        where T : class =>
        SaveLoadResult.Unusable<T>(Status, Diagnostic);
}
