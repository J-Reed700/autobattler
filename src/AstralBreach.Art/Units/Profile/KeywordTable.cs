using System.Collections.Immutable;

namespace AstralBreach.Art.Units.Profile;

/// <summary>
/// An ordered list of id keywords; the first keyword whose words all appear in a unit id, as a consecutive run of
/// whole words, decides the value. "moth" matches "eclipse_star_moth" but not "behemoth" or "brood_mother".
/// </summary>
public sealed class KeywordTable<T>
    where T : struct
{
    private readonly ImmutableArray<(string Keyword, string[] Words, T Value)> rows;

    /// <summary>Splits every keyword into words once. Throws <see cref="ArgumentException"/> for a malformed keyword.</summary>
    public KeywordTable(ImmutableArray<(string Keyword, T Value)> rows)
    {
        this.rows = [.. rows.Select(row => (row.Keyword, IdWords.SplitKeyword(row.Keyword), row.Value))];
    }

    public int Count => rows.Length;

    public string KeywordAt(int index) => rows[index].Keyword;

    /// <summary>The index of the first row whose keyword matches as whole words, or null.</summary>
    public int? MatchIndex(string id)
    {
        ArgumentNullException.ThrowIfNull(id);
        string[] idWords = IdWords.Split(id);
        for (int i = 0; i < rows.Length; i++)
        {
            if (IdWords.ContainsRun(idWords, rows[i].Words))
            {
                return i;
            }
        }

        return null;
    }

    /// <summary>The value of the first row whose keyword is present in the id as whole words, or null.</summary>
    public T? Match(string id) => MatchIndex(id) is int index ? rows[index].Value : null;
}
