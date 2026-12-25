namespace AstralBreach.Domain.Primitives;

/// <summary>The rule each kind of strongly typed ID applies to its value when it is built.</summary>
internal static class IdValues
{
    /// <summary>Integer IDs are handed out counting up from here, by the map generator, the battle and the deck.</summary>
    public const int FirstAllocated = 1;

    /// <summary>A content ID names an entry in data/*.json, and a blank name names nothing.</summary>
    /// <exception cref="InvalidIdException">The name is null, empty or whitespace.</exception>
    public static string RequireName(string value, string idTypeName) =>
        string.IsNullOrWhiteSpace(value) ? throw new InvalidIdException($"A {idTypeName} can't be blank.") : value;

    /// <exception cref="InvalidIdException">The number is below <see cref="FirstAllocated"/>.</exception>
    public static int RequireAllocated(int value, string idTypeName) =>
        value >= FirstAllocated
            ? value
            : throw new InvalidIdException($"A {idTypeName} is allocated from {FirstAllocated}, so {value} is not one.");

    /// <summary>Builds the exception thrown when a <c>default</c> (uninitialized) ID struct is read.</summary>
    public static InvalidOperationException Uninitialized(string idTypeName) => new($"{idTypeName} is uninitialized.");
}
