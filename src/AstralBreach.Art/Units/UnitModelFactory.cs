using AstralBreach.Art.Units.Humans;
using AstralBreach.Art.Units.Profile;
using AstralBreach.Art.Units.Rig;
using PixelForge.Sdf;

namespace AstralBreach.Art.Units;

/// <summary>Assembles the 3D model for a <see cref="UnitArtProfile"/>: its body plan, then its gear.</summary>
public static class UnitModelFactory
{
    public static SdfModel Build(UnitArtProfile profile)
    {
        ArgumentNullException.ThrowIfNull(profile);
        var model = new ModelBuilder();
        AddBody(model, profile);
        return model.Build();
    }

    private static void AddBody(ModelBuilder model, UnitArtProfile profile)
    {
        switch (profile.Plan)
        {
            case BodyPlan.Heavy: HeavyBody.Build(model, profile); break;
            case BodyPlan.Beast: BeastBody.Build(model, profile); break;
            case BodyPlan.Insectoid: InsectoidBody.Build(model, profile, profile.Insect); break;
            case BodyPlan.Serpent: SerpentBody.Build(model, profile); break;
            case BodyPlan.Flyer: FlyerBody.Build(model, profile, profile.Flyer); break;
            case BodyPlan.Structure: StructureBody.Build(model, profile); break;
            case BodyPlan.Humanoid or BodyPlan.Armoured: HumanFigure.Build(model, profile); break;
            default: throw new ArgumentOutOfRangeException(nameof(profile), profile.Plan, "No builder for this body plan.");
        }
    }
}
