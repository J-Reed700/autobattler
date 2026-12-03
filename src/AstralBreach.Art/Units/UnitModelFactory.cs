using System.Numerics;
using AstralBreach.Art.Units.Humans;
using AstralBreach.Art.Units.Profile;
using AstralBreach.Art.Units.Rig;
using PixelForge.Passes;
using PixelForge.Sdf;

namespace AstralBreach.Art.Units;

/// <summary>Assembles the 3D model, stamps and joint markers for a <see cref="UnitArtProfile"/>.</summary>
public static class UnitModelFactory
{
    public static SdfModel Build(UnitArtProfile profile)
    {
        ArgumentNullException.ThrowIfNull(profile);
        return BuildDetailed(profile, UnitArtCatalog.For(string.Empty, profile)).Model;
    }

    public static UnitModelAssembly BuildDetailed(UnitArtProfile profile, UnitArtRecipe recipe)
    {
        ArgumentNullException.ThrowIfNull(profile);
        ArgumentNullException.ThrowIfNull(recipe);
        var model = new ModelBuilder();
        var stamps = new List<PixelStamp>();
        var joints = new List<Vector3>();
        AddBody(model, profile, recipe, stamps, joints);
        return new UnitModelAssembly(model.Build(), [.. stamps], [.. joints]);
    }

    private static void AddBody(
        ModelBuilder model,
        UnitArtProfile profile,
        UnitArtRecipe recipe,
        List<PixelStamp> stamps,
        List<Vector3> joints)
    {
        switch (profile.Plan)
        {
            case BodyPlan.Heavy: HeavyBody.BuildDetailed(model, profile, recipe, stamps, joints); break;
            case BodyPlan.Beast: BeastBody.BuildDetailed(model, profile, recipe, stamps, joints); break;
            case BodyPlan.Insectoid: InsectoidBody.BuildDetailed(model, profile, profile.Insect, recipe, stamps, joints); break;
            case BodyPlan.Serpent: SerpentBody.BuildDetailed(model, profile, recipe, stamps, joints); break;
            case BodyPlan.Flyer: FlyerBody.BuildDetailed(model, profile, profile.Flyer, recipe, stamps, joints); break;
            case BodyPlan.Structure: StructureBody.Build(model, profile); break;
            case BodyPlan.Humanoid or BodyPlan.Armoured: HumanFigure.BuildDetailed(model, profile, recipe, stamps, joints); break;
            default: throw new ArgumentOutOfRangeException(nameof(profile), profile.Plan, "No builder for this body plan.");
        }
    }
}
