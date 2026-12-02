namespace AstralBreach.Domain.Content;

/// <summary>How a cosmetic is drawn: its visual style and the two colors it is painted in.</summary>
/// <param name="VisualStyleKey">The visual style the cosmetic is drawn in, which the client knows by this key.</param>
/// <param name="PrimaryColorHex">The cosmetic's main color, as a hex code.</param>
/// <param name="SecondaryColorHex">The cosmetic's accent color, as a hex code.</param>
public sealed record CosmeticLook(string VisualStyleKey, string PrimaryColorHex, string SecondaryColorHex);
