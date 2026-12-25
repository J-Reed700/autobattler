namespace PixelForge.Anatomy;

/// <summary>Torso and head rotation angles (degrees) for a heavy mech pose.</summary>
public readonly record struct MechAngles(float YawDegrees, float LeanDegrees, float HeadTurnDegrees = 0f);
