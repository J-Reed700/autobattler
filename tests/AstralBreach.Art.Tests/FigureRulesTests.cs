using AstralBreach.Art.Units;
using AstralBreach.Art.Units.Humans;
using AstralBreach.Art.Units.Profile;
using PixelForge.Imaging;

namespace AstralBreach.Art.Tests;

/// <summary>
/// The rules a unit sprite keeps so it reads as a character rather than a pile of parts: each weapon sits square in
/// the fist that holds it, each face is big enough for features two pixels across, and each creature is a single
/// silhouette with nothing floating loose. Structures may float crystals and rings on purpose, so they are held only
/// to the framing rules in <see cref="UnitPortraitTests"/>.
/// </summary>
public sealed class FigureRulesTests
{
    /// <summary>How far a weapon may point from where its stance aims it. Past this, the pose asks for a grip no wrist can make.</summary>
    private const float MaxGripDeviationDegrees = 15f;

    /// <summary>The smallest head, in native sprite pixels, that leaves room for eyes and a mouth two pixels across.</summary>
    private const float MinHeadPixels = 16f;

    public static TheoryData<string> HumanoidIds() =>
        [.. UnitIds().Where(id => UnitProfileResolver.Resolve(id).Plan is BodyPlan.Humanoid or BodyPlan.Armoured)];

    public static TheoryData<string> CreatureIds() =>
        [.. UnitIds().Where(id => UnitProfileResolver.Resolve(id).Plan != BodyPlan.Structure)];

    [Theory]
    [MemberData(nameof(HumanoidIds))]
    public void WeaponsSitSquareInTheFistsThatHoldThem(string unitId)
    {
        HumanRig rig = HumanFigure.Rig(UnitProfileResolver.Resolve(unitId));
        Assert.InRange(rig.MainGrip.DeviationDegrees, 0f, MaxGripDeviationDegrees);
        if (rig.OffHandGrips)
        {
            Assert.InRange(rig.OffGrip.DeviationDegrees, 0f, MaxGripDeviationDegrees);
        }
    }

    [Theory]
    [MemberData(nameof(HumanoidIds))]
    public void FacesAreBigEnoughToCarryFeatures(string unitId)
    {
        HumanRig rig = HumanFigure.Rig(UnitProfileResolver.Resolve(unitId));
        float headPixels = rig.Skeleton.HeadHeight / UnitPortraitRenderer.SpriteCamera(unitId).PixelWorldSize;
        Assert.True(headPixels >= MinHeadPixels, $"{unitId}'s head is {headPixels:F1}px tall; a face needs {MinHeadPixels}px.");
    }

    [Theory]
    [MemberData(nameof(CreatureIds))]
    public void CreaturesAreOneSilhouetteWithNothingFloatingLoose(string unitId)
    {
        Assert.Equal(1, Islands(UnitPortraitRenderer.RenderSprite(unitId)));
    }

    private static IEnumerable<string> UnitIds() => UnitPortraitTests.UnitIds().Cast<object[]>().Select(row => (string)row[0]);

    /// <summary>Counts the separate islands of opaque pixels. Pixels that touch only at a corner count as joined.</summary>
    private static int Islands(PixelCanvas sprite)
    {
        var seen = new bool[sprite.Width, sprite.Height];
        int islands = 0;
        for (int y = 0; y < sprite.Height; y++)
        {
            for (int x = 0; x < sprite.Width; x++)
            {
                if (IsUnseenInk(sprite, seen, x, y))
                {
                    islands++;
                    Flood(sprite, seen, (x, y));
                }
            }
        }

        return islands;
    }

    private static void Flood(PixelCanvas sprite, bool[,] seen, (int X, int Y) start)
    {
        var pending = new Stack<(int X, int Y)>();
        pending.Push(start);
        seen[start.X, start.Y] = true;
        while (pending.TryPop(out (int X, int Y) pixel))
        {
            for (int dy = -1; dy <= 1; dy++)
            {
                for (int dx = -1; dx <= 1; dx++)
                {
                    (int X, int Y) next = (pixel.X + dx, pixel.Y + dy);
                    if (IsUnseenInk(sprite, seen, next.X, next.Y))
                    {
                        seen[next.X, next.Y] = true;
                        pending.Push(next);
                    }
                }
            }
        }
    }

    private static bool IsUnseenInk(PixelCanvas sprite, bool[,] seen, int x, int y) =>
        x >= 0 && y >= 0 && x < sprite.Width && y < sprite.Height && !seen[x, y] && sprite[x, y].A != 0;
}
