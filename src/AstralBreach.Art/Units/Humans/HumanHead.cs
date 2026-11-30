using System.Numerics;
using AstralBreach.Art.Units.Gear;
using AstralBreach.Art.Units.Profile;
using PixelForge.Anatomy;
using PixelForge.Rigging;
using PixelForge.Sdf;

namespace AstralBreach.Art.Units.Humans;

/// <summary>
/// A humanoid's head for its <see cref="HeadKind"/>. Front-line archetypes close a visor helm over the face;
/// casters, smiths and marksmen go bare-headed under the same <see cref="HeadKind.Visor"/> default, so most
/// squads show real faces.
/// </summary>
public static class HumanHead
{
    public static void Build(ModelBuilder model, HumanSkeleton skeleton, HeadKind kind, (HumanoidArchetype Archetype, HumanLook Look) wearer)
    {
        ArgumentNullException.ThrowIfNull(model);
        ArgumentNullException.ThrowIfNull(skeleton);
        switch (kind)
        {
            case HeadKind.Visor when wearer.Archetype is HumanoidArchetype.Bulwark or HumanoidArchetype.Vanguard:
                HelmSculptor.Sallet(model, skeleton);
                break;
            case HeadKind.Crested:
                HelmSculptor.Sallet(model, skeleton);
                HelmSculptor.Crest(model, skeleton);
                break;
            case HeadKind.Horned:
                HelmSculptor.Sallet(model, skeleton);
                HelmSculptor.Horns(model, skeleton);
                break;
            case HeadKind.Hood:
                Hooded(model, skeleton);
                break;
            case HeadKind.Skull:
                Skull(model, skeleton);
                break;
            case HeadKind.Monoeye:
                float h = skeleton.Build.HeadUnit;
                HeadBuilder.Build(model, HeadKind.Monoeye, skeleton.Spine.Head, new Vector3(0.115f, 0.13f, 0.125f) * h, 0u);
                break;
            default:
                Bare(model, skeleton, wearer.Look);
                Regalia(model, skeleton, kind);
                break;
        }
    }

    private static void Bare(ModelBuilder model, HumanSkeleton skeleton, HumanLook look)
    {
        FaceSculptor.Sculpt(model, skeleton, MaterialSlot.Skin, MaterialSlot.Hair);
        HairSculptor.Sculpt(model, skeleton, look.Style, MaterialSlot.Hair);
        if (look.Beard)
        {
            HairSculptor.Beard(model, skeleton, MaterialSlot.Hair);
        }
    }

    private static void Regalia(ModelBuilder model, HumanSkeleton skeleton, HeadKind kind)
    {
        float h = skeleton.Build.HeadUnit;
        SculptBuilder head = skeleton.HeadFrame(model);
        if (kind == HeadKind.Crowned)
        {
            head.Torus(new Vector3(0f, 0.1f, -0.01f) * h, 0.09f * h, 0.014f * h, MaterialSlot.Gold, Rotations.AboutX(-8f));
            for (int i = 0; i < 5; i++)
            {
                float angle = (MathF.PI * 0.5f) + ((i - 2) * 0.5f);
                var at = new Vector3(MathF.Cos(angle) * 0.09f, 0.11f, (MathF.Sin(angle) * 0.09f) - 0.01f);
                head.Tube(at * h, (at + new Vector3(0f, i == 2 ? 0.08f : 0.05f, 0f)) * h, 0.014f * h, 0.004f * h, MaterialSlot.Gold);
            }

            head.Crystal(new Vector3(0f, 0.12f, 0.085f) * h, new Vector3(0.016f, 0.024f, 0.01f) * h, MaterialSlot.Energy);
        }
        else if (kind == HeadKind.Haloed)
        {
            head.Torus(new Vector3(0f, 0.08f, -0.16f) * h, 0.15f * h, 0.012f * h, MaterialSlot.Energy, Rotations.AboutX(78f));
        }
    }

    /// <summary>
    /// A cowl standing well off the skull, peaked at the back and draped onto the shoulders, its opening carved deep
    /// so the face sits in shadow behind a cloth mask with two lit eyes. The mask and eyes go in after the carve.
    /// </summary>
    private static void Hooded(ModelBuilder model, HumanSkeleton skeleton)
    {
        float h = skeleton.Build.HeadUnit;
        FaceSculptor.Sculpt(model, skeleton, MaterialSlot.Skin, MaterialSlot.Hair);
        SculptBuilder head = skeleton.HeadFrame(model);
        head.Ellipsoid(new Vector3(0f, 0.035f, -0.03f) * h, new Vector3(0.15f, 0.165f, 0.165f) * h, MaterialSlot.Armor)
            .Add(new RoundConeShape(new Vector3(0f, 0.1f, -0.1f) * h, new Vector3(0f, 0.17f, -0.22f) * h, 0.08f * h, 0.012f * h), Vector3.Zero, MaterialSlot.Armor, null, 0.04f * h)
            .Ellipsoid(new Vector3(0f, -0.2f, -0.03f) * h, new Vector3(0.19f, 0.08f, 0.16f) * h, MaterialSlot.Armor, null, 0.06f * h);
        model.Carve(new EllipsoidShape(new Vector3(0.09f, 0.11f, 0.1f) * h), head.ToWorld(new Vector3(0f, -0.005f, 0.17f) * h), skeleton.Spine.HeadRotation, 0.015f * h);
        head.Ellipsoid(new Vector3(0f, -0.075f, 0.05f) * h, new Vector3(0.08f, 0.045f, 0.06f) * h, MaterialSlot.Hide)
            .Pair(new SphereShape(0.011f * h), new Vector3(0.036f, -0.004f, 0.095f) * h, MaterialSlot.Energy);
    }

    /// <summary>The bare skull of the risen dead, with witch-light in the sockets.</summary>
    private static void Skull(ModelBuilder model, HumanSkeleton skeleton)
    {
        float h = skeleton.Build.HeadUnit;
        FaceSculptor.Sculpt(model, skeleton, MaterialSlot.Bone, MaterialSlot.Bone);
        SculptBuilder head = skeleton.HeadFrame(model);
        model.Carve(new SphereShape(0.026f * h), head.ToWorld(new Vector3(0.037f, -0.004f, 0.1f) * h), Quaternion.Identity, 0.008f * h);
        model.Carve(new SphereShape(0.026f * h), head.ToWorld(new Vector3(-0.037f, -0.004f, 0.1f) * h), Quaternion.Identity, 0.008f * h);
        head.Pair(new SphereShape(0.012f * h), new Vector3(0.036f, -0.004f, 0.09f) * h, MaterialSlot.Energy)
            .Pair(new RoundConeShape(Vector3.Zero, new Vector3(0.06f, 0.14f, -0.1f) * h, 0.026f * h, 0.006f * h), new Vector3(0.07f, 0.07f, -0.02f) * h, MaterialSlot.Bone);
    }
}
