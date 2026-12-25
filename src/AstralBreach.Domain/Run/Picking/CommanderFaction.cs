using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Run.Picking;

/// <summary>
/// How a card's or relic's faction tag stands to the commander's: the commander's own faction and neutral content fit
/// the run, and offers lean towards the commander's faction, then neutral, then the rest.
/// </summary>
internal sealed record CommanderFaction(FactionTag FactionTag)
{
    private const int OwnFactionWeight = 3;
    private const int NeutralWeight = 2;
    private const int OtherFactionWeight = 1;

    public bool Fits(FactionTag factionTag) => FactionTags.FitsCommander(factionTag, FactionTag);

    public int OfferWeight(FactionTag factionTag) => IsOwn(factionTag)
        ? OwnFactionWeight
        : FactionTags.IsNeutral(factionTag) ? NeutralWeight : OtherFactionWeight;

    private bool IsOwn(FactionTag factionTag) => factionTag == FactionTag;
}
