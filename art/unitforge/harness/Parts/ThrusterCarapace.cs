using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// An aerodynamic swept wedge carapace for a mechanical beetle or skimmer drone, with a gunmetal under-chassis,
/// dorsal racing stripe, optional layered elite armour plates, a bold flared rear thruster bell with glowing exhaust
/// jet, an armored forward visor head with mandible prongs, and an optional swept dorsal tail fin.
/// </summary>
public sealed record ThrusterCarapace : IPart
{
    /// <summary>
    /// Whether to bolt extra dorsal and flank armour plates and a thicker thruster cowl (elite/champion).
    /// </summary>
    public bool Armoured { get; init; }

    /// <summary>Whether to mount a swept dorsal tail fin above the rear carapace (champion).</summary>
    public bool TailFin { get; init; }

    public MaterialSlot Shell { get; init; } = MaterialSlot.Armor;

    public MaterialSlot Plate { get; init; } = MaterialSlot.Plate;

    public MaterialSlot Trim { get; init; } = MaterialSlot.Trim;

    public MaterialSlot Chassis { get; init; } = MaterialSlot.Gunmetal;

    public MaterialSlot Recess { get; init; } = MaterialSlot.Abyss;

    public MaterialSlot Glow { get; init; } = MaterialSlot.Energy;

    public MaterialSlot Exhaust { get; init; } = MaterialSlot.Lava;

    public void Attach(UnitBuild u)
    {
        AttachChassis(u);
        AttachWedge(u);
        AttachHead(u);
        AttachThruster(u);
        if (TailFin) AttachTailFin(u);
    }

    private void AttachChassis(UnitBuild u)
    {
        u.Rigid("body", Box(Chassis, 0.44f, 0.15f, 0.86f, 0.025f), At(0f, 0.295f, 0.05f));
        u.Rigid("chest", Box(Chassis, 0.34f, 0.13f, 0.34f, 0.02f), At(0f, 0.295f, 0.44f));
    }

    private void AttachWedge(UnitBuild u)
    {
        Vector2[] wedge =
        [
            V(-0.62f, 0.30f), V(0.68f, 0.30f), V(0.56f, 0.42f), V(0.14f, 0.57f),
            V(-0.28f, 0.63f), V(-0.60f, 0.57f),
        ];
        float width = Armoured ? 0.68f : 0.60f;
        Shape hull = Slab(Shell, width, 0.045f, wedge).Moved(Rot(0f, -90f, 0f));
        u.Rigid("body", hull, Id);

        Vector3[] stripe = [new(0f, 0.40f, 0.56f), new(0f, 0.55f, 0.14f), new(0f, 0.61f, -0.32f)];
        u.Rigid("body", Tube(Trim, stripe, [0.062f, 0.074f, 0.066f], 6, flatten: 0.45f, up: Vector3.UnitY), Id);

        if (Armoured)
        {
            Vector2[] cap = [V(-0.48f, 0.56f), V(0.20f, 0.50f), V(0.06f, 0.63f), V(-0.36f, 0.67f)];
            u.Rigid("body", Slab(Plate, 0.52f, 0.03f, cap).Moved(Rot(0f, -90f, 0f)), Id);
            Vector3[] capStripe = [new(0f, 0.63f, 0.08f), new(0f, 0.66f, -0.34f)];
            u.Rigid("body", Tube(Trim, capStripe, [0.055f, 0.055f], 6, flatten: 0.4f, up: Vector3.UnitY), Id);
            foreach (float side in new[] { 1f, -1f })
            {
                u.Rigid("body", Box(Plate, 0.08f, 0.13f, 0.56f, 0.018f), Rot(0f, 0f, side * -12f) * At(side * 0.35f,
                    0.41f, -0.10f));
            }
        }
    }

    private void AttachHead(UnitBuild u)
    {
        u.Rigid("head", Box(Chassis, 0.30f, 0.14f, 0.28f, 0.025f), At(0f, 0.28f, 0.66f));
        u.Rigid("head", Box(Shell, 0.34f, 0.08f, 0.28f, 0.02f), Rot(8f) * At(0f, 0.36f, 0.64f));
        u.Rigid("head", Box(Recess, 0.28f, 0.09f, 0.09f, 0.008f), At(0f, 0.295f, 0.77f));
        foreach (float side in new[] { 1f, -1f })
        {
            Vector3[] prong = [new(side * 0.11f, 0.22f, 0.72f), new(side * 0.12f, 0.22f, 0.87f), new(side * 0.07f,
                0.23f, 0.96f)];
            u.Rigid("head", Tube(Plate, prong, [0.03f, 0.024f, 0.014f], 6), Id);
        }
    }

    private void AttachThruster(UnitBuild u)
    {
        Matrix4x4 mount = Rot(-76f, 0f, 0f) * At(0f, 0.47f, -0.52f);
        float cowlScale = Armoured ? 1.18f : 1f;
        Vector2[] bell =
        [
            V(0f, -0.04f), V(0.14f * cowlScale, -0.04f), V(0.16f * cowlScale, 0.10f),
            V(0.25f * cowlScale, 0.29f), V(0.27f * cowlScale, 0.38f), V(0.18f * cowlScale, 0.38f),
            V(0.13f * cowlScale, 0.18f), V(0f, 0.14f),
        ];
        u.Rigid("abdomen", Shape.Lathe(Plate, bell, 16, smoothProfile: false), mount);
        u.Rigid("abdomen", Cyl(Chassis, 0.185f * cowlScale, 0.16f, 14, 0.012f), At(0f, 0.04f, 0f) * mount);
        u.Rigid("abdomen", Cyl(Trim, 0.265f * cowlScale, 0.045f, 16, 0.006f), At(0f, 0.34f, 0f) * mount);
        if (Armoured)
        {
            u.Rigid("abdomen", Shell(Shell, [V(0.24f * cowlScale, 0.08f), V(0.29f * cowlScale, 0.28f)],
                0.045f, 220f, null, 90f, 14), Rot(0f, 180f, 0f) * mount);
        }
        u.Rigid("abdomen", Ball(Exhaust, 0.165f * cowlScale, 0.16f, 0.165f * cowlScale, 12, 6), At(0f, 0.36f,
            0f) * mount);
        u.Rigid("abdomen", Spike(Glow, 0.145f * cowlScale, 0.42f, 10), At(0f, 0.38f, 0f) * mount);
    }

    private void AttachTailFin(UnitBuild u)
    {
        Vector2[] fin =
        [
            V(-0.54f, 0.56f), V(-0.08f, 0.58f), V(-0.44f, 1.12f), V(-0.78f, 1.18f), V(-0.66f, 0.78f),
        ];
        u.Rigid("body", Slab(Shell, 0.062f, 0.012f, fin).Moved(Rot(0f, -90f, 0f)), Id);
        Vector2[] trim =
        [
            V(-0.18f, 0.58f), V(-0.08f, 0.58f), V(-0.44f, 1.12f), V(-0.52f, 1.10f),
        ];
        u.Rigid("body", Slab(Trim, 0.068f, 0.008f, trim).Moved(Rot(0f, -90f, 0f)), Id);
    }
}
