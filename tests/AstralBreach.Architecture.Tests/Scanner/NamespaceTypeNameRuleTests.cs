using System.Collections.Immutable;
using AstralBreach.Architecture.Tests.Rules;

namespace AstralBreach.Architecture.Tests.Scanner;

/// <summary>"No namespace shares a type's name" on synthetic projects.</summary>
public sealed class NamespaceTypeNameRuleTests
{
    private static readonly ImmutableArray<ProjectRoot> Game = [new("src/Game/", "Game")];

    private static List<string> Violations(IEnumerable<(string Path, string Text)> sources, IReadOnlyList<ProjectRoot> projects) =>
        ViolationKeys.Of(NamespaceRules.NamespaceTypeNames(SourceTree.FromSources(sources, projects)));

    private static string Key(string clash) => $"NamespaceTypeName | src/Game/ | {clash}";

    [Fact]
    public void ReportsASegmentEqualToATypeOfTheProjectAndWhereTheTypeIs()
    {
        SourceTree tree = SourceTree.FromSources(
        [
            ("src/Game/Run/RunAggregate.cs", "namespace Game.Run;\npublic class RunAggregate { }"),
            ("src/Game/Battle/Run.cs", "namespace Game.Battle;\npublic class Run { }\npublic class Run<T> { }"),
            ("src/Game/Other/Run.cs", "namespace Game.Other;\npublic class Run { }"),
            ("src/Game/Battle/Log/Entry.cs", "namespace Game.Battle.Log;\npublic enum Entry { A }"),
        ],
        Game);
        Violation violation = Assert.Single(NamespaceRules.NamespaceTypeNames(tree));
        Assert.Equal(Key("Game.Run = Run"), violation.Key);
        Assert.Contains("namespace Game.Run", violation.Detail, StringComparison.Ordinal);
        Assert.Contains("type Run, declared in src/Game/Battle/Run.cs, src/Game/Other/Run.cs; rename one", violation.Detail, StringComparison.Ordinal);
    }

    [Fact]
    public void ReportsOneClashOncePerNamespacePrefix()
    {
        List<string> keys = Violations(
        [
            ("src/Game/Types/Battle.cs", "namespace Game.Types;\npublic class Battle { }"),
            ("src/Game/Battle/Modes/Mode.cs", "namespace Game.Battle.Modes;\npublic class Mode { }"),
            ("src/Game/Battle/Scaling/Scale.cs", "namespace Game.Battle.Scaling;\npublic class Scale { }"),
            ("src/Game/Battle/Scaling/Other.cs", "namespace Game.Battle.Scaling;\npublic class Other { }"),
            ("src/Game/A/Battle/Ax.cs", "namespace Game.A.Battle;\npublic class Ax { }"),
            ("src/Game/B/Battle/Bx.cs", "namespace Game.B.Battle;\npublic class Bx { }"),
            ("src/Game/Spin/Spin/Spin.cs", "namespace Game.Spin.Spin;\npublic class Spin { }"),
        ],
        Game);
        Assert.Equal(
            [
                Key("Game.A.Battle = Battle"),
                Key("Game.B.Battle = Battle"),
                Key("Game.Battle = Battle"),
                Key("Game.Spin = Spin"),
                Key("Game.Spin.Spin = Spin"),
            ],
            keys);
    }

    [Fact]
    public void CountsTypesOfEveryKindArityAndNesting()
    {
        List<string> keys = Violations(
        [
            ("src/Game/Types.cs", "namespace Game;\npublic enum Mode { A }\npublic delegate void Hook();\npublic record Box<T>(T V);\npublic class Outer { class Run { } }"),
            ("src/Game/Mode/A.cs", "namespace Game.Mode;\npublic class A { }"),
            ("src/Game/Hook/B.cs", "namespace Game.Hook;\npublic class B { }"),
            ("src/Game/Box/C.cs", "namespace Game.Box;\npublic class C { }"),
            ("src/Game/Run/D.cs", "namespace Game.Run;\npublic class D { }"),
        ],
        Game);
        Assert.Equal([Key("Game.Box = Box"), Key("Game.Hook = Hook"), Key("Game.Mode = Mode"), Key("Game.Run = Run")], keys);
    }

    [Fact]
    public void IgnoresTheRootSegmentsAndNamesThatOnlyContainATypeName()
    {
        List<string> keys = Violations(
        [
            ("src/Game/Game.cs", "namespace Game;\npublic class Game { }"),
            ("src/Game/Runner/Runner.cs", "namespace Game.Runner;\npublic class Runner { }"),
            ("src/Game/Runs/RunLog.cs", "namespace Game.Runs;\npublic class RunLog { }"),
            ("src/Game/Rerun/Run.cs", "namespace Game.Rerun;\npublic class Run { }"),
        ],
        Game);
        Assert.Equal([Key("Game.Runner = Runner")], keys);
    }

    /// <summary>Only a segment below the root counts: <c>Gamer</c> only starts like the root <c>Game</c>.</summary>
    [Fact]
    public void IgnoresANamespaceOutsideTheRoot()
    {
        List<string> keys = Violations(
        [
            ("src/Game/Start.cs", "namespace Gamer.Run;\npublic class Start { }"),
            ("src/Game/Run.cs", "namespace Game;\npublic class Run { }"),
        ],
        Game);
        Assert.Empty(keys);
    }

    [Fact]
    public void IsCaseSensitive()
    {
        List<string> keys = Violations(
        [
            ("src/Game/Io.cs", "namespace Game;\npublic class Io { }"),
            ("src/Game/IO/Disk.cs", "namespace Game.IO;\npublic class Disk { }"),
        ],
        Game);
        Assert.Empty(keys);
    }

    [Fact]
    public void IgnoresTypesOfOtherProjects()
    {
        List<string> keys = Violations(
        [
            ("src/Game/Run/Start.cs", "namespace Game.Run;\npublic class Start { }"),
            ("src/Other/Run.cs", "namespace Other;\npublic class Run { }"),
            ("src/Other/Cases/Case.cs", "namespace Other.Cases;\npublic class Case { }"),
        ],
        [new ProjectRoot("src/Game/", "Game"), new ProjectRoot("src/Other/", "Other")]);
        Assert.Empty(keys);
    }

    /// <summary>The scanner's own project may not carry a baseline entry, so its violations must say they are inside it.</summary>
    [Fact]
    public void AClashInTheArchitectureTestsProjectIsReportedInsideIt()
    {
        SourceTree tree = SourceTree.FromSources(
        [
            ("tests/AstralBreach.Architecture.Tests/Scanner/Rules.cs", "namespace AstralBreach.Architecture.Tests.Scanner;\ninternal sealed class Rules { }"),
            ("tests/AstralBreach.Architecture.Tests/Rules/Check.cs", "namespace AstralBreach.Architecture.Tests.Rules;\ninternal sealed class Check { }"),
        ],
        [new ProjectRoot(SourceTree.ArchitectureTestsRoot, "AstralBreach.Architecture.Tests")]);
        Violation violation = Assert.Single(NamespaceRules.NamespaceTypeNames(tree));
        Assert.True(violation.IsIn(SourceTree.ArchitectureTestsRoot), violation.Path);
    }
}
