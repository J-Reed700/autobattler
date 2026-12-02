/// <summary>
/// The bone names every hand-written walker uses for its numbered legs (1 up), so leg parts work on any of them: a thigh
/// from the hip to the knee, a shin from the knee to the ankle, and a foot from the ankle to the toe on the ground.
/// </summary>
public static class LegBones
{
    public static string Thigh(int leg) => $"thigh{leg}";

    public static string Shin(int leg) => $"shin{leg}";

    public static string Foot(int leg) => $"foot{leg}";

    /// <summary>How many numbered legs a skeleton has.</summary>
    public static int Count(ISkeleton rig)
    {
        int n = 0;
        while (rig.Index.ContainsKey(Thigh(n + 1))) n++;
        return n;
    }
}
