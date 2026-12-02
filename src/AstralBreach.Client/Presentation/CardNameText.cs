using System.Globalization;

namespace AstralBreach.Client.Presentation;

/// <summary>
/// A card's title: its name, with its upgrade level after it once it has one, e.g. "Railgunner +1". The hand, the
/// inspector and the run screens' card tiles and lists all title a card with it; a toast or prompt that mentions a card
/// uses its bare name.
/// </summary>
public static class CardNameText
{
    /// <summary>The name of a card at <paramref name="upgradeLevel"/>, from the level a snapshot carries.</summary>
    public static string WithUpgrade(string name, int upgradeLevel)
    {
        ArgumentNullException.ThrowIfNull(name);
        return upgradeLevel > 0 ? string.Create(CultureInfo.InvariantCulture, $"{name} +{upgradeLevel}") : name;
    }
}
