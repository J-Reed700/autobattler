using PixelForge.Anatomy;

namespace AstralBreach.Art.Units.Humans;

/// <summary>
/// A humanoid unit solved but not yet sculpted: its skeleton, the stance it was posed from, and the grips of what
/// its fists close on. Tests read it to hold every figure to the anatomy rules without rendering a pixel.
/// </summary>
public sealed record HumanRig(HumanSkeleton Skeleton, Stance Stance, HandGrip MainGrip, HandGrip OffGrip)
{
    /// <summary>Whether the off fist closes on a haft, the main weapon's or a blade of its own, rather than hanging free.</summary>
    public bool OffHandGrips => Stance.TwoHanded || Stance.OffHandBlade is not null;
}
