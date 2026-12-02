namespace AstralBreach.Application.Ports;

/// <summary>How a content problem names where it is, so the loader and the validator name places alike.</summary>
public static class ContentLocation
{
    /// <summary>
    /// The <paramref name="section"/> itself, read from <paramref name="source"/>,
    /// e.g. <c>commanders.json: Commanders</c>.
    /// </summary>
    public static string Of(string source, string section) => $"{source}: {section}";

    /// <summary>
    /// The definition <paramref name="id"/> in <paramref name="section"/>, read from <paramref name="source"/>,
    /// e.g. <c>cards.json: Cards[card_x]</c>. A field's location appends its path, e.g. <c>.OrderEffects[0]</c>.
    /// </summary>
    public static string Of(string source, string section, string id) => $"{Of(source, section)}[{id}]";
}
