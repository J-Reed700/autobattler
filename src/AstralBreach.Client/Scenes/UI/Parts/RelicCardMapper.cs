using AstralBreach.Client.Presentation;
using AstralBreach.Domain.Content;

namespace AstralBreach.Client.Scenes.UI.Parts;

/// <summary>Words a relic's card, the one the deck viewer's and the run end's screens both show.</summary>
internal static class RelicCardMapper
{
    /// <summary>The card of <paramref name="relic"/>.</summary>
    public static RelicCardModel For(RelicDefinition relic)
    {
        ArgumentNullException.ThrowIfNull(relic);
        return new RelicCardModel(
            relic.Rarity,
            RelicText.Tooltip(relic),
            RelicText.RarityLine(relic.Rarity),
            relic.FactionTag,
            relic.Name,
            relic.Description,
            relic.ArtKind ?? throw new InvalidOperationException($"Relic '{relic.Id.Value}' has no art kind."));
    }
}
