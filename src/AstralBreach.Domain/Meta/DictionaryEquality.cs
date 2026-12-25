namespace AstralBreach.Domain.Meta;

/// <summary>Order-independent value equality for read-only dictionaries.</summary>
internal static class DictionaryEquality
{
    public static bool AreEqual<TKey, TValue>(
        IReadOnlyDictionary<TKey, TValue> left,
        IReadOnlyDictionary<TKey, TValue> right)
        where TKey : notnull =>
        left.Count == right.Count &&
        left.All(pair => right.TryGetValue(pair.Key, out TValue? value) && EqualityComparer<TValue>.Default.Equals(pair.Value, value));
}
