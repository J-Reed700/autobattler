using System.Numerics;

/// <summary>
/// Where a barrel is: the <see cref="Fore"/> fist that will hold it, the <see cref="Bone"/> and <see cref="Frame"/>
/// carrying a point on its axis, and the <see cref="Along"/> direction it runs, seen in the stance.
/// </summary>
public readonly record struct HeldBarrel(string Fore, string Bone, Matrix4x4 Frame, Vector3 Along);
