using System.Collections.Frozen;
using System.Xml.Linq;
using AstralBreach.TestSupport;

namespace AstralBreach.Architecture.Tests;

/// <summary>
/// The Audio project file, kept to what synthesis on the BCL needs. <see cref="PureLayerAssemblyTests"/> decides what
/// the built assembly may use; this answers how it is built, which the assembly does not show: with the plain SDK
/// rather than Godot's, for the plain runtime rather than a platform's, and with no package, project or framework
/// reference and no import in its own project file. It reads the XML of
/// <c>src/AstralBreach.Audio/AstralBreach.Audio.csproj</c> alone, not the root build files that also apply to it.
/// </summary>
public sealed class AudioProjectFileTests
{
    private const string AudioProject = "src/AstralBreach.Audio/AstralBreach.Audio.csproj";
    private const string PlainSdk = "Microsoft.NET.Sdk";

    // A platform target (net11.0-macos, net11.0-windows) would bring that platform's SDK in.
    private const string PlainTargetFramework = "net11.0";

    /// <summary>
    /// Every element the Audio project file may contain. Any other, such as a package, project or framework
    /// reference, an import or a property that changes what the build pulls in, fails.
    /// </summary>
    private static readonly FrozenSet<string> AudioProjectElements = new[]
    {
        "Project", "PropertyGroup", "TargetFramework", "ImplicitUsings", "Nullable", "ItemGroup", "Using",
    }.ToFrozenSet(StringComparer.Ordinal);

    [Fact]
    public void AudioProjectHoldsOnlyAllowlistedElements()
    {
        XElement project = LoadAudioProject();

        string[] unexpected =
        [
            .. project.DescendantsAndSelf()
                .Select(element => element.Name.LocalName)
                .Where(name => !AudioProjectElements.Contains(name))
                .Distinct(StringComparer.Ordinal),
        ];

        Assert.True(unexpected.Length == 0, $"{AudioProject} may not contain: {string.Join(", ", unexpected)}");
        Assert.Equal(PlainSdk, (string?)project.Attribute("Sdk"));
    }

    [Fact]
    public void AudioProjectTargetsThePlainRuntime()
    {
        XElement project = LoadAudioProject();

        Assert.Equal([PlainTargetFramework], project.Descendants("TargetFramework").Select(element => element.Value.Trim()));
    }

    private static XElement LoadAudioProject() =>
        XDocument.Load(Path.Combine(RepositoryRoot.Find(), AudioProject)).Root
            ?? throw new InvalidOperationException($"{AudioProject} has no root element.");
}
