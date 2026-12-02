using System.Numerics;

/// <summary>
/// A six-legged crawler facing +Z, built from an <see cref="InsectPlan"/>. Bones: "root" at the ground origin; "body"
/// from the waist forward to the chest, carrying the middle and rear legs; "abdomen" from the waist back to the tail;
/// "chest" from the body forward to the neck, carrying the front legs and the head; "head" from the neck to the snout;
/// "antenna.L"/"antenna.R" from the brow; and per leg (see <see cref="LegBones"/>) a thigh, a shin and a foot, numbered
/// in pairs front to back with odd legs on the left (+X). Tilting "chest" rears the front of the body with its legs and
/// head while the other four legs stay planted; <see cref="ProceduralRig.Lift"/> on a thigh raises that leg off the
/// ground. The lowest toe stands on the ground.
/// </summary>
public sealed class InsectRig : ProceduralRig
{
    private const int Legs = 6;

    private readonly int[] _feet;

    public InsectRig(InsectPlan plan)
        : base(Spec(plan))
    {
        _feet = [.. Enumerable.Range(1, Legs).Select(k => this[LegBones.Foot(k)])];
    }

    protected override Matrix4x4 Ground(Matrix4x4[] skin) => PlantedOn(skin, _feet);

    private static List<BoneSpec> Spec(InsectPlan p)
    {
        if (!(p.Tail < p.Waist && p.Waist < p.Chest && p.Chest < p.Neck && p.Neck < p.Snout && p.Pairs.Length == Legs / 2))
        {
            throw new ArgumentException("A crawler runs tail < waist < chest < neck < snout along z, with three leg pairs.");
        }
        Vector3 At(float z) => new(0, p.Height, z);
        var mirror = new Vector3(-1, 1, 1);
        var bones = new List<BoneSpec>
        {
            new("root", null, Vector3.Zero, new Vector3(0, 0.1f, 0)),
            new("body", "root", At(p.Waist), At(p.Chest)),
            new("abdomen", "body", At(p.Waist), At(p.Tail)),
            new("chest", "body", At(p.Chest), At(p.Neck)),
            new("head", "chest", At(p.Neck), At(p.Snout)),
            new("antenna.L", "head", p.Brow, p.Feeler),
            new("antenna.R", "head", p.Brow * mirror, p.Feeler * mirror),
        };
        for (int k = 1; k <= Legs; k++)
        {
            Vector3[] j = p.Joints(k);
            bones.Add(new(LegBones.Thigh(k), k <= 2 ? "chest" : "body", j[0], j[1]));
            bones.Add(new(LegBones.Shin(k), LegBones.Thigh(k), j[1], j[2]));
            bones.Add(new(LegBones.Foot(k), LegBones.Shin(k), j[2], j[3]));
        }
        return bones;
    }
}
