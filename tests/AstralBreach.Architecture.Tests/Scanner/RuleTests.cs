using AstralBreach.Architecture.Tests.Rules;

namespace AstralBreach.Architecture.Tests.Scanner;

/// <summary>The rules on small synthetic source trees, so each detection path is pinned down.</summary>
public sealed class RuleTests
{
    private const string RunAggregate = """
        namespace AstralBreach.Domain.Run;
        public sealed class RunAggregate { }
        """;

    private const string Catalog = """
        namespace AstralBreach.Infrastructure.Catalogs;
        public sealed class JsonContentCatalog { }
        """;

    [Fact]
    public void ClientDependencyCatchesEveryReferenceForm()
    {
        var tree = SourceTree.FromSources(
        [
            ("src/AstralBreach.Domain/Run/RunAggregate.cs", RunAggregate),
            ("src/AstralBreach.Domain/Primitives/UnitId.cs", "namespace AstralBreach.Domain.Primitives;\npublic readonly record struct UnitId(int Value);"),
            ("src/AstralBreach.Infrastructure/Catalogs/JsonContentCatalog.cs", Catalog),
            ("src/AstralBreach.Client/A.cs", "global using AstralBreach.Domain.Run;\nnamespace AstralBreach.Client;\npublic class A { }"),
            ("src/AstralBreach.Client/B.cs", "using R = AstralBreach.Domain.Run.RunAggregate;\nnamespace AstralBreach.Client;\npublic class B { }"),
            ("src/AstralBreach.Client/C.cs", "namespace AstralBreach.Client;\npublic class C { global::AstralBreach.Domain.Run.RunAggregate? _r; }"),
            ("src/AstralBreach.Client/D.cs", "namespace AstralBreach.Client;\npublic class D { Domain.Run.RunAggregate? _r; }"),
            ("src/AstralBreach.Client/E.cs", "using AstralBreach.Infrastructure.Catalogs;\nusing AstralBreach.Domain.Primitives;\nusing AstralBreach.Audio.Cues;\nnamespace AstralBreach.Client;\npublic class E { }"),
            ("src/AstralBreach.Client/Scenes/UI/GameApp.cs", "using AstralBreach.Infrastructure.Catalogs;\nnamespace AstralBreach.Client.Scenes.UI;\npublic class GameApp { }"),
            ("src/AstralBreach.Client/Startup/GameContent.cs", "using AstralBreach.Infrastructure.Catalogs;\nnamespace AstralBreach.Client.Startup;\npublic static class GameContent { }"),
            ("src/AstralBreach.Client/Diagnostics/Goldens/GoldenRecording.cs", "using AstralBreach.Infrastructure.Catalogs;\nnamespace AstralBreach.Client.Diagnostics.Goldens;\npublic class GoldenRecording { }"),
            ("src/AstralBreach.Client/F.cs", "namespace AstralBreach.Client;\npublic class F { void M() { var s = \"AstralBreach.Domain.Run.RunAggregate\"; Run.Start(); } }"),
        ], RuleTestProjects.All);
        Assert.Equal(
            [
                "ClientDependency | src/AstralBreach.Client/A.cs | AstralBreach.Domain.Run",
                "ClientDependency | src/AstralBreach.Client/B.cs | AstralBreach.Domain.Run",
                "ClientDependency | src/AstralBreach.Client/C.cs | AstralBreach.Domain.Run",
                "ClientDependency | src/AstralBreach.Client/D.cs | AstralBreach.Domain.Run",
                "ClientDependency | src/AstralBreach.Client/Diagnostics/Goldens/GoldenRecording.cs | AstralBreach.Infrastructure.Catalogs",
                "ClientDependency | src/AstralBreach.Client/E.cs | AstralBreach.Infrastructure.Catalogs",
            ],
            ViolationKeys.Of(LayerRules.ClientDependency(tree)));
    }

    [Fact]
    public void ArtMayReferenceOnlyItselfAndTheEngine()
    {
        var tree = SourceTree.FromSources(
        [
            ("src/AstralBreach.Domain/Run/RunAggregate.cs", RunAggregate),
            ("src/AstralBreach.Art/A.cs", "using AstralBreach.Domain.Run;\nnamespace AstralBreach.Art;\npublic class A { }"),
            ("src/AstralBreach.Art/B.cs", "namespace AstralBreach.Art.Units;\npublic class B { AstralBreach.Client.Thing? _t; }"),
            ("src/AstralBreach.Art/C.cs", "using AstralBreach.Art.Units;\nusing PixelForge.Sdf;\nnamespace AstralBreach.Art;\npublic class C { }"),
            ("src/AstralBreach.Client/D.cs", "using AstralBreach.Art.Units;\nnamespace AstralBreach.Client;\npublic class D { }"),
        ], RuleTestProjects.All);
        Assert.Equal(
            [
                "ArtDependency | src/AstralBreach.Art/A.cs | AstralBreach.Domain.Run",
                "ArtDependency | src/AstralBreach.Art/B.cs | AstralBreach.Client",
            ],
            ViolationKeys.Of(LayerRules.ArtDependency(tree)));
        Assert.Empty(LayerRules.ClientDependency(tree));
    }

    [Fact]
    public void InfrastructureMayReferenceOnlyDomainAndApplication()
    {
        var tree = SourceTree.FromSources(
        [
            ("src/AstralBreach.Domain/Run/RunAggregate.cs", RunAggregate),
            ("src/AstralBreach.Application/Ports/IStore.cs", "namespace AstralBreach.Application.Ports;\npublic interface IStore { }"),
            ("src/AstralBreach.Art/Palette.cs", "namespace AstralBreach.Art;\npublic class Palette { }"),
            ("src/AstralBreach.Infrastructure/Good.cs", "using AstralBreach.Domain.Run;\nusing AstralBreach.Application.Ports;\nnamespace AstralBreach.Infrastructure;\npublic class Good { }"),
            ("src/AstralBreach.Infrastructure/BadClient.cs", "using AstralBreach.Client.Startup;\nnamespace AstralBreach.Infrastructure;\npublic class BadClient { }"),
            ("src/AstralBreach.Infrastructure/BadGodot.cs", "using Godot;\nnamespace AstralBreach.Infrastructure;\npublic class BadGodot { }"),
            ("src/AstralBreach.Infrastructure/BadPixel.cs", "namespace AstralBreach.Infrastructure;\npublic class BadPixel { PixelForge.Canvas? _c; }"),
            ("src/AstralBreach.Infrastructure/BadArt.cs", "namespace AstralBreach.Infrastructure;\npublic class BadArt { AstralBreach.Art.Palette? _p; }"),
        ], RuleTestProjects.All);
        Assert.Equal(
            [
                "InfrastructureDependency | src/AstralBreach.Infrastructure/BadArt.cs | AstralBreach.Art",
                "InfrastructureDependency | src/AstralBreach.Infrastructure/BadClient.cs | AstralBreach.Client.Startup",
                "InfrastructureDependency | src/AstralBreach.Infrastructure/BadGodot.cs | Godot",
                "InfrastructureDependency | src/AstralBreach.Infrastructure/BadPixel.cs | PixelForge",
            ],
            ViolationKeys.Of(LayerRules.InfrastructureDependency(tree)));
    }

    [Fact]
    public void DomainCyclesIncludeImplicitEnclosingNamespaceUsage()
    {
        var tree = SourceTree.FromSources(
        [
            ("src/AstralBreach.Domain/Battle/BattleAggregate.cs", "using AstralBreach.Domain.Battle.Modes;\nnamespace AstralBreach.Domain.Battle;\npublic class BattleAggregate { }"),
            ("src/AstralBreach.Domain/Battle/Modes/Mode.cs", "namespace AstralBreach.Domain.Battle.Modes;\npublic class Mode { BattleAggregate? _b; }"),
            ("src/AstralBreach.Domain/Deck/Deck.cs", "namespace AstralBreach.Domain.Deck;\npublic class Deck { Spatial.Grid? _g; }"),
            ("src/AstralBreach.Domain/Spatial/Grid.cs", "namespace AstralBreach.Domain.Spatial;\npublic class Grid { AstralBreach.Domain.Deck.Deck? _d; }"),
            ("src/AstralBreach.Domain/Run/Run.cs", "namespace AstralBreach.Domain.Run;\npublic class RunThing { void M() { Deck.Draw(); } }"),
        ], RuleTestProjects.All);
        Assert.Equal(
            [
                "DomainNamespaceCycle | src/AstralBreach.Domain | Battle -> Battle.Modes -> Battle",
                "DomainNamespaceCycle | src/AstralBreach.Domain | Deck -> Spatial -> Deck",
            ],
            ViolationKeys.Of(CycleRules.DomainNamespaceCycles(tree)));
    }

    [Fact]
    public void DomainModuleOrderReportsReferencesToTheRightAndUnknownModules()
    {
        var tree = SourceTree.FromSources(
        [
            ("src/AstralBreach.Domain/Primitives/UnitId.cs", "namespace AstralBreach.Domain.Primitives;\npublic readonly record struct UnitId(int Value);"),
            ("src/AstralBreach.Domain/Combat/Unit.cs", "using AstralBreach.Domain.Primitives;\nnamespace AstralBreach.Domain.Combat;\npublic class Unit { Battle.Modes.Mode? _m; }"),
            ("src/AstralBreach.Domain/Combat/Abilities/Ability.cs", "using AstralBreach.Domain.Run;\nusing AstralBreach.Domain.Battle.Modes;\nnamespace AstralBreach.Domain.Combat.Abilities;\npublic class Ability { Unit? _u; }"),
            ("src/AstralBreach.Domain/Battle/Modes/Mode.cs", "using AstralBreach.Domain.Combat.Abilities;\nnamespace AstralBreach.Domain.Battle.Modes;\npublic class Mode { }"),
            ("src/AstralBreach.Domain/Run/RunThing.cs", "using AstralBreach.Domain.Items;\nnamespace AstralBreach.Domain.Run;\npublic class RunThing { }"),
            ("src/AstralBreach.Domain/Items/Item.cs", "using AstralBreach.Domain.Meta;\nnamespace AstralBreach.Domain.Items;\npublic class Item { }"),
            ("src/AstralBreach.Domain/Meta/Profile.cs", "namespace AstralBreach.Domain.Meta;\npublic class Profile { }"),
            ("tests/AstralBreach.Domain.Tests/ProfileTests.cs", "using AstralBreach.Domain.Meta;\nnamespace AstralBreach.Domain.Tests;\npublic class ProfileTests { }"),
        ], RuleTestProjects.All);
        Assert.Equal(
            [
                "DomainModuleOrder | src/AstralBreach.Domain | Items (unknown module)",
                "DomainModuleOrder | src/AstralBreach.Domain/Combat/Abilities/Ability.cs | Combat -> Battle",
                "DomainModuleOrder | src/AstralBreach.Domain/Combat/Abilities/Ability.cs | Combat -> Run",
                "DomainModuleOrder | src/AstralBreach.Domain/Combat/Unit.cs | Combat -> Battle",
            ],
            ViolationKeys.Of(DomainModuleRules.DomainModuleOrder(tree)));
    }

    [Fact]
    public void CycleEnumerationFindsEveryElementaryCycleOnce()
    {
        var tree = SourceTree.FromSources(
        [
            ("src/AstralBreach.Domain/A/TA.cs", "using AstralBreach.Domain.B;\nusing AstralBreach.Domain.C;\nnamespace AstralBreach.Domain.A;\npublic class TA { }"),
            ("src/AstralBreach.Domain/B/TB.cs", "using AstralBreach.Domain.A;\nusing AstralBreach.Domain.C;\nnamespace AstralBreach.Domain.B;\npublic class TB { }"),
            ("src/AstralBreach.Domain/C/TC.cs", "using AstralBreach.Domain.A;\nnamespace AstralBreach.Domain.C;\npublic class TC { }"),
        ], RuleTestProjects.All);
        Assert.Equal(
            [
                "DomainNamespaceCycle | src/AstralBreach.Domain | A -> B -> A",
                "DomainNamespaceCycle | src/AstralBreach.Domain | A -> B -> C -> A",
                "DomainNamespaceCycle | src/AstralBreach.Domain | A -> C -> A",
            ],
            ViolationKeys.Of(CycleRules.DomainNamespaceCycles(tree)));
    }

    [Fact]
    public void TypesPerFileReportsExtraAndMisnamedTypes()
    {
        var tree = SourceTree.FromSources(
        [
            ("src/X/Good.cs", "namespace X;\npublic partial class Good { public class Nested { } }\npublic partial class Good { }"),
            ("src/X/Many.cs", "namespace X;\npublic class Many { }\npublic record Extra(int A);\npublic enum Mode { A }"),
            ("src/X/Wrong.cs", "namespace X;\npublic class Right { }"),
            ("src/X/Result`1.cs", "namespace X;\npublic class Result<T> { }"),
            ("src/X/Program.cs", "System.Console.WriteLine(1);"),
        ], RuleTestProjects.All);
        Assert.Equal(
            [
                "TypesPerFile | src/X/Many.cs | Extra",
                "TypesPerFile | src/X/Many.cs | Mode",
                "TypesPerFile | src/X/Wrong.cs | Right",
            ],
            ViolationKeys.Of(FileRules.TypesPerFile(tree)));
    }

    [Fact]
    public void TypesPerFileAcceptsStyleCopGenericFileNames()
    {
        var tree = SourceTree.FromSources(
        [
            ("src/X/SaveLoadResult{T}.cs", "namespace X;\npublic sealed record SaveLoadResult<T>(T Value);"),
            ("src/X/SaveLoadResult.cs", "namespace X;\npublic static class SaveLoadResult { }"),
            ("src/X/Map{TKey,TValue}.cs", "namespace X;\npublic class Map<[A] in TKey, out TValue> where TKey : notnull { }"),
            ("src/X/Pair{TFirst, TSecond}.cs", "namespace X;\npublic delegate void Pair<TFirst, TSecond>(TFirst a, TSecond b);"),
            ("src/X/Box{T}.cs", "namespace X;\npublic class Box<TItem> { }"),
        ], RuleTestProjects.All);
        Assert.Equal(["TypesPerFile | src/X/Box{T}.cs | Box`1"], ViolationKeys.Of(FileRules.TypesPerFile(tree)));
    }

    [Fact]
    public void TypesPerFileNamesPartialTypesSplitAcrossFiles()
    {
        var tree = SourceTree.FromSources(
        [
            ("src/X/Parser.cs", "namespace X;\ninternal sealed partial class Parser { }"),
            ("src/X/Parser.Members.cs", "namespace X;\ninternal sealed partial class Parser { }"),
            ("src/X/Node.cs", "namespace X;\npublic partial class Node { }\npublic partial class Other { }"),
        ], RuleTestProjects.All);
        Violation[] violations = [.. FileRules.TypesPerFile(tree).OrderBy(v => v.Key, StringComparer.Ordinal)];
        Assert.Equal(["TypesPerFile | src/X/Node.cs | Other", "TypesPerFile | src/X/Parser.Members.cs | Parser"], violations.Select(v => v.Key));
        Assert.DoesNotContain("partial type split", violations[0].Detail, StringComparison.Ordinal);
        Assert.Equal("partial type split across files: class Parser is also declared in src/X/Parser.cs", violations[1].Detail);
    }

    [Fact]
    public void SizeRulesUseTheDocumentedLimits()
    {
        string longBody = string.Join('\n', Enumerable.Range(0, ArchitectureLimits.MaxBodyLines + 1).Select(i => $"Call{i}();"));
        string branches = string.Join(' ', Enumerable.Range(0, ArchitectureLimits.MaxCyclomaticComplexity).Select(i => $"if (a{i}) {{ }}"));
        var tree = SourceTree.FromSources(
        [
            ("src/X/S.cs", $$"""
                namespace X;
                public class S
                {
                    void Long()
                    {
                {{longBody}}
                    }
                    void Branchy() { {{branches}} }
                    void Many(int a, int b, int c, int d, int e, int f, int g, int h) { }
                    void Seven(int a, int b, int c, int d, int e, int f, int g) { }
                }
                """),
        ], RuleTestProjects.All);
        Assert.Equal(["MethodLength | src/X/S.cs | S.Long(0)"], ViolationKeys.Of(MemberRules.MethodLength(tree)));
        Assert.Equal(["Complexity | src/X/S.cs | S.Branchy(0)"], ViolationKeys.Of(MemberRules.Complexity(tree)));
        Assert.Equal(["ParameterCount | src/X/S.cs | S.Many(8)"], ViolationKeys.Of(MemberRules.ParameterCount(tree)));
    }

    [Fact]
    public void ApplicationApiRuleRunsAgainstTheRealAssemblyAndExemptsPorts()
    {
        List<Violation> violations = [.. ApplicationApiRule.Check(ApplicationApiRule.LoadApplicationAssembly())];
        Assert.DoesNotContain(violations, v => v.Path.StartsWith("AstralBreach.Application.Ports.", StringComparison.Ordinal));
        Assert.DoesNotContain(violations, v => v.Member.Contains("-> AstralBreach.Domain.Primitives.", StringComparison.Ordinal));
        Assert.All(violations, v => Assert.Contains("-> AstralBreach.Domain.", v.Member, StringComparison.Ordinal));
    }
}
