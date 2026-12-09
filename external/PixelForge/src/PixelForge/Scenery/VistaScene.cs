using PixelForge.Sdf;

namespace PixelForge.Scenery;

/// <summary>A vista's two depth layers: the hazed skyline behind and the fully shaded foreground in front.</summary>
public sealed record VistaScene(SdfModel Far, SdfModel Near);
