using System.Numerics;

/// <summary>
/// A radial walker: a body on a hub held up by legs spaced evenly round it, like a spider or a walking engine. Bones:
/// "root" at the ground origin; "hub" where the legs join; "body" from the hub up to the body's top, carrying the hull;
/// "top" above it, for horns, masts and finials; and per leg (see <see cref="LegBones"/>) a thigh, a shin and a foot.
/// The legs hang from the hub, so tilting "body" (for example toward the viewer) turns the hull alone and leaves the
/// stance planted. The lowest toe stands on the ground.
/// </summary>
public sealed class SpiderRig : ProceduralRig
{
    private readonly int[] _feet;

    /// <param name="legs">Where the legs reach.</param>
    /// <param name="hub">The height of the hub, where the body sits on its legs.</param>
    /// <param name="top">The height of the body's top.</param>
    public SpiderRig(LegPlan legs, float hub, float top)
        : base(Spec(legs, hub, top))
    {
        _feet = [.. Enumerable.Range(1, legs.Count).Select(k => this[LegBones.Foot(k)])];
    }

    protected override Matrix4x4 Ground(Matrix4x4[] skin) => PlantedOn(skin, _feet);

    private static List<BoneSpec> Spec(LegPlan legs, float hub, float top)
    {
        if (!(hub > 0 && top > hub && legs.Count > 0)) throw new ArgumentException("A walker needs legs, and a body rising above its hub.");
        var bones = new List<BoneSpec>
        {
            new("root", null, Vector3.Zero, new Vector3(0, 0.1f, 0)),
            new("hub", "root", new Vector3(0, hub, 0), new Vector3(0, hub + 0.1f, 0)),
            new("body", "hub", new Vector3(0, hub, 0), new Vector3(0, top, 0)),
            new("top", "body", new Vector3(0, top, 0), new Vector3(0, top + 0.2f, 0)),
        };
        for (int k = 1; k <= legs.Count; k++)
        {
            Vector3[] j = legs.Joints(k);
            bones.Add(new(LegBones.Thigh(k), "hub", j[0], j[1]));
            bones.Add(new(LegBones.Shin(k), LegBones.Thigh(k), j[1], j[2]));
            bones.Add(new(LegBones.Foot(k), LegBones.Shin(k), j[2], j[3]));
        }
        return bones;
    }
}
