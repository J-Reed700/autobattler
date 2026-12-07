using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Run;

/// <summary>
/// The state rolled when the run enters an Astral Forge Camp: its offered distinct Ascension payment tributes
/// (up to <see cref="TributeOfferCount"/>) from which the player picks one to pay.
/// </summary>
public sealed record ForgeCampState(IReadOnlyList<ForgeAscensionTributeKind> AscensionTributes)
{
    public const int TributeOfferCount = 3;
}
