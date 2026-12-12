using System.Collections.Immutable;
using AstralBreach.Architecture.Tests.Compiled;
using AstralBreach.TestSupport;

namespace AstralBreach.Architecture.Tests;

/// <summary>
/// <c>tests/AstralBreach.TestSupport</c> holds helpers for the test projects only. Shipping code that leaned on it
/// would carry xunit and test-only file writing into the game and the tools. The rule is checked in what was built,
/// as the pure-layer rules are, once per configuration. Whatever added it (any build file, a task, a package), a
/// test-support source file compiled into a shipping assembly leaves its types in that assembly's metadata, and a
/// reference to the library or xunit that shipping code uses leaves an assembly reference there, or in the metadata
/// of an assembly it references. Not seen: a reference nothing uses, which leaves no mark, a package version other
/// than the one this project resolves, test code copied in as text under another namespace, or an assembly loaded by
/// path at run time.
/// </summary>
public sealed class TestSupportBoundaryTests
{
    /// <summary>
    /// The assembly of each project under <c>src/</c> and <c>tools/</c>, named as its project file is. This test
    /// project references each of them, so each is built here in this run's configuration. The walk loads each
    /// assembly they reference as this project resolves it, so a package version that differs between projects is not
    /// seen.
    /// </summary>
    private static readonly ImmutableArray<string> ShippingAssemblies =
    [
        "AstralBreach.Application", "AstralBreach.Art", "AstralBreach.Art.Sheet", "AstralBreach.Audio",
        "AstralBreach.BalanceRunner", "AstralBreach.Client", "AstralBreach.Domain", "AstralBreach.Gate",
        "AstralBreach.Infrastructure", "PixelForge.Studio.Server",
    ];

    private static readonly ImmutableArray<string> ShippingFolders = ["src", "tools"];

    [Fact]
    public void NoShippedAssemblyHoldsTestCode()
    {
        ImmutableArray<CompiledAssembly> shipped = ShippedAssemblies.From(ShippingAssemblies);

        string[] problems =
        [
            .. shipped.SelectMany(assembly => TestCodeRules.TestCode(assembly).Select(problem => $"{assembly.Name} {problem}")),
        ];

        Assert.True(problems.Length == 0, "Only test projects may use AstralBreach.TestSupport or xunit:\n" + string.Join('\n', problems));
    }

    /// <summary>
    /// A named assembly the walk would pass over, as one of the runtime's or a test assembly, is never read, so naming
    /// one throws rather than checking nothing.
    /// </summary>
    [Theory]
    [InlineData("System.Runtime")]
    [InlineData("AstralBreach.TestSupport")]
    [InlineData("xunit.core")]
    public void NamingAnAssemblyTheWalkSkipsThrows(string name) =>
        Assert.Throws<InvalidOperationException>(() => ShippedAssemblies.From([name]));

    /// <summary>The walk reaches past the named assemblies: the client references Godot's.</summary>
    [Fact]
    public void TheWalkReadsWhatAShippingAssemblyReferences() =>
        Assert.Contains("GodotSharp", ShippedAssemblies.From(["AstralBreach.Client"]).Select(assembly => assembly.Name));

    /// <summary>The walk stops at the runtime's own libraries and at test assemblies; this test assembly reaches both.</summary>
    [Fact]
    public void TheWalkStopsAtTheRuntimeAndAtTestAssemblies()
    {
        string[] names =
        [
            .. ShippedAssemblies.From(["AstralBreach.Architecture.Tests"]).Select(assembly => assembly.Name),
        ];

        Assert.Contains("AstralBreach.Domain", names);
        Assert.DoesNotContain("System.Runtime", names);
        Assert.DoesNotContain("AstralBreach.TestSupport", names);
        Assert.DoesNotContain("xunit.core", names);
    }

    /// <summary>The rule passes on a reader that finds nothing; this test assembly's own references must show.</summary>
    [Fact]
    public void ATestAssemblysReferencesShow()
    {
        string[] found = [.. TestCodeRules.TestCode(CompiledAssembly.Of(typeof(TestSupportBoundaryTests).Assembly))];

        Assert.Contains("references AstralBreach.TestSupport", found);
        Assert.Contains("references xunit.core", found);
        Assert.Contains("references xunit.assert", found);
    }

    /// <summary>A source file compiled in from TestSupport leaves its types behind and no reference.</summary>
    [Fact]
    public void ATestSupportTypeShows() =>
        Assert.Contains(
            $"defines {typeof(RepositoryRoot).FullName}",
            TestCodeRules.TestCode(CompiledAssembly.Of(typeof(RepositoryRoot).Assembly)));

    [Theory]
    [InlineData("AstralBreach.TestSupport", true)]
    [InlineData("astralbreach.testsupport", true)]
    [InlineData("xunit", true)]
    [InlineData("xunit.core", true)]
    [InlineData("XUnit.Assert", true)]
    [InlineData("xunit.v3.core", true)]
    [InlineData("AstralBreach.TestSupportTools", false)]
    [InlineData("xunitlike", false)]
    public void TestAssembliesAreKnownByName(string name, bool isTestAssembly) =>
        Assert.Equal(isTestAssembly, TestCodeRules.IsTestAssembly(name));

    /// <summary>
    /// Lists the project files under <c>src/</c> and <c>tools/</c> by name, reading none of them, so a new project
    /// cannot ship unchecked by being left out of <see cref="ShippingAssemblies"/>. Each must be a C# project: the
    /// source rules read only <c>*.cs</c> files.
    /// </summary>
    [Fact]
    public void EveryProjectUnderSrcAndToolsIsChecked()
    {
        string root = RepositoryRoot.Find();
        string[] projects = [.. ShippingFolders.SelectMany(folder => ProjectFiles.Under(Path.Combine(root, folder)))];

        string[] notCSharp = [.. projects.Where(path => !ProjectFiles.IsCSharp(path)).Select(path => Path.GetRelativePath(root, path))];
        Assert.True(notCSharp.Length == 0, $"src/ and tools/ may hold only C# projects: {string.Join(", ", notCSharp)}");
        Assert.Equal(
            ShippingAssemblies.Order(StringComparer.Ordinal),
            projects.Select(Path.GetFileNameWithoutExtension).OfType<string>().Order(StringComparer.Ordinal));
    }

    /// <summary>
    /// The gates run every <c>tests/*/*.Tests.csproj</c>; this library must not look like one of them. Reads the text
    /// of <c>tests/AstralBreach.TestSupport/AstralBreach.TestSupport.csproj</c> alone, not the build files that apply
    /// to it.
    /// </summary>
    [Fact]
    public void TestSupportIsALibraryNotATestProject()
    {
        string text = File.ReadAllText(Path.Combine(RepositoryRoot.Find(), "tests", "AstralBreach.TestSupport", "AstralBreach.TestSupport.csproj"));

        Assert.DoesNotContain("Microsoft.NET.Test.Sdk", text, StringComparison.Ordinal);
        Assert.Contains("<IsTestProject>false</IsTestProject>", text, StringComparison.Ordinal);
    }
}
