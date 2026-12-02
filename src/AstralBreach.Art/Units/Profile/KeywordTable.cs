using System.Collections.Immutable;

namespace AstralBreach.Art.Units.Profile;

/// <summary>
/// An ordered list of id keywords; the first keyword whose words all appear in a unit id, as a consecutive run of
/// whole words, decides the value. "moth" matches "eclipse_star_moth" but not "behemoth" or "brood_mother".
/// </summary>
public sealed class KeywordTable<T>
    where T : struct
{
    private readonly ImmutableArray<(string[] Words, T Value)> rows;

    /// <summary>Splits every keyword into words once. Throws <see cref="ArgumentException"/> for a malformed keyword.</summary>
    public KeywordTable(ImmutableArray<(string Keyword, T Value)> rows)
    {
        this.rows = [.. rows.Select(row => (IdWords.SplitKeyword(row.Keyword), row.Value))];
    }

    /// <summary>The value of the first row whose keyword is present in the id as whole words, or null.</summary>
    public T? Match(string id)
    {
        ArgumentNullException.ThrowIfNull(id);
        string[] idWords = IdWords.Split(id);
        foreach ((string[] words, T value) in rows)
        {
            if (IdWords.ContainsRun(idWords, words))
            {
                return value;
            }
        }

        return null;
    }
}
