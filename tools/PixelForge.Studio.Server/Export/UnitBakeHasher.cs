using System.Security.Cryptography;
using System.Text;
using PixelForge.Studio.Server.Assets;

namespace PixelForge.Studio.Server.Export;

/// <summary>
/// Computes deterministic SHA-256 bake fingerprints for UnitForge Godot exports and verifies whether an existing
/// manifest entry and its on-disk PNG outputs can be safely reused without re-rendering.
/// </summary>
public static class UnitBakeHasher
{
    /// <summary>Version tag bumped whenever the exported PNG schema or encoding changes.</summary>
    public const string BakeFormatVersion = "godot-pack-v1";

    /// <summary>Computes a combined SHA-256 fingerprint of <paramref name="harnessDllPath"/> and its sibling <c>PixelForge.dll</c>.</summary>
    public static string ComputeHarnessFingerprint(string harnessDllPath)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(harnessDllPath);
        using IncrementalHash hasher = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        AppendFileBytes(hasher, harnessDllPath);

        string? harnessDir = Path.GetDirectoryName(harnessDllPath);
        if (!string.IsNullOrEmpty(harnessDir))
        {
            string pixelForgeDll = Path.Combine(harnessDir, "PixelForge.dll");
            if (File.Exists(pixelForgeDll))
            {
                AppendFileBytes(hasher, pixelForgeDll);
            }
        }

        return Convert.ToHexStringLower(hasher.GetHashAndReset());
    }

    /// <summary>Computes the deterministic SHA-256 content hash for one unit's bake inputs.</summary>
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

        if (!string.IsNullOrWhiteSpace(overrideFilePath) && File.Exists(overrideFilePath))
        {
            AppendUtf8(hasher, "override:present");
            AppendFileBytes(hasher, overrideFilePath);
        }
        else
        {
            AppendUtf8(hasher, "override:none");
        }

        return Convert.ToHexStringLower(hasher.GetHashAndReset());
    }

    /// <summary>
    /// Returns true when <paramref name="existing"/> matches <paramref name="expectedHash"/>, carries the exact same
    /// unit metadata, and every required output PNG exists on disk under its exact case-sensitive filename.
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
