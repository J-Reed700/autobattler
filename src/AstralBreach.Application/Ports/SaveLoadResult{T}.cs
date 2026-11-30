using System.Diagnostics.CodeAnalysis;

namespace AstralBreach.Application.Ports;

/// <summary>
/// Outcome of reading saved state: the value when it loaded, otherwise why not. Used for every save read so
/// callers handle missing, outdated and damaged saves the same way instead of catching exceptions.
/// Create instances through <see cref="SaveLoadResult"/>.
/// </summary>
public sealed class SaveLoadResult<T>
    where T : class
{
    internal SaveLoadResult(SaveLoadStatus status, T? value, string? diagnostic)
    {
        Status = status;
        Value = value;
        Diagnostic = diagnostic;
    }

    public SaveLoadStatus Status { get; }

    /// <summary>The loaded value; non-null exactly when <see cref="IsLoaded"/> is true.</summary>
    public T? Value { get; }

    /// <summary>Developer-facing detail for logs (never shown to the player); null when loaded or not found.</summary>
    public string? Diagnostic { get; }

    [MemberNotNullWhen(true, nameof(Value))]
    public bool IsLoaded => Status == SaveLoadStatus.Loaded;

    /// <summary>True when a save exists but can't be used, i.e. <see cref="SaveLoadStatus.Incompatible"/> or <see cref="SaveLoadStatus.Corrupt"/>.</summary>
    public bool IsUnusable => Status is SaveLoadStatus.Incompatible or SaveLoadStatus.Corrupt;

    /// <summary>Carries this failure over to a result of another value type, e.g. from a file envelope to a domain value.</summary>
    /// <exception cref="InvalidOperationException">This result is loaded, so there is no failure to carry over.</exception>
    public SaveLoadResult<TOther> AsFailure<TOther>()
        where TOther : class
    {
        if (IsLoaded)
        {
            throw new InvalidOperationException("A loaded result has no failure to carry over.");
        }

        return new SaveLoadResult<TOther>(Status, value: null, Diagnostic);
    }
}
