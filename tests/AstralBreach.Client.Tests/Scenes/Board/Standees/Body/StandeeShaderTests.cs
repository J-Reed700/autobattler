using AstralBreach.TestSupport;

namespace AstralBreach.Client.Tests.Scenes.Board.Standees.Body;

/// <summary>
/// The cutout standee uses smooth <c>depth_prepass_alpha</c> transparency rather than hard alpha clipping, so semi-opaque
/// halo/ink fringes blend cleanly against MSAA edges without stepping.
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
