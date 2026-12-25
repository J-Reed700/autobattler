using System.Numerics;
using AstralBreach.Art.Units;
using AstralBreach.Art.Units.Humans;
using AstralBreach.Art.Units.Profile;
using AstralBreach.Art.Units.Rig;
using PixelForge.Anatomy;
using PixelForge.Imaging;
using PixelForge.Sdf;

namespace AstralBreach.Art.Tests;

/// <summary>
/// Enforces geometric symmetry on non-humanoid skeletons and guarantees robed casters stand on visible legs/boots
/// rather than disappearing into floating cones.
/// </summary>
public sealed class SymmetryAndSilhouetteTests
{
    public static TheoryData<string> RobedCasterIds() =>
    [
        .. UnitPortraitTests.UnitIds()
            .Cast<object[]>()
            .Select(r => (string)r[0])
            .Where(id =>
            {
                UnitArtProfile p = UnitProfileResolver.Resolve(id);
                return p.Plan == BodyPlan.Humanoid && ArchetypeClassifier.Classify(p.Loadout) == HumanoidArchetype.Caster;
            }),
    ];

    [Fact]
    public void MechSentinelHandsAreElevatedAndSymmetric()
    {
        MechSkeleton sentinel = MechSkeleton.Solve(1.0f, MechPose.Sentinel);
        Assert.Equal(sentinel.RightArm.End.Y, sentinel.LeftArm.End.Y, 3);
        Assert.True(sentinel.RightArm.End.Y > 1.10f, $"Right mech hand drooped to Y={sentinel.RightArm.End.Y:F2}.");
        Assert.Equal(sentinel.RightLeg.End.Y, sentinel.LeftLeg.End.Y, 3);
    }

    [Fact]
    public void ArachnidProwlLegPairsAreHeightBalancedAndSpread()
    {
        ArachnidSkeleton prowl = ArachnidSkeleton.Solve(1.0f, ArachnidPose.Prowl);
        Assert.Equal(6, prowl.Legs.Length);
        for (int pair = 0; pair < 3; pair++)
        {
            Limb right = prowl.Legs[pair * 2];
            Limb left = prowl.Legs[(pair * 2) + 1];
            Assert.Equal(right.End.Y, left.End.Y, 3);
            Assert.True(Vector3.Distance(right.End, left.End) > 0.9f);
        }
    }

    [Theory]
    [MemberData(nameof(RobedCasterIds))]
    public void RobedCastersRenderVisibleBootsInBottomBand(string unitId)
    {
        PixelCanvas sprite = UnitPortraitRenderer.RenderSprite(unitId);
        int bottomStart = (int)(sprite.Height * 0.85f);
        int bottomOpaque = 0;
        for (int y = bottomStart; y < sprite.Height; y++)
        {
            for (int x = 0; x < sprite.Width; x++)
            {
                if (sprite[x, y].A != 0)
                {
                    bottomOpaque++;
                }
            }
        }

        Assert.True(bottomOpaque >= 20, $"{unitId} has only {bottomOpaque} opaque pixels in the bottom 15% of the sprite.");
    }

    [Fact]
    public void SerpentSpineStaysAlignedWithHeadWithoutDoubleYaw()
    {
        UnitArtProfile profile = UnitProfileResolver.Resolve("boss_apex_leviathan");
        UnitArtRecipe recipe = UnitArtCatalog.For("boss_apex_leviathan", profile) with { PoseVariant = 2 };
        var model = new ModelBuilder();
        var joints = new List<Vector3>();
        SerpentBody.BuildDetailed(model, profile, recipe, [], joints);
        SdfModel built = model.Build();

        SerpentSkeleton expected = SerpentSkeleton.Solve(1.3f, SerpentPose.HoverCoil);
        Assert.Equal(expected.HeadPosition, joints[^1]);
        // Spine tail and mid-station must be solid inside the built SDF without double-rotating by YawDegrees.
        Assert.True(built.Distance(expected.Stations[0].Position) < 0f);
        Assert.True(built.Distance(expected.Stations[^1].Position) < 0f);
        Assert.True(built.Distance(expected.HeadPosition) < 0f);
    }
}
