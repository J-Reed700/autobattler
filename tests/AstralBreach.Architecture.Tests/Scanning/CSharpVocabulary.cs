using System.Collections.Frozen;

namespace AstralBreach.Architecture.Tests.Scanning;

/// <summary>Keyword sets the declaration parser classifies headers with.</summary>
internal static class CSharpVocabulary
{
    public static readonly FrozenSet<string> TypeKeywords =
        new[] { "class", "struct", "interface", "enum", "record", "delegate" }.ToFrozenSet(StringComparer.Ordinal);

    public static readonly FrozenSet<string> MemberModifiers = new[]
    {
        "public", "private", "protected", "internal", "static", "readonly", "virtual", "override", "abstract",
        "sealed", "extern", "unsafe", "async", "new", "partial", "const", "volatile", "required", "file",
        "implicit", "explicit", "ref", "fixed",
    }.ToFrozenSet(StringComparer.Ordinal);

    public static readonly FrozenSet<string> AccessorKeywords =
        new[] { "get", "set", "init", "add", "remove" }.ToFrozenSet(StringComparer.Ordinal);

    /// <summary>Mutable BCL collections; a static readonly field declared as one of these is a static cache.</summary>
    public static readonly FrozenSet<string> MutableCollectionTypes = new[]
    {
        "List", "Dictionary", "HashSet", "Queue", "Stack", "SortedDictionary", "SortedList", "SortedSet",
        "LinkedList", "ConcurrentDictionary", "ConcurrentBag", "ConcurrentQueue", "ConcurrentStack",
        "Collection", "ObservableCollection", "PriorityQueue", "ArrayList", "Hashtable",
    }.ToFrozenSet(StringComparer.Ordinal);
}
