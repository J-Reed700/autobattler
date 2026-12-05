using AstralBreach.Architecture.Tests.Rules;

namespace AstralBreach.Architecture.Tests.Scanner;

public sealed class TextureFilterRuleTests
{
    [Fact]
    public void ClientCodeMayNotAssignATextureFilterInAnyForm()
    {
        var tree = SourceTree.FromSources(
        [
            ("src/AstralBreach.Client/A.cs", "namespace AstralBreach.Client;\npublic class A { void M() { var r = new R { TextureFilter = CanvasItem.TextureFilterEnum.Linear }; } }"),
            ("src/AstralBreach.Client/B.cs", "namespace AstralBreach.Client;\npublic class B { void M(R r) { r.TextureFilter = CanvasItem.TextureFilterEnum.Nearest; r.TextureFilter = x; } }"),
            ("src/AstralBreach.Client/C.cs", "namespace AstralBreach.Client;\npublic class C { bool M(R r) => r.TextureFilter == x && r.TextureFilterEnum is null; }"),
            ("src/AstralBreach.Client/D.cs", "namespace AstralBreach.Client;\npublic class D { string s = \"TextureFilter = 1\"; } // TextureFilter = 2"),
            ("src/X/E.cs", "namespace X;\npublic class E { void M(R r) { r.TextureFilter = x; } }"),
        ], RuleTestProjects.All);
        Assert.Equal(
            [
                "TextureFilterPolicy | src/AstralBreach.Client/A.cs | TextureFilter",
                "TextureFilterPolicy | src/AstralBreach.Client/B.cs | TextureFilter",
            ],
            ViolationKeys.Of(RenderingRules.TextureFilterPolicy(tree)));
    }
}
