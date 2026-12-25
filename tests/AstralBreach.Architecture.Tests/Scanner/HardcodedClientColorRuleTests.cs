using AstralBreach.Architecture.Tests.Rules;

namespace AstralBreach.Architecture.Tests.Scanner;

public sealed class HardcodedClientColorRuleTests
{
    [Fact]
    public void ClientCodeMayConstructColorOnlyInsidePaletteFiles()
    {
        var tree = SourceTree.FromSources(
        [
            ("src/AstralBreach.Client/A.cs", "namespace AstralBreach.Client;\npublic class A { object M() => new Color(1f, 0f, 0f); }"),
            ("src/AstralBreach.Client/B.cs", "namespace AstralBreach.Client;\npublic class B { object M() => new Godot.Color(0f, 1f, 0f); }"),
            ("src/AstralBreach.Client/AstralPalette.cs", "namespace AstralBreach.Client;\npublic static class AstralPalette { object C() => new Color(1f, 1f, 1f); }"),
            ("src/AstralBreach.Client/StarChartPalette.cs", "namespace AstralBreach.Client;\npublic static class StarChartPalette { object C() => new Godot.Color(0f, 0f, 1f); }"),
            ("src/AstralBreach.Client/C.cs", "namespace AstralBreach.Client;\npublic class C { string S = \"new Color(0, 0, 0)\"; } // new Color(1, 1, 1)"),
            ("src/X/D.cs", "namespace X;\npublic class D { object M() => new Color(1f, 0f, 0f); }"),
        ], RuleTestProjects.All);

        Assert.Equal(
            [
                "HardcodedClientColor | src/AstralBreach.Client/A.cs | Color",
                "HardcodedClientColor | src/AstralBreach.Client/B.cs | Color",
            ],
            ViolationKeys.Of(RenderingRules.HardcodedClientColor(tree)));
    }
}
