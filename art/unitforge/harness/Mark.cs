using System.Numerics;

/// <summary>A hand-drawn feature pinned to a bone: a bind-space point and outward normal, and the pixels it draws there.</summary>
public sealed record Mark(int Bone, Vector3 At, Vector3 Normal, Feature Draw);
