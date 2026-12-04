using System.Collections.Immutable;
using AstralBreach.Application.Services;
using AstralBreach.Architecture.Tests.Compiled;
using AstralBreach.Art.Units;
using AstralBreach.Audio.Cues;
using AstralBreach.Domain.Primitives;
using AstralBreach.TestSupport;
using PixelForge.Sky;

namespace AstralBreach.Architecture.Tests;

/// <summary>
/// The pure layers checked in what the compiler built rather than in source or project text, so a reference counts
/// however it got in: a global using from a build file, a package, a project reference and a qualified name all
/// leave one in the assembly's metadata. Each rule has an assembly that must break it, so a reader that saw nothing
/// would fail here instead of passing every layer.
/// </summary>
public sealed class PureLayerAssemblyTests
{
    private const string InteropServices = "System.Runtime.InteropServices";
    private const string CollectionsMarshal = "System.Runtime.InteropServices.CollectionsMarshal";

    [Theory]
    [InlineData(typeof(UnitDefId))]
    [InlineData(typeof(BattleSession))]
    [InlineData(typeof(SfxCueTable))]
    [InlineData(typeof(UnitPortraitRenderer))]
    [InlineData(typeof(SkyPainter))]
    public void PureLayersReferenceNoForbiddenType(Type layerType)
    {
        string[] used = [.. PureLayerRules.ForbiddenTypes(CompiledAssembly.Of(layerType.Assembly))];

        Assert.True(used.Length == 0, $"{layerType.Assembly.GetName().Name} references {string.Join("; ", used)}");
    }

    /// <summary>A native call reaches the file system or the network without any type from those namespaces.</summary>
    [Theory]
    [InlineData(typeof(UnitDefId))]
    [InlineData(typeof(BattleSession))]
    [InlineData(typeof(SfxCueTable))]
    [InlineData(typeof(UnitPortraitRenderer))]
    [InlineData(typeof(SkyPainter))]
    public void PureLayersMakeNoNativeCall(Type layerType)
    {
        string[] calls = [.. PureLayerRules.NativeCalls(CompiledAssembly.Of(layerType.Assembly))];

        Assert.True(calls.Length == 0, $"{layerType.Assembly.GetName().Name} can call native code: {string.Join("; ", calls)}");
    }

    /// <summary>
    /// Each pure layer references exactly the assemblies it uses today, so a type that reaches the outside from any
    /// other (a process, the console, an XML file) is out whatever its namespace, and the list cannot be widened
    /// ahead of a use. The run in each configuration checks that configuration's build.
    /// </summary>
    [Theory]
    [InlineData(typeof(UnitDefId), "System.Collections System.Collections.Immutable System.Linq System.Runtime System.Runtime.InteropServices")]
    [InlineData(typeof(BattleSession), "AstralBreach.Domain System.Collections System.Collections.Immutable System.Linq System.Runtime")]
    [InlineData(typeof(SfxCueTable), "System.Collections System.Collections.Immutable System.Memory System.Runtime")]
    [InlineData(typeof(UnitPortraitRenderer), "PixelForge System.Collections System.Collections.Immutable System.Linq System.Numerics.Vectors System.Runtime")]
    [InlineData(typeof(SkyPainter), "System.Collections System.Collections.Immutable System.Numerics.Vectors System.Runtime System.Threading System.Threading.Tasks.Parallel")]
    public void PureLayersReferenceExactlyTheirAllowedAssemblies(Type layerType, string allowed)
    {
        CompiledAssembly layer = CompiledAssembly.Of(layerType.Assembly);
        string[] differences = [.. PureLayerRules.AllowlistDifferences(layer, allowed.Split(' '))];

        Assert.True(differences.Length == 0, $"{layer.Name} {string.Join("; ", differences)}. Its allowlist: {allowed}");
    }

    /// <summary>
    /// Domain needs one type of <c>System.Runtime.InteropServices</c>: <c>CollectionsMarshal</c>, which the compiler
    /// calls to fill collection expressions. The rest of that assembly (<c>NativeLibrary</c>, <c>ComWrappers</c>,
    /// <c>PosixSignalRegistration</c>) reaches outside the process. Compared exactly, as the assemblies are.
    /// </summary>
    [Fact]
    public void TheDomainUsesOnlyCollectionsMarshalFromInteropServices() =>
        Assert.Equal([CollectionsMarshal], PureLayerRules.TypesFrom(CompiledAssembly.Of(typeof(UnitDefId).Assembly), InteropServices));

    [Fact]
    public void TheDomainUsesNoNonDeterministicClockOrRandomSource()
    {
        string[] found = [.. PureLayerRules.NonDeterministicCalls(CompiledAssembly.Of(typeof(UnitDefId).Assembly))];

        Assert.True(found.Length == 0, $"AstralBreach.Domain uses non-deterministic API(s): {string.Join("; ", found)}");
    }

    [Theory]
    [InlineData("System", "Random")]
    [InlineData("System", "DateTime")]
    [InlineData("System.Diagnostics", "Stopwatch")]
    [InlineData("System", "TimeProvider")]
    public void NonDeterministicTypesShow(string typeNamespace, string name) =>
        Assert.Single(PureLayerRules.NonDeterministicCalls(AssemblyReferencing(typeNamespace, name)));

    [Theory]
    [InlineData("System", "Guid", "NewGuid", true)]
    [InlineData("System", "Guid", "TryParseExact", false)]
    [InlineData("System", "DateTimeOffset", "get_UtcNow", true)]
    [InlineData("System", "DateTimeOffset", "get_Now", true)]
    [InlineData("System", "DateTimeOffset", ".ctor", false)]
    public void NonDeterministicMembersShowAndPassiveValueMembersPass(
        string typeNamespace,
        string name,
        string member,
        bool expectedViolation)
    {
        var sample = new CompiledAssembly(
            "Sample",
            ["System.Runtime"],
            [new ReferencedType("System.Runtime", typeNamespace, name, [member])],
            [],
            [],
            AllowsUnsafeCode: false);

        IEnumerable<string> found = PureLayerRules.NonDeterministicCalls(sample);
        if (expectedViolation)
        {
            Assert.Single(found);
        }
        else
        {
            Assert.Empty(found);
        }
    }

    [Fact]
    public void AnAssemblyOffTheAllowlistShows() =>
        Assert.Equal(
            ["references System.Console, which is not listed"],
            PureLayerRules.AllowlistDifferences(AssemblyReferencingAssemblies(["System.Runtime", "System.Console"]), ["System.Runtime"]));

    /// <summary>The list is exact, so one that names an assembly the layer does not reference fails as well.</summary>
    [Fact]
    public void AListedAssemblyTheLayerDoesNotReferenceShows() =>
        Assert.Equal(
            ["lists System.Console, which it does not reference"],
            PureLayerRules.AllowlistDifferences(AssemblyReferencingAssemblies(["System.Runtime"]), ["System.Runtime", "System.Console"]));

    /// <summary>
    /// Every type used from the assembly shows, so one beside <c>CollectionsMarshal</c> breaks the exact list. A type
    /// of the same namespace from another assembly (<c>GCHandle</c> comes from <c>System.Runtime</c>) does not.
    /// </summary>
    [Fact]
    public void EveryTypeUsedFromAnAssemblyShows()
    {
        CompiledAssembly sample = new(
            "Sample",
            [InteropServices, "System.Runtime"],
            [
                new ReferencedType(InteropServices, InteropServices, "NativeLibrary", []),
                new ReferencedType(InteropServices, InteropServices, "CollectionsMarshal", []),
                new ReferencedType("System.Runtime", InteropServices, "GCHandle", []),
            ],
            [],
            [],
            AllowsUnsafeCode: false);

        Assert.Equal([CollectionsMarshal, $"{InteropServices}.NativeLibrary"], PureLayerRules.TypesFrom(sample, InteropServices));
    }

    /// <summary>TestSupport writes golden files, so its file-system calls must show.</summary>
    [Fact]
    public void TheFileSystemTypesOfAnAssemblyThatUsesThemShow()
    {
        CompiledAssembly testSupport = CompiledAssembly.Of(typeof(GoldenFolder).Assembly);

        ReferencedType file = Assert.Single(testSupport.TypesIn(PureLayerRules.ForbiddenNamespaces), type => type.FullName == "System.IO.File");
        Assert.Contains("WriteAllText", file.Members);
    }

    /// <summary>
    /// This test assembly holds one of each native call (see <see cref="NativeCallSamples"/>), and each must show.
    /// </summary>
    [Theory]
    [InlineData("P/Invoke into " + NativeCallSamples.DllImportLibrary)]
    [InlineData("P/Invoke into " + NativeCallSamples.LibraryImportLibrary)]
    [InlineData("System.Runtime.InteropServices.NativeLibrary (GetExport, Load)")]
    [InlineData("System.Runtime.InteropServices.Marshal (GetDelegateForFunctionPointer)")]
    [InlineData("System.Reflection.Emit.DynamicMethod (.ctor)")]
    [InlineData("COM import AstralBreach.Architecture.Tests.Compiled.NativeCallSamples+ISampleComObject")]
    [InlineData(PureLayerRules.UnsafeCode)]
    public void EachKindOfNativeCallShows(string call) =>
        Assert.Contains(call, PureLayerRules.NativeCalls(CompiledAssembly.Of(typeof(NativeCallSamples).Assembly)));

    /// <summary>
    /// The mark of unsafe code also shows when the assembly defines the mark's attribute itself, as a pure layer
    /// could to hide the runtime's.
    /// </summary>
    [Fact]
    public void UnsafeCodeMarkedWithTheAssemblysOwnAttributeShows()
    {
        using MemoryStream image = SelfMarkedAssembly.Image();

        Assert.Contains(PureLayerRules.UnsafeCode, PureLayerRules.NativeCalls(CompiledAssembly.Read(image)));
    }

    /// <summary>
    /// A namespace inside a forbidden one is forbidden too: <c>System.Net.Http</c> is the network. So is each type
    /// that takes a path outside those namespaces.
    /// </summary>
    [Theory]
    [InlineData("Godot", "Node")]
    [InlineData("System.IO", "File")]
    [InlineData("System.IO.Compression", "ZipArchive")]
    [InlineData("System.Net", "Dns")]
    [InlineData("System.Net.Http", "HttpClient")]
    [InlineData("System.Runtime", "ProfileOptimization")]
    [InlineData("System.Resources", "ResourceManager")]
    public void AForbiddenTypeShows(string typeNamespace, string name) =>
        Assert.Single(PureLayerRules.ForbiddenTypes(AssemblyReferencing(typeNamespace, name)));

    /// <summary>
    /// A namespace that only starts with the same letters is a different one, and a path-taking type forbids only
    /// itself, not its namespace.
    /// </summary>
    [Theory]
    [InlineData("GodotTools", "Builder")]
    [InlineData("System.IOExtras", "Reader")]
    [InlineData("System.Networking", "Client")]
    [InlineData("System", "IO")]
    [InlineData("System.Runtime", "GCSettings")]
    [InlineData("System.Resources", "MissingManifestResourceException")]
    public void ATypeThatOnlyLooksForbiddenPasses(string typeNamespace, string name) =>
        Assert.Empty(PureLayerRules.ForbiddenTypes(AssemblyReferencing(typeNamespace, name)));

    private static CompiledAssembly AssemblyReferencing(string typeNamespace, string name) =>
        new("Sample", ["System.Runtime"], [new ReferencedType("System.Runtime", typeNamespace, name, [])], [], [], AllowsUnsafeCode: false);

    private static CompiledAssembly AssemblyReferencingAssemblies(ImmutableArray<string> assemblies) =>
        new("Sample", assemblies, [], [], [], AllowsUnsafeCode: false);
}
