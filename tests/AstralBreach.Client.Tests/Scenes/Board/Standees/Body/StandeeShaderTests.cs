using AstralBreach.TestSupport;

namespace AstralBreach.Client.Tests.Scenes.Board.Standees.Body;

/// <summary>
/// The cutout standee and board 3D shaders use smooth transparency rather than hard alpha clipping, so semi-opaque
/// halo/ink fringes blend cleanly against MSAA edges without stepping.
/// </summary>
public sealed class StandeeShaderTests
{
    [Theory]
    [InlineData("token_standee.gdshader")]
    [InlineData("cosmetic_mantle.gdshader")]
    [InlineData("cosmetic_aura_sigil.gdshader")]
    [InlineData("hex_tile.gdshader")]
    public void BoardSpatialShadersDiscardNothing(string fileName)
    {
        string shader = File.ReadAllText(
            Path.Combine(RepositoryRoot.Find(), "src", "AstralBreach.Client", "Shaders", fileName));

        Assert.DoesNotContain("discard", shader, StringComparison.Ordinal);
    }
}
