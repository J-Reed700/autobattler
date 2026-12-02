namespace AstralBreach.Art.Units.Profile;

/// <summary>
/// Whole-word reading of a unit id. Ids are lowercase words joined by '_' ("ossuary_brood_mother"); a phrase such as
/// "brood_mother" is present only when its words appear in the id as a consecutive run of whole words.
/// </summary>
public static class IdWords
{
    /// <summary>Splits an id or keyword phrase into its words.</summary>
    public static string[] Split(string text)
    {
        ArgumentNullException.ThrowIfNull(text);
        return text.Split('_');
    }

    /// <summary>Splits a keyword phrase into words, rejecting empty phrases, empty words and edge or doubled '_'.</summary>
    public static string[] SplitKeyword(string keyword)
    {
        ArgumentNullException.ThrowIfNull(keyword);
        string[] words = Split(keyword);
        if (words.Any(word => word.Length == 0))
        {
            throw new ArgumentException($"Malformed keyword '{keyword}': it must be one or more non-empty words joined by single '_'.", nameof(keyword));
        }

        return words;
    }

    /// <summary>True when the phrase's words appear in the id's words as one consecutive run.</summary>
    public static bool ContainsRun(string[] idWords, string[] phrase)
    {
        ArgumentNullException.ThrowIfNull(idWords);
        ArgumentNullException.ThrowIfNull(phrase);
        for (int start = 0; start + phrase.Length <= idWords.Length; start++)
        {
            if (RunMatchesAt(idWords, phrase, start))
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>True when the id contains the keyword phrase as whole words.</summary>
    public static bool Contains(string id, string keyword) => ContainsRun(Split(id), SplitKeyword(keyword));

    private static bool RunMatchesAt(string[] idWords, string[] phrase, int start)
    {
        for (int i = 0; i < phrase.Length; i++)
        {
            if (!string.Equals(idWords[start + i], phrase[i], StringComparison.Ordinal))
            {
                return false;
            }
        }

        return true;
    }
}
