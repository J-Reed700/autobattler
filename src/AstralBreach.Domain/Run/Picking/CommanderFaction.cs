namespace AstralBreach.Domain.Run.Picking;

/// <summary>
/// How a card's or relic's faction tag stands to the commander's: the commander's own faction and neutral content fit
/// the run, and offers lean towards the commander's faction, then neutral, then the rest.
/// </summary>
internal sealed record CommanderFaction(string FactionTag)
{
    public const string Neutral = "neutral";
    private const int OwnFactionWeight = 3;
    private const int NeutralWeight = 2;
    private const int OtherFactionWeight = 1;

    public bool Fits(string factionTag) => IsOwn(factionTag) || IsNeutral(factionTag);

    public int OfferWeight(string factionTag) => IsOwn(factionTag)
        ? OwnFactionWeight
        : IsNeutral(factionTag) ? NeutralWeight : OtherFactionWeight;

    private bool IsOwn(string factionTag) => string.Equals(factionTag, FactionTag, StringComparison.OrdinalIgnoreCase);

    private static bool IsNeutral(string factionTag) => string.Equals(factionTag, Neutral, StringComparison.OrdinalIgnoreCase);
}
