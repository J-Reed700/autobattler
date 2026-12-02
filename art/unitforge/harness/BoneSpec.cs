using System.Numerics;

/// <summary>
/// One bone of a hand-written skeleton, in bind space: its name, its parent (null for the root, and always listed before
/// its children), its head, and its tail (null takes the head of its first child).
/// </summary>
public sealed record BoneSpec(string Name, string? Parent, Vector3 Head, Vector3? Tail = null);
