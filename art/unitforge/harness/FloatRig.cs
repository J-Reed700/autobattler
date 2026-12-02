using System.Numerics;

/// <summary>
/// A floater hovering clear of the ground: a jellyfish, a wisp, a drifting eye or a hovering engine. Bones: "root" at the
/// ground origin, under the body; "body" from the hover height up to the body's top, carrying the hull and everything
/// hung from it; and "crown" from the body's top up to the crown's, for an apex, buds, horns or a finial. Tilt "body" to
/// lean the whole floater, toward the viewer or into its drift, and "crown" to cant its top alone. A floater is built
/// where it hovers and never planted, so its height above the ground is the design's own, and the board draws its
/// shadow on the ground below the root.
/// </summary>
public sealed class FloatRig : ProceduralRig
{
    /// <param name="hover">The height of the body's underside above the ground.</param>
    /// <param name="top">The height of the body's top.</param>
    /// <param name="crown">The height of the crown's top.</param>
    public FloatRig(float hover, float top, float crown)
        : base(Spec(hover, top, crown))
    {
    }

    protected override Matrix4x4 Ground(Matrix4x4[] skin) => Matrix4x4.Identity;

    private static BoneSpec[] Spec(float hover, float top, float crown)
    {
        if (!(hover > 0 && top > hover && crown > top)) throw new ArgumentException("A floater hovers above the ground and rises hover < top < crown.");
        return
        [
            new("root", null, Vector3.Zero, new Vector3(0, 0.1f, 0)),
            new("body", "root", new Vector3(0, hover, 0), new Vector3(0, top, 0)),
            new("crown", "body", new Vector3(0, top, 0), new Vector3(0, crown, 0)),
        ];
    }
}
