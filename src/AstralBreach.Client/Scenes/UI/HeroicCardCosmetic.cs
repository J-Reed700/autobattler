using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Content;

namespace AstralBreach.Client.Scenes.UI;

/// <summary>Equipped Commander Frame cosmetic and resonant set styling applied to Heroic hand cards; the set is null when none resonates.</summary>
internal sealed record HeroicCardCosmetic(HeroCosmeticDefinition? Frame, ActiveCosmeticSetSnapshot? ActiveSet)
{
    public static HeroicCardCosmetic None { get; } = new(null, null);

    public bool HasStyle => Frame is not null || ActiveSet is not null;
}
