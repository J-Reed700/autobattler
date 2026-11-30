using AstralBreach.Architecture.Tests.Rules;

namespace AstralBreach.Architecture.Tests;

/// <summary>
/// <see cref="LayerRules.LayerIo"/> only sees System.IO through using directives and qualified names. That
/// is complete only while the pure layers do not import System.IO implicitly, so their projects must keep
/// removing those implicit global usings.
/// </summary>
public sealed class PureLayerProjectTests
{
    [Theory]
    [InlineData("src/AstralBreach.Domain/AstralBreach.Domain.csproj")]
    [InlineData("src/AstralBreach.Application/AstralBreach.Application.csproj")]
    public void PureLayerProjectsRemoveImplicitIoUsings(string project)
    {
        string text = File.ReadAllText(Path.Combine(SourceTree.FindRepositoryRoot(), project));
        Assert.Contains("<Using Remove=\"System.IO\" />", text, StringComparison.Ordinal);
        Assert.Contains("<Using Remove=\"System.Net.Http\" />", text, StringComparison.Ordinal);
        Assert.Contains("<Using Remove=\"System.Net.Http.Json\" />", text, StringComparison.Ordinal);
    }
}
