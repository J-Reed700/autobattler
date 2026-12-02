using System.Numerics;

/// <summary>
/// A static structure standing straight up the Y axis: pylons, spires, turrets, totems, dishes. Bones: "root" at the ground
/// origin; "base" from the ground to the plinth top; "shaft" from there to the shaft top; "ring" on the shaft at
/// a fraction of its height, for collars, discs and gallery rings; and "crown" from the shaft top to the top, for
/// cradles, dishes and finials. Tilt the crown or the ring to turn a dish, disc or canopy toward the viewer. A structure
/// is built standing on the ground and every bone turns about its own head, so it is never re-planted.
/// </summary>
public sealed class StructureRig : ProceduralRig
{
    /// <param name="plinth">The plinth's top: where the base ends and the shaft begins.</param>
    /// <param name="shaft">The shaft's top: where the crown begins.</param>
    /// <param name="top">The crown's top.</param>
    /// <param name="ring">Where the ring sits, as a fraction of the shaft's height.</param>
    public StructureRig(float plinth, float shaft, float top, float ring = 0.5f)
        : base(Spec(plinth, shaft, top, ring))
    {
    }

    protected override Matrix4x4 Ground(Matrix4x4[] skin) => Matrix4x4.Identity;

    private static BoneSpec[] Spec(float plinth, float shaft, float top, float ring)
    {
        if (!(plinth > 0 && shaft > plinth && top > shaft && ring is > 0 and < 1)) throw new ArgumentException("A structure rises plinth < shaft < top, with its ring part-way up the shaft.");
        float ringY = float.Lerp(plinth, shaft, ring);
        return
        [
            new("root", null, Vector3.Zero, new Vector3(0, 0.1f, 0)),
            new("base", "root", Vector3.Zero, new Vector3(0, plinth, 0)),
            new("shaft", "base", new Vector3(0, plinth, 0), new Vector3(0, shaft, 0)),
            new("ring", "shaft", new Vector3(0, ringY, 0), new Vector3(0, ringY + ((shaft - plinth) * 0.1f), 0)),
            new("crown", "shaft", new Vector3(0, shaft, 0), new Vector3(0, top, 0)),
        ];
    }
}
