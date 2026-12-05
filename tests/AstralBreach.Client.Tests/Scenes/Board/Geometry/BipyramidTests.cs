using System.Collections.Immutable;
using AstralBreach.Client.Scenes.Board.Geometry;
using AstralBreach.Client.Scenes.Board.Standees.Cosmetics;
using Godot;

namespace AstralBreach.Client.Tests.Scenes.Board.Geometry;

public sealed class BipyramidTests
{
    private static readonly ImmutableArray<Vector3> Square = [new(0.0f, 0.0f, -1.0f), new(1.0f, 0.0f, 0.0f), new(0.0f, 0.0f, 1.0f), new(-1.0f, 0.0f, 0.0f)];

    public static TheoryData<string> Shapes() =>
        ["diamond", "tall diamond", "right fin", "left fin", "right short fin", "left short fin", "three-sided"];

    private static ImmutableArray<Triangle> Build(string shape) => shape switch
    {
        "diamond" => Bipyramid.Diamond(0.1f, 0.05f),
        "tall diamond" => Bipyramid.Diamond(2.0f, 0.3f),
        "right fin" => MantleCosmetic.FinFaces(0.42f, 1),
        "left fin" => MantleCosmetic.FinFaces(0.42f, -1),
        "right short fin" => MantleCosmetic.FinFaces(0.32f, 1),
        "left short fin" => MantleCosmetic.FinFaces(0.32f, -1),
        "three-sided" => Bipyramid.Faces(Vector3.Up, Vector3.Down, [new(1.0f, 0.0f, 0.0f), new(-0.5f, 0.0f, 0.8f), new(-0.5f, 0.0f, -0.8f)]),
        _ => throw new ArgumentOutOfRangeException(nameof(shape), shape, "Not a shape."),
    };

    [Theory]
    [MemberData(nameof(Shapes))]
    public void EveryFaceLooksAwayFromTheShapesMiddle(string shape)
    {
        ImmutableArray<Triangle> faces = Build(shape);
        Vector3 middle = MiddleOf(faces);

        foreach (Triangle face in faces)
        {
            Assert.True(face.Normal.Dot(face.Center - middle) > 0.0f, $"A face of the {shape} looks inward.");
        }
    }

    [Fact]
    public void ARingOfFourHasEightFaces() => Assert.Equal(8, Bipyramid.Diamond(0.1f, 0.05f).Length);

    [Theory]
    [MemberData(nameof(Shapes))]
    public void EveryEdgeIsSharedByTwoFacesThatWalkItOppositeWays(string shape)
    {
        ImmutableArray<Triangle> faces = Build(shape);
        var walked = new Dictionary<(Vector3, Vector3), int>();
        foreach (Triangle face in faces)
        {
            foreach ((Vector3 from, Vector3 to) in new[] { (face.A, face.B), (face.B, face.C), (face.C, face.A) })
            {
                walked[(from, to)] = walked.GetValueOrDefault((from, to)) + 1;
            }
        }

        foreach (((Vector3 from, Vector3 to), int times) in walked)
        {
            Assert.True(times == 1, $"The {shape} walks an edge the same way twice.");
            Assert.True(walked.ContainsKey((to, from)), $"The {shape} has an edge only one face reaches.");
        }
    }

    [Fact]
    public void EachApexJoinsEveryNeighbouringPairOfTheRing()
    {
        var top = new Vector3(0.0f, 1.0f, 0.0f);
        var bottom = new Vector3(0.0f, -1.0f, 0.0f);

        ImmutableArray<Triangle> faces = Bipyramid.Faces(top, bottom, Square.AsSpan());

        Assert.Equal(4, faces.Count(face => HasCorner(face, top)));
        Assert.Equal(4, faces.Count(face => HasCorner(face, bottom)));
        Assert.All(faces, face => Assert.Equal(2, Square.Count(point => HasCorner(face, point))));
    }

    [Fact]
    public void AnApexOffTheMiddleStillLooksOutward()
    {
        ImmutableArray<Triangle> faces = Bipyramid.Faces(new Vector3(0.9f, 0.4f, 0.0f), new Vector3(-0.2f, -1.0f, 0.0f), Square.AsSpan());
        Vector3 middle = MiddleOf(faces);

        Assert.All(faces, face => Assert.True(face.Normal.Dot(face.Center - middle) > 0.0f));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(2)]
    public void ARingOfFewerThanThreePointsClosesNoShape(int points) =>
        Assert.Throws<ArgumentException>(() => Bipyramid.Faces(Vector3.Up, Vector3.Down, Square.AsSpan()[..points]));

    private static bool HasCorner(Triangle face, Vector3 corner) => face.A == corner || face.B == corner || face.C == corner;

    private static Vector3 MiddleOf(ImmutableArray<Triangle> faces)
    {
        Vector3[] corners = [.. faces.SelectMany(face => new[] { face.A, face.B, face.C }).Distinct()];
        return corners.Aggregate(Vector3.Zero, (sum, corner) => sum + corner) / corners.Length;
    }
}
