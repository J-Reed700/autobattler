using AstralBreach.Application.Ports;
using AstralBreach.Application.Validation;
using AstralBreach.Infrastructure.Catalogs;

namespace AstralBreach.Client.Startup;

/// <summary>
/// The game's content, loaded from data/*.json and checked. GameApp and the client goldens both load it here, so a
/// golden scene drives its view with exactly the content the game plays. With GameApp it is one of the client's two
/// composition roots, the only files there that may reference Infrastructure.
/// </summary>
internal static class GameContent
{
    /// <summary>Loads the content catalog from the game's data folder and validates it.</summary>
    /// <exception cref="DirectoryNotFoundException">No data folder holds the game's content.</exception>
    /// <exception cref="ContentValidationException">The content breaks a validation rule.</exception>
    public static IContentCatalog Load()
    {
        IContentCatalog catalog = JsonContentCatalog.LoadFromDirectory(ContentDataDirectory.Locate());
        ContentValidator.CreateDefault().Validate(catalog).ThrowIfInvalid();
        return catalog;
    }
}
