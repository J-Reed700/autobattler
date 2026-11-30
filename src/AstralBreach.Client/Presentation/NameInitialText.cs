namespace AstralBreach.Client.Presentation;

/// <summary>
/// The letter a commander's portrait frame shows when the commander has no portrait art: the name's first character,
/// or "?" for an empty name.
/// </summary>
public static class NameInitialText
{
    /// <summary>The first character of <paramref name="name"/>, or "?" when it is empty.</summary>
    public static string For(string name)
    {
        ArgumentNullException.ThrowIfNull(name);
        return name.Length > 0 ? name[0].ToString() : "?";
    }
}
