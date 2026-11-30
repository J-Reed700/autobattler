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

    private static List<string> Keys(IEnumerable<Violation> violations) => [.. violations.Select(v => v.Key).Order(StringComparer.Ordinal)];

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
            ("src/AstralBreach.Client/E.cs", "using AstralBreach.Infrastructure.Catalogs;\nusing AstralBreach.Domain.Primitives;\nnamespace AstralBreach.Client;\npublic class E { }"),
            ("src/AstralBreach.Client/Scenes/UI/GameApp.cs", "using AstralBreach.Infrastructure.Catalogs;\nnamespace AstralBreach.Client.Scenes.UI;\npublic class GameApp { }"),
            ("src/AstralBreach.Client/F.cs", "namespace AstralBreach.Client;\npublic class F { void M() { var s = \"AstralBreach.Domain.Run.RunAggregate\"; Run.Start(); } }"),
        ]);
        Assert.Equal(
            [
                "ClientDependency | src/AstralBreach.Client/A.cs | AstralBreach.Domain.Run",
                "ClientDependency | src/AstralBreach.Client/B.cs | AstralBreach.Domain.Run",
                "ClientDependency | src/AstralBreach.Client/C.cs | AstralBreach.Domain.Run",
                "ClientDependency | src/AstralBreach.Client/D.cs | AstralBreach.Domain.Run",
                "ClientDependency | src/AstralBreach.Client/E.cs | AstralBreach.Infrastructure.Catalogs",
            ],
            Keys(LayerRules.ClientDependency(tree)));
    }

    [Fact]
    public void LayerIoCatchesGodotAndSystemIoDirectivesAndQualifiedNames()
    {
        var tree = SourceTree.FromSources(
        [
            ("src/AstralBreach.Domain/A.cs", "using Godot;\nnamespace AstralBreach.Domain;\npublic class A { }"),
            ("src/AstralBreach.Domain/B.cs", "using static System.IO.File;\nnamespace AstralBreach.Domain;\npublic class B { string M() => ReadAllText(\"x\"); }"),
            ("src/AstralBreach.Application/C.cs", "namespace AstralBreach.Application;\npublic class C { void M() { System.IO.Directory.CreateDirectory(\"x\"); } }"),
            ("src/AstralBreach.Domain/D.cs", "namespace AstralBreach.Domain;\npublic class D { public string Path { get; } = \"\"; int M() => this.Path.Length + other.File; }"),
            ("src/AstralBreach.Infrastructure/E.cs", "namespace AstralBreach.Infrastructure;\npublic class E { string M() => File.ReadAllText(\"x\"); }"),
        ]);
        Assert.Equal(
            [
                "LayerIo | src/AstralBreach.Application/C.cs | System.IO",
                "LayerIo | src/AstralBreach.Domain/A.cs | Godot",
                "LayerIo | src/AstralBreach.Domain/B.cs | System.IO",
            ],
            Keys(LayerRules.LayerIo(tree)));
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
        ]);
        Assert.Equal(
            [
                "DomainNamespaceCycle | src/AstralBreach.Domain | Battle -> Battle.Modes -> Battle",
                "DomainNamespaceCycle | src/AstralBreach.Domain | Deck -> Spatial -> Deck",
            ],
            Keys(CycleRules.DomainNamespaceCycles(tree)));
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
        ]);
        Assert.Equal(
            [
                "DomainModuleOrder | src/AstralBreach.Domain | Items (unknown module)",
                "DomainModuleOrder | src/AstralBreach.Domain/Combat/Abilities/Ability.cs | Combat -> Battle",
                "DomainModuleOrder | src/AstralBreach.Domain/Combat/Abilities/Ability.cs | Combat -> Run",
                "DomainModuleOrder | src/AstralBreach.Domain/Combat/Unit.cs | Combat -> Battle",
            ],
            Keys(DomainModuleRules.DomainModuleOrder(tree)));
    }

    [Fact]
    public void CycleEnumerationFindsEveryElementaryCycleOnce()
    {
        var tree = SourceTree.FromSources(
        [
            ("src/AstralBreach.Domain/A/TA.cs", "using AstralBreach.Domain.B;\nusing AstralBreach.Domain.C;\nnamespace AstralBreach.Domain.A;\npublic class TA { }"),
            ("src/AstralBreach.Domain/B/TB.cs", "using AstralBreach.Domain.A;\nusing AstralBreach.Domain.C;\nnamespace AstralBreach.Domain.B;\npublic class TB { }"),
            ("src/AstralBreach.Domain/C/TC.cs", "using AstralBreach.Domain.A;\nnamespace AstralBreach.Domain.C;\npublic class TC { }"),
        ]);
        Assert.Equal(
            [
                "DomainNamespaceCycle | src/AstralBreach.Domain | A -> B -> A",
                "DomainNamespaceCycle | src/AstralBreach.Domain | A -> B -> C -> A",
                "DomainNamespaceCycle | src/AstralBreach.Domain | A -> C -> A",
            ],
            Keys(CycleRules.DomainNamespaceCycles(tree)));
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
        ]);
        Assert.Equal(
            [
                "TypesPerFile | src/X/Many.cs | Extra",
                "TypesPerFile | src/X/Many.cs | Mode",
                "TypesPerFile | src/X/Wrong.cs | Right",
            ],
            Keys(FileRules.TypesPerFile(tree)));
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
        ]);
        Assert.Equal(["TypesPerFile | src/X/Box{T}.cs | Box`1"], Keys(FileRules.TypesPerFile(tree)));
    }

    [Fact]
    public void TypesPerFileNamesPartialTypesSplitAcrossFiles()
    {
        var tree = SourceTree.FromSources(
        [
            ("src/X/Parser.cs", "namespace X;\ninternal sealed partial class Parser { }"),
            ("src/X/Parser.Members.cs", "namespace X;\ninternal sealed partial class Parser { }"),
            ("src/X/Node.cs", "namespace X;\npublic partial class Node { }\npublic partial class Other { }"),
        ]);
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
        ]);
        Assert.Equal(["MethodLength | src/X/S.cs | S.Long(0)"], Keys(MemberRules.MethodLength(tree)));
        Assert.Equal(["Complexity | src/X/S.cs | S.Branchy(0)"], Keys(MemberRules.Complexity(tree)));
        Assert.Equal(["ParameterCount | src/X/S.cs | S.Many(8)"], Keys(MemberRules.ParameterCount(tree)));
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
