namespace PixelForge.Anatomy;

/// <summary>The four solved legs of a <see cref="QuadrupedSkeleton"/>.</summary>
public sealed record QuadrupedLegs(Limb FrontRight, Limb FrontLeft, HindLimb HindRight, HindLimb HindLeft);
