using System.Collections.Immutable;
using System.Security.Cryptography;
using System.Text;
using PixelForge.Studio.Server.Assets;
using PixelForge.Studio.Server.Web;

namespace PixelForge.Studio.Server.Export;

/// <summary>
/// Computes deterministic SHA-256 bake fingerprints for UnitForge Godot exports and verifies whether an existing
/// manifest entry and its on-disk PNG outputs can be safely reused without re-rendering.
/// </summary>
public static class UnitBakeHasher
{
    /// <summary>Version tag bumped whenever the exported PNG schema or encoding changes.</summary>
    public const string BakeFormatVersion = "godot-pack-v1";

    /// <summary>The engine and art assemblies the harness renders with; <c>Harness.dll</c> alone holds neither.</summary>
    private static readonly ImmutableArray<string> RequiredSiblingAssemblies = ["PixelForge.dll", "AstralBreach.Art.dll"];

    /// <summary>
    /// Computes a SHA-256 fingerprint of every input a bake reads besides one unit's spec and overrides: each assembly
    /// beside <c>Harness.dll</c> (which carries the unit designs and the game's art recipes), the rig, and the unit list.
    /// </summary>
    /// <exception cref="FileNotFoundException">An input the bake needs is missing, so no fingerprint can vouch for it.</exception>
    public static string ComputeInputsFingerprint(StudioPaths paths)
    {
        ArgumentNullException.ThrowIfNull(paths);
        string harnessDir = Path.GetDirectoryName(paths.HarnessDllPath)
            ?? throw new DirectoryNotFoundException($"Invalid harness path '{paths.HarnessDllPath}'.");
        string[] required = [paths.HarnessDllPath, .. RequiredSiblingAssemblies.Select(name => Path.Combine(harnessDir, name))];
        foreach (string path in required.Append(paths.RigPath).Append(paths.UnitsTxtPath))
        {
            if (!File.Exists(path))
            {
                throw new FileNotFoundException($"The bake reads '{path}', which is missing.", path);
            }
        }

        using IncrementalHash hasher = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        foreach (string assembly in Directory.GetFiles(harnessDir, "*.dll").Order(StringComparer.Ordinal))
        {
            AppendUtf8(hasher, Path.GetFileName(assembly));
            AppendFileBytes(hasher, assembly);
        }

        AppendUtf8(hasher, "rig");
        AppendFileBytes(hasher, paths.RigPath);
        AppendUtf8(hasher, "units");
        AppendFileBytes(hasher, paths.UnitsTxtPath);
        return Convert.ToHexStringLower(hasher.GetHashAndReset());
    }

    /// <summary>
    /// Computes the deterministic SHA-256 content hash for one unit's bake inputs; <paramref name="overrideFilePath"/> is
    /// null for a unit with no saved override.
    /// </summary>
    /// <exception cref="FileNotFoundException">An override path is given and its file is missing.</exception>
    public static string ComputeUnitHash(
        string harnessFingerprint,
        string unitId,
        string spec,
        string? overrideFilePath)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(harnessFingerprint);
        ArgumentException.ThrowIfNullOrWhiteSpace(unitId);
        ArgumentNullException.ThrowIfNull(spec);

        using IncrementalHash hasher = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        AppendUtf8(hasher, BakeFormatVersion);
        AppendUtf8(hasher, harnessFingerprint);
        AppendUtf8(hasher, unitId);
        AppendUtf8(hasher, spec);

        if (overrideFilePath is null)
        {
            AppendUtf8(hasher, "override:none");
        }
        else
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(overrideFilePath);
            AppendUtf8(hasher, "override:present");
            AppendFileBytes(hasher, overrideFilePath);
        }

        return Convert.ToHexStringLower(hasher.GetHashAndReset());
    }

    /// <summary>
    /// Returns true when <paramref name="existing"/> matches <paramref name="expectedHash"/>, carries the exact same
    /// unit metadata, and every output PNG exists on disk under its exact case-sensitive filename.
    /// </summary>
    public static bool CanReuseCachedUnit(
        SpriteManifestUnit? existing,
        AssetSummary unit,
        string expectedHash,
        bool hasOverride,
        IReadOnlySet<string> existingFileNames)
    {
        ArgumentNullException.ThrowIfNull(unit);
        ArgumentException.ThrowIfNullOrWhiteSpace(expectedHash);
        ArgumentNullException.ThrowIfNull(existingFileNames);

        if (existing is null
            || !string.Equals(existing.ContentHash, expectedHash, StringComparison.Ordinal)
            || !string.Equals(existing.UnitId, unit.UnitId, StringComparison.Ordinal)
            || !string.Equals(existing.Spec, unit.Spec, StringComparison.Ordinal)
            || existing.HasOverride != hasOverride)
        {
            return false;
        }

        foreach (GodotPackOutput output in GodotPackLayout.Outputs)
        {
            if (!existing.Files.ContainsKey(output.ManifestKey))
            {
                return false;
            }

            if (!existingFileNames.Contains(GodotPackLayout.FileNameFor(unit.UnitId, output)))
            {
                return false;
            }
        }

        return true;
    }

    private static void AppendUtf8(IncrementalHash hasher, string value)
    {
        byte[] bytes = Encoding.UTF8.GetBytes(value);
        hasher.AppendData(bytes);
        hasher.AppendData([(byte)0]);
    }

    private static void AppendFileBytes(IncrementalHash hasher, string filePath)
    {
        byte[] bytes = File.ReadAllBytes(filePath);
        hasher.AppendData(bytes);
        hasher.AppendData([(byte)0]);
    }
}
