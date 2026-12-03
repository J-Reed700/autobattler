using System.Numerics;
using PixelForge.Sdf;
using static Kit;

/// <summary>
/// A stepped brass telescope cannon mounted on a trunnion cradle over a walker body, with a flared glowing
/// sun-lens muzzle, nested gyroscopic sight rings, optional heavy barrel bands, blazing cooling coils, and
/// a crowning solar crest atop the sight cage.
/// </summary>
public sealed record TelescopeCannon : IPart
{
    /// <summary>The turret body bone.</summary>
    public string Bone { get; init; } = "body";

    /// <summary>Trunnion pivot position in bind space.</summary>
    public Vector3 Pivot { get; init; } = new(0f, 1.18f, 0f);

    /// <summary>Aim direction of the cannon barrel in the stance.</summary>
    public Vector3 Aim { get; init; } = new(-0.9f, 0.25f, 0.34f);

    /// <summary>Total forward barrel length from trunnion to muzzle.</summary>
    public float Length { get; init; } = 1.06f;

    /// <summary>Radius of the nested gyroscopic sight cage rings.</summary>
    public float CageRadius { get; init; } = 0.25f;

    /// <summary>Adds a third outer gimbal ring and wider barrel collars when true.</summary>
    public bool Heavy { get; init; }

    /// <summary>Adds glowing cooling coils around the rear/mid barrel when set.</summary>
    public MaterialSlot? CoolingCoils { get; init; }

    /// <summary>Adds a solar starburst crest atop the gyro sight cage when set.</summary>
    public MaterialSlot? SolarCrest { get; init; }

    /// <summary>The bronze stepped cannon barrel.</summary>
    public MaterialSlot Barrel { get; init; } = MaterialSlot.Armor;

    /// <summary>The iron breech block and trunnion cradle.</summary>
    public MaterialSlot Cradle { get; init; } = MaterialSlot.Plate;

    /// <summary>The brass barrel bands and gyroscopic sight rings.</summary>
    public MaterialSlot Brass { get; init; } = MaterialSlot.Trim;

    /// <summary>The glowing sun-lens inside the muzzle.</summary>
    public MaterialSlot Lens { get; init; } = MaterialSlot.Crystal;

    /// <summary>The glowing core of the solar crest.</summary>
    public MaterialSlot CoreGlow { get; init; } = MaterialSlot.Energy;

    public void Attach(UnitBuild u)
    {
        Vector3 dir = Vector3.Normalize(Aim);
        Matrix4x4 barrel = Matrix4x4.CreateFromQuaternion(Between(Vector3.UnitY, dir)) * At(Pivot);
        AttachCradleAndBarrel(u, barrel);
        AttachSightCage(u, barrel);
        if (CoolingCoils is { } coils) AttachCoolingCoils(u, barrel, coils);
        if (SolarCrest is { } crest) AttachSolarCrest(u, crest);
    }

    private void AttachCradleAndBarrel(UnitBuild u, Matrix4x4 barrel)
    {
        u.Rigid(Bone, Box(Cradle, 0.24f, 0.22f, 0.24f, 0.02f), At(Pivot - new Vector3(0f, 0.11f, 0f)));
        u.Rigid(Bone, Cyl(Brass, 0.09f, 0.28f, 10).Moved(Rot(0f, 0f, 90f)), At(Pivot));
        float bandW = Heavy ? 0.068f : 0.044f;
        float s1 = Length * 0.34f, s2 = Length * 0.68f, s3 = Length * 0.89f;
        u.Rigid(Bone, Cyl(Cradle, 0.128f, 0.34f, 12), At(0f, -0.14f, 0f) * barrel);
        u.Rigid(Bone, Cyl(Brass, 0.138f, 0.055f, 12), At(0f, -0.31f, 0f) * barrel);
        u.Rigid(Bone, Cyl(Barrel, 0.112f, s1 + 0.06f, 12), At(0f, s1 * 0.5f, 0f) * barrel);
        u.Rigid(Bone, Cyl(Barrel, 0.09f, (s2 - s1) + 0.04f, 12), At(0f, (s1 + s2) * 0.5f, 0f) * barrel);
        u.Rigid(Bone, Cyl(Barrel, 0.07f, (s3 - s2) + 0.04f, 12), At(0f, (s2 + s3) * 0.5f, 0f) * barrel);
        Vector2[] bell = [V(0f, s3), V(0.074f, s3), V(0.124f, Length), V(0.092f, Length), V(0.058f, s3 + 0.02f),
            V(0f, s3 + 0.02f)];
        u.Rigid(Bone, Shape.Lathe(Barrel, bell, 14), barrel);
        u.Rigid(Bone, Ball(Lens, 0.084f, 0.056f, 0.084f, 12, 6), At(0f, Length - 0.02f, 0f) * barrel);
        foreach (var (y, r) in new[] { (0.04f, 0.126f), (s1, 0.12f), (s2, 0.098f), (s3, 0.086f),
            (Length - 0.015f, 0.13f) })
        {
            u.Rigid(Bone, Cyl(Brass, r, bandW, 12), At(0f, y, 0f) * barrel);
        }
    }

    private static Matrix4x4 BarrelFrame(Vector3 dir, Vector3 origin)
    {
        Vector3 sideAxis = Vector3.Normalize(Vector3.Cross(dir, Vector3.UnitY));
        Vector3 upAxis = Vector3.Cross(sideAxis, dir);
        return new Matrix4x4(
            sideAxis.X, sideAxis.Y, sideAxis.Z, 0f,
            dir.X, dir.Y, dir.Z, 0f,
            upAxis.X, upAxis.Y, upAxis.Z, 0f,
            origin.X, origin.Y, origin.Z, 1f);
    }

    private void AttachSightCage(UnitBuild u, Matrix4x4 barrel)
    {
        float tube = Heavy ? 0.031f : 0.030f;
        Vector3 dir = Vector3.Normalize(Aim);
        Matrix4x4 cage = BarrelFrame(dir, Pivot + (dir * (Length * 0.24f)));
        u.Rigid(Bone, Torus.Of(Brass, CageRadius, tube, 24, 8), cage);
        u.Rigid(Bone, Torus.Of(Brass, CageRadius, tube, 24, 8), Rot(0f, 0f, 90f) * cage);
        Shape pin = Ball(Brass, tube * 1.45f, 8);
        u.Rigid(Bone, pin, At(0f, 0f, CageRadius) * cage);
        u.Rigid(Bone, pin, At(0f, 0f, -CageRadius) * cage);
        if (!Heavy) return;
        float outerR = CageRadius * 1.24f;
        u.Rigid(Bone, Torus.Of(Brass, outerR, 0.029f, 28, 8), Rot(0f, 0f, 90f) * cage);
        Shape lug = Ball(Brass, 0.042f, 8);
        u.Rigid(Bone, lug, At(0f, 0f, outerR) * cage);
        u.Rigid(Bone, lug, At(0f, 0f, -outerR) * cage);
        u.Rigid(Bone, lug, At(0f, outerR, 0f) * cage);
        u.Rigid(Bone, lug, At(0f, -outerR, 0f) * cage);
    }

    private void AttachCoolingCoils(UnitBuild u, Matrix4x4 barrel, MaterialSlot coils)
    {
        foreach (float y in new[] { 0.42f, 0.52f, 0.62f, 0.72f })
        {
            float r = y < 0.7f ? 0.126f : 0.106f;
            u.Rigid(Bone, Torus.Of(coils, r, 0.028f, 16, 6), At(0f, y, 0f) * barrel);
        }
        Matrix4x4 breech = BarrelFrame(Vector3.Normalize(Aim), Pivot);
        Vector3[] conduit =
        [
            new(0.116f, -0.27f, 0.055f),
            new(0.136f, -0.14f, 0.075f),
            new(0.122f, 0.01f, 0.065f),
        ];
        Symmetry.Pair(u, Bone, Tube(coils, conduit, [0.020f, 0.022f, 0.018f], 6), Id, breech);
    }

    private void AttachSolarCrest(UnitBuild u, MaterialSlot crest)
    {
        float ringTop = Heavy ? CageRadius * 1.24f : CageRadius;
        Vector3 dir = Vector3.Normalize(Aim);
        Vector3 sideAxis = Vector3.Normalize(Vector3.Cross(dir, Vector3.UnitY));
        Vector3 upAxis = Vector3.Cross(sideAxis, dir);
        Vector3 cageTop = Pivot + (dir * (Length * 0.24f)) + (upAxis * ringTop)
            + new Vector3(0f, 0.22f, 0f);
        Matrix4x4 top = ViewerFrame.On(u, "top", cageTop, 0f);
        u.Rigid("top", Cyl(crest, 0.048f, 0.22f, 8), At(0f, -0.17f, 0f) * top);
        u.Rigid("top", Stars.Rose(crest, 8, 0.29f, 0.032f, minor: 0.72f, waist: 0.44f), top);
        u.Rigid("top", Stars.FourPoint(CoreGlow, 0.145f, 0.040f, 0.34f), At(0f, 0f, 0.004f) * top);
    }
}
