namespace PixelForge.Studio.Server.Web;

/// <summary>Resolves repository-relative paths used by PixelForge Studio Server.</summary>
public sealed class StudioPaths
{
    /// <summary>Initializes paths rooted at the detected repository root.</summary>
    public StudioPaths(string repoRoot, string? harnessDllPathOverride = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(repoRoot);
        RepoRoot = Path.GetFullPath(repoRoot);
        UnitForgeDir = Path.Combine(RepoRoot, "art", "unitforge");
        HarnessDir = Path.Combine(UnitForgeDir, "harness");
        HarnessDllPath = string.IsNullOrWhiteSpace(harnessDllPathOverride)
            ? Path.Combine(HarnessDir, "bin", "Debug", "net11.0", "Harness.dll")
            : Path.GetFullPath(harnessDllPathOverride);
        RigPath = Path.Combine(UnitForgeDir, "assets", "AnimationLibrary_Godot_Standard.glb");
        BuildScriptPath = Path.Combine(UnitForgeDir, "scripts", "build.sh");
        UnitsTxtPath = Path.Combine(UnitForgeDir, "units.txt");
        DataUnitsJsonPath = Path.Combine(RepoRoot, "data", "units.json");
        OverridesDir = Path.Combine(UnitForgeDir, "overrides");
        DataArtOverridesDir = Path.Combine(RepoRoot, "data", "art_overrides");
        DefaultExportsDir = Path.Combine(UnitForgeDir, "exports");
        DefaultGodotUnitsDir = Path.Combine(RepoRoot, "src", "AstralBreach.Client", "Assets", "Units");
        ReviewsInboxDir = Path.Combine(UnitForgeDir, "reviews", "inbox");
        ReviewsOutboxDir = Path.Combine(UnitForgeDir, "reviews", "outbox");
        WebDistDir = Path.Combine(RepoRoot, "tools", "PixelForge.Studio.Web", "dist");
    }

    /// <summary>Absolute path to the repository root.</summary>
    public string RepoRoot { get; }

    /// <summary>Absolute path to <c>art/unitforge</c>.</summary>
    public string UnitForgeDir { get; }

    /// <summary>Absolute path to <c>art/unitforge/harness</c>.</summary>
    public string HarnessDir { get; }

    /// <summary>Absolute path to <c>art/unitforge/harness/bin/Debug/net11.0/Harness.dll</c>.</summary>
    public string HarnessDllPath { get; }

    /// <summary>Absolute path to the skeleton and animation library every unit's mesh is rigged on, <c>art/unitforge/assets</c>.</summary>
    public string RigPath { get; }

    /// <summary>Absolute path to <c>art/unitforge/scripts/build.sh</c>.</summary>
    public string BuildScriptPath { get; }

    /// <summary>Absolute path to <c>art/unitforge/units.txt</c>.</summary>
    public string UnitsTxtPath { get; }

    /// <summary>Absolute path to <c>data/units.json</c>.</summary>
    public string DataUnitsJsonPath { get; }

    /// <summary>Absolute path to <c>art/unitforge/overrides</c>.</summary>
    public string OverridesDir { get; }

    /// <summary>Absolute path to <c>data/art_overrides</c>.</summary>
    public string DataArtOverridesDir { get; }

    /// <summary>Absolute path to <c>art/unitforge/exports</c>.</summary>
    public string DefaultExportsDir { get; }

    /// <summary>Absolute path to <c>src/AstralBreach.Client/Assets/Units</c>.</summary>
    public string DefaultGodotUnitsDir { get; }

    /// <summary>Absolute path to <c>art/unitforge/reviews/inbox</c>.</summary>
    public string ReviewsInboxDir { get; }

    /// <summary>Absolute path to <c>art/unitforge/reviews/outbox</c>.</summary>
    public string ReviewsOutboxDir { get; }

    /// <summary>Absolute path to <c>tools/PixelForge.Studio.Web/dist</c>.</summary>
    public string WebDistDir { get; }

    /// <summary>Finds the repository root containing <c>AstralBreach.slnx</c>.</summary>
    public static string FindRepoRoot(string? startDirectory = null)
    {
        string start = startDirectory ?? Directory.GetCurrentDirectory();
        for (DirectoryInfo? dir = new(start); dir is not null; dir = dir.Parent)
        {
            if (File.Exists(Path.Combine(dir.FullName, "AstralBreach.slnx")))
            {
                return dir.FullName;
            }
        }

        for (DirectoryInfo? dir = new(AppContext.BaseDirectory); dir is not null; dir = dir.Parent)
        {
            if (File.Exists(Path.Combine(dir.FullName, "AstralBreach.slnx")))
            {
                return dir.FullName;
            }
        }

        throw new DirectoryNotFoundException("Could not locate AstralBreach.slnx from current or base directory.");
    }

    /// <summary>Converts an absolute path under <see cref="RepoRoot"/> to a forward-slash repo-relative path.</summary>
    public string ToRepoRelative(string fullPath) =>
        Path.GetRelativePath(RepoRoot, fullPath).Replace('\\', '/');
}
