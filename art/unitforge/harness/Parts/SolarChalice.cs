using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// A ritual chalice gripped by its stem in <see cref="Hand"/> along <see cref="Aim"/> in the unit's stance: a slim
/// stem wrapped inside the fist above a round pommel, a knopped collar, and a flared metallic cup cradling a glowing
/// sun orb. Optional upgrades add a vertical crescent-ring halo around the orb and radial solar rays for higher
/// tiers.
/// </summary>
public sealed record SolarChalice : IPart
{
    public string Hand { get; init; } = "hand.L";

    /// <summary>Direction the chalice stem runs up from the fist in the unit's stance.</summary>
    public Vector3 Aim { get; init; } = new(0.08f, 1f, 0.05f);

    /// <summary>Overall scale of the chalice about the fist.</summary>
    public float Scale { get; init; } = 1f;

    /// <summary>The cup, stem, and pommel.</summary>
    public MaterialSlot Cup { get; init; } = MaterialSlot.Trim;

    /// <summary>The rim band and collar knop.</summary>
    public MaterialSlot Trim { get; init; } = MaterialSlot.Plate;

    /// <summary>The glowing orb cradled in the cup.</summary>
    public MaterialSlot Core { get; init; } = MaterialSlot.Lava;

    /// <summary>Optional vertical ring framing the orb above the cup.</summary>
    public bool Ring { get; init; }

    /// <summary>Optional solar flame and rays crowning the orb.</summary>
    public bool Rays { get; init; }

    public void Attach(UnitBuild u)
    {
        Matrix4x4 fist = Matrix4x4.CreateScale(Scale) * Hands.Grip(u, Hand, Aim);
        u.Rigid(Hand, Tube(Cup, [new(0f, -0.085f, 0f), new(0f, 0.11f, 0f)], [0.015f, 0.015f], 8), fist);
        u.Rigid(Hand, Ball(Cup, 0.026f, 8), At(0f, -0.098f, 0f) * fist);
        u.Rigid(Hand, Ball(Cup, 0.025f, 8), At(0f, 0.088f, 0f) * fist);
        Vector2[] bowl = [V(0.022f, 0.1f), V(0.054f, 0.142f), V(0.078f, 0.18f), V(0.084f, 0.205f)];
        u.Rigid(Hand, Shell(Cup, bowl, 0.014f, 360f, null, 90f, 14), fist);
        u.Rigid(Hand, Shell(Trim, [V(0.082f, 0.19f), V(0.088f, 0.21f)], 0.014f, 360f, null, 90f, 14), fist);
        Vector3 orb = new(0f, 0.26f, 0f);
        u.Rigid(Hand, Ball(Core, 0.066f, 12), At(orb) * fist);
        if (Ring)
        {
            Matrix4x4 face = StanceSpace.TurnedToward(u, Hand, At(orb) * fist, ScreenPlane.Toward(u));
            foreach (Vector2[] quad in Polygons.Band(Polygons.Regular(16, 0.132f), 0.03f))
                u.Rigid(Hand, Slab(Cup, 0.014f, 0.002f, quad), At(0f, 0f, -0.014f) * face);
            if (Rays) AttachRays(u, face);
        }
        else if (Rays)
        {
            Matrix4x4 face = StanceSpace.TurnedToward(u, Hand, At(orb) * fist, ScreenPlane.Toward(u));
            AttachRays(u, face);
        }
    }

    private void AttachRays(UnitBuild u, Matrix4x4 face)
    {
        for (int k = 0; k < 5; k++)
        {
            float a = (MathF.PI * 0.15f) + (MathF.PI * 0.7f * k / 4f);
            float r = 0.112f;
            Shape spike = Slab(Core, 0.014f, 0.003f, V(-0.018f, 0f), V(0.018f, 0f), V(0f, 0.075f));
            u.Rigid(Hand, spike.Moved(Matrix4x4.CreateRotationZ(a - (MathF.PI * 0.5f)) * At(r * MathF.Cos(a),
                r * MathF.Sin(a), 0f)), face);
        }
    }
}
