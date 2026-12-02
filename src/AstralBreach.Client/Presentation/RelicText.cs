using AstralBreach.Domain.Content;

namespace AstralBreach.Client.Presentation;

/// <summary>What every screen says on hovering a relic.</summary>
public static class RelicText
{
    /// <summary>The relic's name and rarity, then its description, e.g. "Void Reaper [Rare]".</summary>
    public static string Tooltip(RelicDefinition relic)
    {
        ArgumentNullException.ThrowIfNull(relic);
        return $"{relic.Name} [{relic.Rarity}]\n{relic.Description}";
    }
}
