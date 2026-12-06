using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;
using static Kit;
using static MutedStyles;

/// <summary>
/// Solstice Channeler: a slim deep-cowled acolyte in a deep-purple robe with bell sleeves, an ivory tabard cinched
/// by a rope belt and sun buckle, bare hands emerging from the sleeves with his left arm extended cleanly out from
/// his side holding an upright gilded solar chalice brimming with sunfire while his right swings a burning sun
/// censer out in front on a heavy chain. Elite adds plated cowl armour with a gilded brow band, lamed violet
/// pauldrons, gilded cuffs, a gold-plated reinforced tabard, a caged sun-ring censer and a halo ring around the
/// chalice sun; champion crowns the cowl with an eclipse corona behind the head and crowns both censer and chalice
/// in solar flame.
/// </summary>
public static partial class Designs
{
    private static UnitBuild EclipseSunAcolyte(Tier tier)
    {
        bool elite = tier >= Tier.Elite, king = tier == Tier.Champion;
        var u = new UnitBuild(Ual, UnitFaction.Eclipse)
            .Standing("Spell_Simple_Idle_Loop", 0.3f)
            .Body(["head"], ("M_Main", MaterialSlot.Cloth), ("M_Joints", MaterialSlot.Gunmetal))
            .Paint(MaterialSlot.Skin, [.. Hands.Of("hand.L"), .. Hands.Of("hand.R")])
            .Bone("head", 1.08f, 1.08f)
            .Bones(0.94f, 1f, "spine.001", "spine.002")
            .Bones(1.22f, 1f, "upper_arm.L", "upper_arm.R")
            .Style(MaterialSlot.Plate, SurfaceStyle.Satin(Rgb.FromHex("#e8d8b0")))
            .Style(MaterialSlot.Trim, Dulled("#f0c050", 0.14f))
            .Style(MaterialSlot.Lava, Capped("#ff7a1a"))
            .Style(MaterialSlot.Skin, HumanHead.Flesh("#d29a70"))
            .Scaled(0.95f * tier.Size());
        TokenStance.Square(u, headOn: true);
        AcolytePose(u);
        u.With(new DeepCowl
            {
                Cloth = MaterialSlot.Cloth, Rim = MaterialSlot.Hide, Hem = MaterialSlot.Trim,
                Shadow = MaterialSlot.Abyss, Tail = king ? 0f : 0.75f,
                Band = elite ? MaterialSlot.Trim : null, Plating = elite ? MaterialSlot.Armor : null,
            },
            Faces.Executioner("#d47aff", "#f6ebff"),
            new Robe { Cloth = MaterialSlot.Cloth, Trim = MaterialSlot.Trim, Sash = null, Buckle = null },
            AcolyteCenser(tier),
            AcolyteChalice(tier));
        AcolyteTabard(u, elite);
        if (elite) u.With(
            new PlatePauldrons { Seat = Seat.On("shoulder.L").Then(Matrix4x4.CreateTranslation(0.01f, -0.02f, 0f)),
                Plate = MaterialSlot.Armor, Trim = MaterialSlot.Armor, Lames = 2, Size = 0.86f },
            new Cape { Cloth = MaterialSlot.Hide, Trim = MaterialSlot.Trim, Collar = false, Hem = 0.34f,
                Flare = king ? 1.7f : 1.45f });
        if (king) u.With(new Corona { Centre = new Vector3(0f, 1.72f, -0.22f), Radius = 0.19f, Long = 0.13f,
            Short = 0.08f });
        return u;
    }

    private static void AcolytePose(UnitBuild u)
    {
        Posing.Mirror(u, ".R", "spine.003", "shoulder");
        Reach.Aim(u, "upper_arm.R", "shoulder.R", new Vector3(-0.62f, -0.68f, 0.38f));
        Reach.Aim(u, "forearm.R", "upper_arm.R", new Vector3(-0.72f, 0.12f, 0.68f));
        Reach.Aim(u, "upper_arm.L", "shoulder.L", new Vector3(0.74f, -0.64f, 0.14f));
        Reach.Aim(u, "forearm.L", "upper_arm.L", new Vector3(0.72f, 0.54f, 0.42f));
    }

    private static SolarChalice AcolyteChalice(Tier tier) => new()
    {
        Hand = "hand.L", Aim = new Vector3(0.06f, 1f, 0.04f),
        Scale = tier >= Tier.Elite ? 1.08f : 1f,
        Trim = tier >= Tier.Elite ? MaterialSlot.Trim : MaterialSlot.Plate,
        Ring = tier >= Tier.Elite, Rays = tier == Tier.Champion,
    };

    private static SunCenser AcolyteCenser(Tier tier) => tier switch
    {
        Tier.Standard => new SunCenser { Hand = "hand.R", Aim = new Vector3(-0.52f, 0.74f, 0.42f),
            Hang = new Vector3(-0.18f, -1f, 0.06f), Haft = 0.28f, Links = 4, Bowl = 0.1f },
        Tier.Elite => new SunCenser { Hand = "hand.R", Aim = new Vector3(-0.52f, 0.74f, 0.42f),
            Hang = new Vector3(-0.2f, -1f, 0.06f), Haft = 0.32f, Links = 4, Bowl = 0.125f, Ring = true },
        _ => new SunCenser { Hand = "hand.R", Aim = new Vector3(-0.52f, 0.74f, 0.42f), Hang = new Vector3(-0.22f, -1f,
            0.06f), Haft = 0.34f, Links = 4, Bowl = 0.135f, Ring = true, Flame = true },
    };

    private static void AcolyteTabard(UnitBuild u, bool elite)
    {
        string[] hang = ["spine.002", "spine.001", "hips", "thigh.L", "thigh.R"];
        Vector2 plan = new(0.96f, 0.82f);
        Vector2[] fall = [V(0.302f, 0.26f), V(0.258f, 0.56f), V(0.214f, 0.96f), V(0.170f, 1.00f)];
        u.Soft(Shell(MaterialSlot.Plate, fall, 0.012f, 64f, plan, 90f, 10), At(0f, 0f, -0.004f), hang);
        u.Soft(Shell(MaterialSlot.Trim, [V(0.303f, 0.255f), V(0.296f, 0.295f)], 0.014f, 66f, plan, 90f, 10), At(0f, 0f,
            -0.004f), hang);
        Vector2 beltPlan = new(0.96f, 0.84f);
        u.Rigid("hips", Shell(MaterialSlot.Trim,
            [V(0.174f, 0.996f), V(0.180f, 1.004f), V(0.180f, 1.036f), V(0.174f, 1.044f)],
            0.018f, 360f, beltPlan, 90f, 20), Id);
        u.Rigid("hips", Cyl(MaterialSlot.Trim, 0.032f, 0.016f, 10).Moved(Rot(90)), At(0, 1.020f, 0.154f));
        u.Rigid("hips", Cyl(MaterialSlot.Lava, 0.014f, 0.020f, 8).Moved(Rot(90)), At(0, 1.020f, 0.156f));
        if (!elite) return;
        for (int k = 0; k < 3; k++)
        {
            float y = 0.86f - (k * 0.16f), r = 0.238f + (k * 0.02f);
            u.Soft(Shell(MaterialSlot.Armor, [V(r + 0.008f, y - 0.12f), V(r, y)], 0.012f, 44f, plan, 90f, 8), At(0f, 0f,
                -0.002f), hang);
        }
    }
}
