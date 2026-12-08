using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Content;

/// <summary>How a cosmetic is drawn: its visual style and the two colors it is painted in.</summary>
/// <param name="Style">The typed visual style the cosmetic is drawn in.</param>
/// <param name="PrimaryColor">The cosmetic's main color.</param>
/// <param name="SecondaryColor">The cosmetic's accent color.</param>
public sealed record CosmeticLook(CosmeticStyle Style, HexColor PrimaryColor, HexColor SecondaryColor);
