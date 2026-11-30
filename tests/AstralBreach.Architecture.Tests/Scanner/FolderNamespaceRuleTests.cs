using System.Collections.Immutable;
using AstralBreach.Architecture.Tests.Rules;

namespace AstralBreach.Architecture.Tests.Scanner;

/// <summary>"Folder = namespace" on synthetic projects.</summary>
public sealed class FolderNamespaceRuleTests
{
    private static readonly ImmutableArray<ProjectRoot> Game = [new("src/Game/", "Game")];

    private static SourceTree Tree(IEnumerable<(string Path, string Text)> sources, IReadOnlyList<ProjectRoot> projects) =>
        SourceTree.FromSources(sources, projects);

    private static List<string> Violations(IEnumerable<(string Path, string Text)> sources, IReadOnlyList<ProjectRoot> projects) =>
        ViolationKeys.Of(FileRules.FolderNamespace(Tree(sources, projects)));

    private static string Key(string path) => $"FolderNamespace | {path} | (namespace)";

    [Fact]
    public void AcceptsTheFolderPathUnderTheRoot()
    {
        SourceTree tree = Tree(
        [
            ("src/Game/Root.cs", "namespace Game;\npublic class Root { }"),
            ("src/Game/Battle/Unit.cs", "namespace Game.Battle;\npublic class Unit { }"),
            ("src/Game/Battle/Modes/Mode.cs", "namespace Game.Battle.Modes { public class Mode { } }"),
            ("src/Game/Dotted.Folder/Thing.cs", "namespace Game.Dotted.Folder;\npublic class Thing { }"),
        ],
        Game);
        Assert.Empty(FileRules.FolderNamespace(tree));
    }

    [Fact]
    public void NamesTheFileAndBothNamespaces()
    {
        SourceTree tree = Tree([("src/Game/Battle/Unit.cs", "namespace Game.Combat;\npublic class Unit { }")], Game);
        Violation violation = Assert.Single(FileRules.FolderNamespace(tree));
        Assert.Equal(Key("src/Game/Battle/Unit.cs"), violation.Key);
        Assert.Contains("declares Game.Combat", violation.Detail, StringComparison.Ordinal);
        Assert.Contains("requires Game.Battle", violation.Detail, StringComparison.Ordinal);
    }

    [Fact]
    public void RejectsMissingExtraAndMismatchedNamespaces()
    {
        List<string> keys = Violations(
        [
            ("src/Game/None.cs", "public class None { }"),
            ("src/Game/Two.cs", "namespace Game { public class Two { } }\nnamespace Game.Extra { public class Three { } }"),
            ("src/Game/Block/Wrong.cs", "namespace Game { public class Wrong { } }"),
            ("src/Game/Block/Right.cs", "namespace Game.Block { public class Right { } }"),
            ("src/Game/Other/Prefix.cs", "namespace Game.Other.Deeper;\npublic class Prefix { }"),
            ("src/Game/Case/Lower.cs", "namespace Game.case;\npublic class Lower { }"),
            ("src/Game/Tail/Same.cs", "namespace Game.Elsewhere.Tail { }"),
        ],
        Game);
        Assert.Equal(
            [
                Key("src/Game/Block/Wrong.cs"),
                Key("src/Game/Case/Lower.cs"),
                Key("src/Game/None.cs"),
                Key("src/Game/Other/Prefix.cs"),
                Key("src/Game/Tail/Same.cs"),
                Key("src/Game/Two.cs"),
            ],
            keys);
    }

    /// <summary>Nested blocks declare two namespaces, even when the inner one is the right one.</summary>
    [Fact]
    public void RejectsNestedNamespaceBlocks()
    {
        List<string> keys = Violations(
            [("src/Game/Battle/X.cs", "namespace Game { namespace Battle { public class X { } } }")],
            Game);
        Assert.Equal([Key("src/Game/Battle/X.cs")], keys);
    }

    [Fact]
    public void RejectsATypeOutsideTheNamespaceBlock()
    {
        List<string> keys = Violations(
        [
            ("src/Game/Battle/Before.cs", "public class Before { }\nnamespace Game.Battle { }"),
            ("src/Game/Battle/After.cs", "namespace Game.Battle { }\npublic delegate void After();"),
            ("src/Game/Battle/Inside.cs", "namespace Game.Battle { public delegate void Inside(); }"),
            ("src/Game/Battle/Later.cs", "namespace Game.Battle { public class First { } }\npublic delegate void After();"),
        ],
        Game);
        Assert.Equal([Key("src/Game/Battle/After.cs"), Key("src/Game/Battle/Before.cs"), Key("src/Game/Battle/Later.cs")], keys);
    }

    [Fact]
    public void RejectsTopLevelStatements()
    {
        SourceTree tree = Tree([("src/Game/Program.cs", "System.Console.WriteLine(1);\nnamespace Game { public class Helper { } }")], Game);
        Violation violation = Assert.Single(FileRules.FolderNamespace(tree));
        Assert.Contains("top-level statements", violation.Detail, StringComparison.Ordinal);
    }
}
