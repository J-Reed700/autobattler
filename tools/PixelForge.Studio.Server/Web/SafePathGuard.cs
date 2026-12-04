using System.Text.RegularExpressions;

namespace PixelForge.Studio.Server.Web;

/// <summary>Validates identifiers and path containment to prevent directory traversal.</summary>
public static partial class SafePathGuard
{
    private static readonly Regex SafeIdPattern = SafeIdRegex();

    /// <summary>Validates that <paramref name="id"/> matches <c>^[A-Za-z0-9_-]+$</c> and returns it trimmed.</summary>
    public static string ValidateId(string? id, string paramName)
    {
        if (string.IsNullOrWhiteSpace(id))
        {
            throw new ArgumentException($"{paramName} is required.", paramName);
        }

        string trimmed = id.Trim();
        if (!SafeIdPattern.IsMatch(trimmed))
        {
            throw new ArgumentException($"Invalid {paramName} '{id}'. Only letters, digits, '_' and '-' are allowed.", paramName);
        }

        return trimmed;
    }

    /// <summary>Returns whether <paramref name="id"/> matches <c>^[A-Za-z0-9_-]+$</c>.</summary>
    public static bool IsSafeId(string? id) =>
        !string.IsNullOrWhiteSpace(id) && SafeIdPattern.IsMatch(id.Trim());

    /// <summary>Normalizes and validates <paramref name="assetKind"/> against supported Studio asset kinds.</summary>
    public static string NormalizeAssetKind(string? assetKind)
    {
        if (string.IsNullOrWhiteSpace(assetKind))
        {
            return "unitforge";
        }

        string normalized = assetKind.Trim().ToLowerInvariant();
        return normalized switch
        {
            "unitforge" or "emblem" or "card" or "backdrop" => normalized,
            _ => throw new ArgumentException($"Unsupported assetKind '{assetKind}'.", nameof(assetKind)),
        };
    }

    /// <summary>Normalizes and validates a <c>.pfo.json</c> tier key without collapsing SDF tiers.</summary>
    public static string NormalizeTierKey(string? tier)
    {
        if (string.IsNullOrWhiteSpace(tier))
        {
            return "standard";
        }

        string normalized = tier.Trim().ToLowerInvariant();
        return normalized switch
        {
            "standard" or "elite" or "champion" or "sky" or "far" or "near" or "default" or "strip" => normalized,
            "board" or "board_96" => "board_96",
            _ => throw new ArgumentException($"Unsupported tier '{tier}'.", nameof(tier)),
        };
    }

    /// <summary>Resolves <paramref name="rawPath"/> and ensures it is contained within one of <paramref name="allowedRoots"/>.</summary>
    public static string ResolveContainedDirectory(
        string? rawPath,
        string defaultDir,
        string repoRoot,
        IReadOnlyList<string> allowedRoots,
        string paramName)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(defaultDir);
        ArgumentException.ThrowIfNullOrWhiteSpace(repoRoot);
        ArgumentNullException.ThrowIfNull(allowedRoots);

        if (string.IsNullOrWhiteSpace(rawPath))
        {
            return Path.GetFullPath(defaultDir);
        }

        string candidate = Path.IsPathRooted(rawPath)
            ? Path.GetFullPath(rawPath)
            : Path.GetFullPath(Path.Combine(repoRoot, rawPath));

        foreach (string root in allowedRoots)
        {
            if (IsContainedInRoot(candidate, root))
            {
                return candidate;
            }
        }

        throw new ArgumentException($"Path '{rawPath}' escapes allowlisted repository directories.", paramName);
    }

    /// <summary>Returns whether <paramref name="candidatePath"/> is equal to or inside <paramref name="rootDir"/>.</summary>
    public static bool IsContainedInRoot(string candidatePath, string rootDir)
    {
        string fullCandidate = Path.GetFullPath(candidatePath).TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
        string fullRoot = Path.GetFullPath(rootDir).TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
        if (string.Equals(fullCandidate, fullRoot, StringComparison.Ordinal))
        {
            return true;
        }

        string rootPrefix = fullRoot + Path.DirectorySeparatorChar;
        return fullCandidate.StartsWith(rootPrefix, StringComparison.Ordinal);
    }

    [GeneratedRegex("^[A-Za-z0-9_-]+$")]
    private static partial Regex SafeIdRegex();
}
