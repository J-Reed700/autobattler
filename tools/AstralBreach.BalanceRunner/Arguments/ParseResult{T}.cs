namespace AstralBreach.BalanceRunner.Arguments;

/// <summary>What reading part of the command line gave: a value, or the message that says why there is none.</summary>
internal sealed class ParseResult<T>
{
    private readonly T? _value;

    internal ParseResult(T? value, string? error)
    {
        _value = value;
        Error = error;
    }

    /// <summary>The message to show the user, or null when the read succeeded.</summary>
    public string? Error { get; }

    /// <summary>The value read; asking a failed read for it is a bug, so it throws.</summary>
    public T Value => Error is null
        ? _value!
        : throw new InvalidOperationException($"A failed read has no value: {Error}");

    /// <summary>This read with its value mapped, or its failure unchanged.</summary>
    public ParseResult<TNext> Select<TNext>(Func<T, TNext> map) =>
        Error is null ? ParseResult.Ok(map(_value!)) : ParseResult.Fail<TNext>(Error);
}
