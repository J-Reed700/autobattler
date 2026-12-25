using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Anatomy;
using PixelForge.Rigging;
using PixelForge.Sdf;

namespace AstralBreach.Art.Units.Gear;

/// <summary>
/// Attached silhouette-defining accessories driven by <see cref="SilhouetteHook"/> so peers sharing a body plan
/// read with distinct outlines at 1x portrait size while preserving a single connected silhouette.
/// </summary>
public static class SilhouetteHooks
{
    public static void AttachHuman(ModelBuilder model, HumanSkeleton skeleton, SilhouetteHook hook)
    {
        ArgumentNullException.ThrowIfNull(model);
        ArgumentNullException.ThrowIfNull(skeleton);
        if (hook == SilhouetteHook.None)
        {
            return;
        }

        float h = skeleton.Build.Height;
        float w = skeleton.Build.ShoulderHalfWidth;
        SculptBuilder torso = skeleton.TorsoFrame(model).NewGroup();
        switch (hook)
        {
            case SilhouetteHook.AsymmetricPauldron: torso.TaperedBox(new Vector3(w * 1.18f, 0.18f * h, -0.02f * h), new Vector3(0.11f, 0.12f, 0.13f) * h, 0.55f, 0.025f * h, MaterialSlot.Trim, Rotations.AboutZ(-28f)); break;
            case SilhouetteHook.TwinBanners: AttachBanners(torso, w, h); break;
            case SilhouetteHook.ShoulderSpikes: torso.Pair(new QuadraticBezierShape(Vector3.Zero, new Vector3(0.08f, 0.11f, -0.02f) * h, new Vector3(0.16f, 0.22f, -0.08f) * h, 0.032f * h, 0.008f * h), new Vector3(w * 0.95f, 0.15f * h, -0.02f * h), MaterialSlot.Bone); break;
            case SilhouetteHook.HighCollar: torso.CutHollowSphere(new Vector3(0f, 0.14f * h, -0.05f * h), 0.16f * h, 0.04f * h, 0.024f * h, MaterialSlot.Trim, Rotations.AboutX(24f)); break;
            case SilhouetteHook.SplitCape: torso.Pair(new TaperedBoxShape(new Vector3(0.08f, 0.34f, 0.015f) * h, 0.6f, 0.01f * h), new Vector3(0.11f * h, -0.18f * h, -0.18f * h), MaterialSlot.Cloth, Rotations.Euler(14f, 0f, -12f)); break;
            case SilhouetteHook.DorsalCannons: AttachDorsalCannons(torso, h); break;
            case SilhouetteHook.ArcaneMantle: torso.CutHollowSphere(new Vector3(0f, 0.18f * h, -0.10f * h), 0.22f * h, 0.02f * h, 0.022f * h, MaterialSlot.Energy, Rotations.AboutX(78f)); break;
            case SilhouetteHook.CrescentCrest: torso.BezierTube(new Vector3(-0.18f, 0.28f, -0.14f) * h, new Vector3(0f, 0.42f, -0.16f) * h, new Vector3(0.18f, 0.28f, -0.14f) * h, 0.018f * h, 0.018f * h, MaterialSlot.Trim); break;
            case SilhouetteHook.None: break;
            default: throw new ArgumentOutOfRangeException(nameof(hook), hook, "Unsupported silhouette hook.");
        }
    }

    private static void AttachDorsalCannons(SculptBuilder torso, float h) =>
        torso.Pair(new CylinderShape(0.036f * h, 0.15f * h, 0.01f * h), new Vector3(0.11f * h, 0.22f * h, -0.12f * h), MaterialSlot.Gunmetal, Rotations.AboutX(52f))
             .Pair(new SphereShape(0.028f * h), new Vector3(0.11f * h, 0.31f * h, -0.02f * h), MaterialSlot.Energy);

    public static void AttachMech(SculptBuilder torso, float girth, SilhouetteHook hook)
    {
        ArgumentNullException.ThrowIfNull(torso);
        SculptBuilder s = torso.NewGroup();
        switch (hook)
        {
            case SilhouetteHook.TwinBanners:
                AttachBanners(s, 0.40f * girth, 1f);
                break;
            case SilhouetteHook.ShoulderSpikes:
                s.Pair(new QuadraticBezierShape(Vector3.Zero, new Vector3(0.10f, 0.18f, 0f), new Vector3(0.22f, 0.34f, -0.10f), 0.05f, 0.01f), new Vector3(0.46f * girth, 0.56f, 0f), MaterialSlot.Trim);
                break;
            case SilhouetteHook.DorsalCannons:
                s.Pair(new CylinderShape(0.055f, 0.22f, 0.012f), new Vector3(0.20f * girth, 0.64f, -0.16f), MaterialSlot.Gunmetal, Rotations.AboutX(58f))
                 .Pair(new SphereShape(0.04f), new Vector3(0.20f * girth, 0.78f, 0.02f), MaterialSlot.Energy);
                break;
            case SilhouetteHook.HighCollar:
                s.CutHollowSphere(new Vector3(0f, 0.56f, -0.06f), 0.28f * girth, 0.04f, 0.032f, MaterialSlot.Plate, Rotations.AboutX(22f));
                break;
            case SilhouetteHook.ArcaneMantle or SilhouetteHook.CrescentCrest:
                s.BezierTube(new Vector3(-0.34f * girth, 0.74f, -0.16f), new Vector3(0f, 0.94f, -0.20f), new Vector3(0.34f * girth, 0.74f, -0.16f), 0.028f, 0.028f, MaterialSlot.Energy);
                break;
            case SilhouetteHook.None or SilhouetteHook.AsymmetricPauldron or SilhouetteHook.SplitCape:
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(hook), hook, "Unsupported silhouette hook.");
        }
    }

    private static void AttachBanners(SculptBuilder torso, float width, float h)
    {
        Vector3 right = new(width * 0.75f, 0.14f * h, -0.12f * h);
        torso.Pair(new CapsuleShape(Vector3.Zero, new Vector3(0.04f, 0.52f, -0.04f) * h, 0.014f * h), right, MaterialSlot.Gunmetal)
             .Pair(new TaperedBoxShape(new Vector3(0.06f, 0.18f, 0.01f) * h, 0.7f, 0.006f * h), right + (new Vector3(0.06f, 0.30f, -0.06f) * h), MaterialSlot.Cloth, Rotations.AboutY(18f));
    }
}
