using System.Numerics;

namespace PixelForge.Anatomy;

/// <summary>A digitigrade hind leg: hip to stifle to hock, then the cannon bone down to the paw.</summary>
public sealed record HindLimb(Limb Thigh, Vector3 Paw);
