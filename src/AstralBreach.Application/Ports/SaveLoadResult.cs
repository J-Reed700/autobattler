namespace AstralBreach.Application.Ports;

/// <summary>
/// Factories for <see cref="SaveLoadResult{T}"/>.
/// </summary>
public static class SaveLoadResult
{
    public static SaveLoadResult<T> Loaded<T>(T value)
        where T : class
    {
        ArgumentNullException.ThrowIfNull(value);
        return new SaveLoadResult<T>(SaveLoadStatus.Loaded, value, diagnostic: null);
    }

    public static SaveLoadResult<T> NotFound<T>()
        where T : class =>
        new(SaveLoadStatus.NotFound, value: null, diagnostic: null);

    /// <summary>Creates a result for a save that exists but can't be used.</summary>
    /// <param name="status"><see cref="SaveLoadStatus.Incompatible"/> or <see cref="SaveLoadStatus.Corrupt"/>.</param>
    /// <param name="diagnostic">Developer-facing reason, for logs.</param>
    public static SaveLoadResult<T> Unusable<T>(SaveLoadStatus status, string diagnostic)
        where T : class
    {
        if (status is not (SaveLoadStatus.Incompatible or SaveLoadStatus.Corrupt))
        {
            throw new ArgumentOutOfRangeException(nameof(status), status, "Only Incompatible or Corrupt describe an unusable save.");
        }

        ArgumentException.ThrowIfNullOrWhiteSpace(diagnostic);
        return new SaveLoadResult<T>(status, value: null, diagnostic);
    }
}
