using System.Diagnostics;
using PixelForge.Studio.Server.Web;

namespace PixelForge.Studio.Server.Tests.Hosting;

/// <summary>
/// Ensures a runnable <c>Harness.dll</c> exists for real-repo Studio endpoint tests, building <c>Harness.csproj</c>
/// into an isolated temporary output directory when the repository checkout has no prebuilt harness.
/// </summary>
internal sealed class BuiltHarnessFixture : IDisposable
{
    private const string SdkDotnetPath = "/usr/local/share/dotnet/dotnet";

    private readonly string? _tempDir;

    private BuiltHarnessFixture(string harnessDllPath, string? tempDir)
    {
        HarnessDllPath = harnessDllPath;
        _tempDir = tempDir;
    }

    /// <summary>Absolute path to the built <c>Harness.dll</c>.</summary>
    public string HarnessDllPath { get; }

    /// <summary>Returns the existing harness path or builds <c>Harness.csproj</c> into a temporary directory.</summary>
    public static BuiltHarnessFixture EnsureBuilt(StudioPaths paths)
    {
        ArgumentNullException.ThrowIfNull(paths);
        if (File.Exists(paths.HarnessDllPath))
        {
            return new BuiltHarnessFixture(paths.HarnessDllPath, tempDir: null);
        }

        string tempDir = Path.Combine(Path.GetTempPath(), $"pfs_harness_{Guid.NewGuid():N}");
        string outDir = Path.Combine(tempDir, "out");
        string objDir = Path.Combine(tempDir, "obj") + Path.DirectorySeparatorChar;
        Directory.CreateDirectory(outDir);
        Directory.CreateDirectory(objDir);

        BuildHarness(Path.Combine(paths.HarnessDir, "Harness.csproj"), outDir, objDir);
        return new BuiltHarnessFixture(Path.Combine(outDir, "Harness.dll"), tempDir);
    }

    /// <inheritdoc />
    public void Dispose()
    {
        if (_tempDir is not null && Directory.Exists(_tempDir))
        {
            Directory.Delete(_tempDir, recursive: true);
        }
    }

    private static void BuildHarness(string projectPath, string outDir, string objDir)
    {
        string dotnetExe = File.Exists(SdkDotnetPath) ? SdkDotnetPath : "dotnet";
        string artBinDir = AppContext.BaseDirectory.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
        var psi = new ProcessStartInfo(dotnetExe) { RedirectStandardOutput = true, RedirectStandardError = true, UseShellExecute = false };
        AddBuildArguments(psi, projectPath, artBinDir, outDir, objDir);

        using Process proc = Process.Start(psi) ?? throw new InvalidOperationException("Failed to start dotnet build for Harness.csproj.");
        string stdout = proc.StandardOutput.ReadToEnd();
        string stderr = proc.StandardError.ReadToEnd();
        proc.WaitForExit();
        if (proc.ExitCode != 0)
        {
            throw new InvalidOperationException($"Harness.csproj build failed (exit {proc.ExitCode}):\n{stdout}\n{stderr}");
        }
    }

    private static void AddBuildArguments(ProcessStartInfo psi, string projectPath, string artBinDir, string outDir, string objDir)
    {
        foreach (string arg in new[]
        {
            "build", projectPath, "-c", "Debug", "-v", "q", "-nologo", "-m:2",
            $"-p:ArtBinDir={artBinDir}", $"-p:BaseIntermediateOutputPath={objDir}", "-o", outDir,
        })
        {
            psi.ArgumentList.Add(arg);
        }
    }
}
