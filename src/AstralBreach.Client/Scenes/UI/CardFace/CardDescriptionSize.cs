namespace AstralBreach.Client.Scenes.UI.CardFace;

/// <summary>The font size a card's description is set in: the regular size, stepped down for a long description so it still fits the body.</summary>
internal static class CardDescriptionSize
{
    /// <summary>The size of a description that fits the body.</summary>
    public const int Regular = 11;

    /// <summary>The size of a long description.</summary>
    public const int Compact = 10;

    /// <summary>The length above which a description is long, in characters of its text, before its keywords are linked.</summary>
    public const int LongAboveLength = 90;

    /// <summary>The size <paramref name="description"/> is set in.</summary>
    public static int For(string description)
    {
        ArgumentNullException.ThrowIfNull(description);
        return description.Length > LongAboveLength ? Compact : Regular;
    }
}
