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

    /// <summary>
    /// The portrait is mipmapped, so each read needs a defined mip level, and a read that some pixels of a 2x2 block
    /// branch around has none: the GPU picked a coarse mip whose edge texels drew stray lines beside the standee.
    /// </summary>
    [Fact]
    public void TheStandeeReadsItsPortraitOnlyInFunctionsThatNeverBranch()
    {
        string shader = File.ReadAllText(
            Path.Combine(RepositoryRoot.Find(), "src", "AstralBreach.Client", "Shaders", "token_standee.gdshader"));

        List<string> readers = FunctionBodies(shader).Where(body => body.Contains("texture(", StringComparison.Ordinal)).ToList();

        Assert.NotEmpty(readers);
        Assert.All(readers, body =>
        {
            Assert.DoesNotContain("if (", body, StringComparison.Ordinal);
            Assert.DoesNotContain("?", body, StringComparison.Ordinal);
        });
    }

    /// <summary>The text between each top-level pair of braces: a GLSL function's body.</summary>
    private static IEnumerable<string> FunctionBodies(string shader)
    {
        int depth = 0;
        int start = 0;
        for (int i = 0; i < shader.Length; i++)
        {
            if (shader[i] == '{' && depth++ == 0)
            {
                start = i + 1;
            }
            else if (shader[i] == '}' && --depth == 0)
            {
                yield return shader[start..i];
            }
        }
    }
}
