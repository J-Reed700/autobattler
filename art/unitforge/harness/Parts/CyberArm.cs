using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// A mechanical arm on one side of the standard rig: the limb repainted as a dark frame, sheathed in segmented capsule plates
/// down the upper arm and forearm, a ball joint at the elbow and a domed cap on the shoulder. <see cref="Mass"/> above 1
/// swells the plates and the cap for a heavier rank.
/// </summary>
public sealed record CyberArm : IPart
{
    /// <summary>The upper arm's plates as (start, end, radius) along the bone from the shoulder, in metres.</summary>
    private static (float From, float To, float R)[] Upper => [(0.035f, 0.14f, 0.068f), (0.15f, 0.25f, 0.062f)];

    /// <summary>The forearm's plates, the same way from the elbow.</summary>
    private static (float From, float To, float R)[] Lower => [(0.03f, 0.13f, 0.058f), (0.14f, 0.24f, 0.05f)];

    /// <summary>The side the arm replaces: ".L" or ".R".</summary>
    public string Side { get; init; } = ".R";

    public MaterialSlot Frame { get; init; } = MaterialSlot.Gunmetal;

    public MaterialSlot Plates { get; init; } = MaterialSlot.Armor;

    /// <summary>The hand, when it should differ from the frame: a dark fist on a dark arm is lost against the floor.</summary>
    public MaterialSlot? Fist { get; init; }

    /// <summary>The elbow joint and the plates' edging.</summary>
    public MaterialSlot Joint { get; init; } = MaterialSlot.Trim;

    public float Mass { get; init; } = 1f;

    public void Attach(UnitBuild u)
    {
        u.Paint(Frame, [$"upper_arm{Side}", $"forearm{Side}"]);
        u.Paint(Fist ?? Frame, Hands.Of($"hand{Side}"));
        Sheathe(u, $"upper_arm{Side}", Upper);
        Sheathe(u, $"forearm{Side}", Lower);
        Vector3 elbow = u.Rig.Head[u.Rig[$"forearm{Side}"]];
        u.Rigid($"forearm{Side}", Ball(Joint, 0.042f * Mass, 10), At(elbow));
        Vector3 shoulder = u.Rig.Head[u.Rig[$"upper_arm{Side}"]], outward = Outward(u, $"upper_arm{Side}");
        Matrix4x4 cap = Matrix4x4.CreateScale(Mass) * Matrix4x4.CreateFromQuaternion(Between(Vector3.UnitY, Vector3.Normalize(outward + new Vector3(0, 0.9f, 0)))) * At(shoulder + (outward * 0.03f) + new Vector3(0, 0.03f, 0));
        u.Rigid($"upper_arm{Side}", Dome(Plates, 0.095f, 0.07f, seg: 14), cap);
    }

    /// <summary>Capsule plates ringing <paramref name="bone"/> between the given distances along it.</summary>
    private void Sheathe(UnitBuild u, string bone, (float From, float To, float R)[] plates)
    {
        Vector3 head = u.Rig.Head[u.Rig[bone]], along = Outward(u, bone);
        Matrix4x4 lay = Matrix4x4.CreateFromQuaternion(Between(Vector3.UnitY, along)) * At(head);
        foreach (var (from, to, r) in plates)
        {
            float radius = r * Mass, mid = (from + to) / 2f;
            Vector2[] profile = [V(radius * 0.86f, from), V(radius, from + 0.02f), V(radius, to - 0.02f), V(radius * 0.86f, to)];
            u.Rigid(bone, Shell(Plates, profile, 0.016f, 360f, null, 90f, 12), lay);
            u.Rigid(bone, Shell(Joint, [V(radius * 0.9f, mid - 0.006f), V(radius * 0.9f + 0.004f, mid + 0.006f)], 0.012f, 360f, null, 90f, 12), lay);
        }
    }

    private static Vector3 Outward(UnitBuild u, string bone) => Vector3.Normalize(u.Rig.Tail[u.Rig[bone]] - u.Rig.Head[u.Rig[bone]]);
}
