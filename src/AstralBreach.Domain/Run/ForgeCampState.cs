using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Run;

/// <summary>
/// The state rolled when the run enters an Astral Forge Camp: its offered distinct Ascension payment tributes
/// (up to <see cref="TributeOfferCount"/>) from which the player picks one to pay.
/// </summary>
public sealed record ForgeCampState(IReadOnlyList<ForgeAscensionTributeKind> AscensionTributes)
{
    public const int TributeOfferCount = 3;

    /// <summary>
    /// How many tributes any run's camp can fill its offer with: the tributes that destroy nothing are payable whatever
    /// the run holds, so the roll always has at least this many to draw. A camp offers at least this many, and at most
    /// <see cref="TributeOfferCount"/>.
    /// </summary>
    public static int MinimumTributeOfferCount { get; } = Math.Min(
        TributeOfferCount,
        ForgeStock.RollOrder.Count(ForgeAscensionTributeKinds.DestroysNothing));
}
