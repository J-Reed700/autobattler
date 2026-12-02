namespace AstralBreach.Client.Scenes.Board.Standees.Look;

/// <summary>
/// How big a standee stands, which its unit's <see cref="StandeeRank"/> picks: large units are largest, then legendary
/// heroes, then apex units, then the rest. An apex unit's card rests and its head anchors as high as a plain unit's.
/// </summary>
/// <param name="PedestalScale">The pedestal's width, as a scale of its built size.</param>
/// <param name="CardSize">The card's width and height.</param>
/// <param name="CardRestHeight">How high the card's center rests above the floor before it bobs or moves.</param>
/// <param name="HeadHeight">How high above the standee the 2D telemetry over its head anchors.</param>
/// <param name="HaloScale">The apex halo's width, as a scale of its built size, before it pulses.</param>
internal sealed record StandeeSize(float PedestalScale, float CardSize, float CardRestHeight, float HeadHeight, float HaloScale)
{
    // The card's width and height at the plain size, which the hero and apex sizes scale up.
    private const float PlainCard = 1.28f;

    public static StandeeSize Plain { get; } = new(1.0f, PlainCard, 0.78f, 1.38f, 1.08f);

    public static StandeeSize Apex { get; } = new(1.07f, PlainCard * 1.07f, 0.78f, 1.38f, 1.08f);

    public static StandeeSize Hero { get; } = new(1.12f, PlainCard * 1.12f, 0.83f, 1.52f, 1.12f);

    public static StandeeSize Large { get; } = new(1.18f, 1.55f, 0.86f, 1.65f, 1.18f);

    public static StandeeSize Of(StandeeRank rank) =>
        rank.Large ? Large
        : rank.Hero ? Hero
        : rank.Apex ? Apex
        : Plain;
}
