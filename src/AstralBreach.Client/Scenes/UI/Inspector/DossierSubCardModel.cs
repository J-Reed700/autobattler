using Godot;

namespace AstralBreach.Client.Scenes.UI.Inspector;

/// <summary>A small card in the dossier: a title over a body whose keywords open the Codex.</summary>
/// <param name="Title">The card's title, in capitals.</param>
/// <param name="Body">The card's body.</param>
/// <param name="Accent">The tint of the card's edge and title.</param>
internal sealed record DossierSubCardModel(string Title, string Body, Color Accent)
{
    /// <summary>A sub card titled <paramref name="title"/>, which it shows in capitals, over <paramref name="body"/>.</summary>
    public static DossierSubCardModel Titled(string title, string body, Color accent) => new(title.ToUpperInvariant(), body, accent);
}
