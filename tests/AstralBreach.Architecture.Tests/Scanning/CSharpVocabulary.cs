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

    /// <summary>Mutable BCL collections; a static readonly field or get-only auto-property of one is a static cache.</summary>
    public static readonly FrozenSet<string> MutableCollectionTypes = new[]
    {
        "List", "Dictionary", "HashSet", "Queue", "Stack", "SortedDictionary", "SortedList", "SortedSet",
        "LinkedList", "ConcurrentDictionary", "ConcurrentBag", "ConcurrentQueue", "ConcurrentStack",
        "BlockingCollection", "Collection", "ObservableCollection", "PriorityQueue", "OrderedDictionary",
        "ArrayList", "Hashtable", "BitArray", "IList", "IDictionary", "ISet", "ICollection",
    }.ToFrozenSet(StringComparer.Ordinal);

    /// <summary>Non-generic mutable BCL collections recognized without type arguments.</summary>
    public static readonly FrozenSet<string> NonGenericMutableCollectionTypes = new[]
    {
        "ArrayList", "Hashtable", "BitArray", "OrderedDictionary", "SortedList", "IList", "IDictionary", "ICollection",
    }.ToFrozenSet(StringComparer.Ordinal);
}
