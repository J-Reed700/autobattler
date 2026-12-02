namespace AstralBreach.BalanceRunner.Arguments;

/// <summary>Makes the <see cref="ParseResult{T}"/> of reading the command line.</summary>
internal static class ParseResult
{
    /// <summary>A successful read that yielded <paramref name="value"/>.</summary>
    public static ParseResult<T> Ok<T>(T value) => new(value, error: null);

    /// <summary>A failed read, with the message to show the user.</summary>
    public static ParseResult<T> Fail<T>(string error)
    {
        ArgumentException.ThrowIfNullOrEmpty(error);
        return new ParseResult<T>(default, error);
    }
}
