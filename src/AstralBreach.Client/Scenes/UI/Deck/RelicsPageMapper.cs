using AstralBreach.Client.Presentation;
using AstralBreach.Domain.Content;

namespace AstralBreach.Client.Scenes.UI.Deck;

/// <summary>Maps the run's relics to their cards on the relics tab.</summary>
internal static class RelicsPageMapper
{
    /// <summary>The cards of <paramref name="relics"/>, in the order the run recovered them.</summary>
    public static IReadOnlyList<RelicCardModel> Map(IReadOnlyList<RelicDefinition> relics)
    {
        ArgumentNullException.ThrowIfNull(relics);
        return [.. relics.Select(Card)];
    }

    private static RelicCardModel Card(RelicDefinition relic) => new(
        relic.Rarity,
        $"{relic.Name} [{relic.Rarity}]\n{relic.Description}",
        $"{BadgeText.For(relic.Rarity)} RELIC",
        relic.FactionTag,
        relic.Name,
        relic.Description);
}
