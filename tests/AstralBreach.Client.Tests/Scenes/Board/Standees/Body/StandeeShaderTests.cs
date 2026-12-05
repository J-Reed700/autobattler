using AstralBreach.TestSupport;

namespace AstralBreach.Client.Tests.Scenes.Board.Standees.Body;

/// <summary>
/// The standee card's hexagon is cut by its mesh's triangle edges, which the board's MSAA smooths. A discard in the shader
/// would throw away a whole edge pixel whose centre falls just outside the hexagon, and with it the samples MSAA had
/// covered, so the edge would step instead of blend.
/// </summary>
public sealed class StandeeShaderTests
{
    [Fact]
    public void TheStandeeShaderDiscardsNothing()
    {
        string shader = File.ReadAllText(
            Path.Combine(RepositoryRoot.Find(), "src", "AstralBreach.Client", "Shaders", "token_standee.gdshader"));

        Assert.DoesNotContain("discard", shader, StringComparison.Ordinal);
    }
}
