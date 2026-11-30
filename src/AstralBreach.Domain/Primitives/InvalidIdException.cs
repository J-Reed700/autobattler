namespace AstralBreach.Domain.Primitives;

/// <summary>
/// Thrown when a strongly typed ID is built from a value no ID of its type can have: a blank name, or a number outside
/// the range IDs of its type are allocated from.
/// </summary>
public sealed class InvalidIdException : ArgumentException
{
    public InvalidIdException(string message)
        : base(message)
    {
    }
}
