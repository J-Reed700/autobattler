namespace AstralBreach.Client.Scenes.Board.Standees.Look;

/// <summary>
/// How big a standee stands, which its unit's <see cref="StandeeRank"/> picks: colossal multi-hex bosses tower largest,
/// then large units, then legendary heroes, then apex units, then the rest.
/// </summary>
/// <param name="PedestalScale">The pedestal's width, as a scale of its built size.</param>
/// <param name="CardSize">The card's width and height.</param>
/// <param name="CardRestHeight">How high the card's center rests above the floor before it bobs or moves.</param>
/// <param name="HeadHeight">How high above the standee the 2D telemetry over its head anchors.</param>
/// <param name="HaloScale">The apex halo's width, as a scale of its built size, before it pulses.</param>
internal sealed record StandeeSize(float PedestalScale, float CardSize, float CardRestHeight, float HeadHeight, float HaloScale)
{
    public static StandeeSize Plain { get; } = new(1.0f, 1.68f, 0.78f, 1.58f, 1.08f);

    public static StandeeSize Apex { get; } = new(1.07f, 1.78f, 0.82f, 1.68f, 1.08f);

    public static StandeeSize Hero { get; } = new(1.12f, 1.86f, 0.85f, 1.74f, 1.12f);

    public static StandeeSize Large { get; } = new(1.18f, 2.00f, 0.91f, 1.84f, 1.18f);

    public static StandeeSize Colossal { get; } = new(1.85f, 3.30f, 1.50f, 2.95f, 1.85f);

    public static StandeeSize Leviathan { get; } = new(2.40f, 4.35f, 1.95f, 3.80f, 2.40f);

    public static StandeeSize Of(StandeeRank rank) =>
        rank.Leviathan ? Leviathan
        : rank.Colossal ? Colossal
        : rank.Large ? Large
        : rank.Hero ? Hero
        : rank.Apex ? Apex
        : Plain;
}
