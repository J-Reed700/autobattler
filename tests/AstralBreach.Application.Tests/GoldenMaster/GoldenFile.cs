using System.Globalization;
using System.Text;

namespace AstralBreach.Application.Tests.GoldenMaster;

/// <summary>
/// Compares generated text with a checked-in golden file. On a mismatch the generated text is written next
/// to the golden file as <c>*.actual.txt</c> (git-ignored) so the two can be diffed; setting
/// <c>ASTRAL_UPDATE_GOLDEN=1</c> rewrites the golden file instead.
/// </summary>
internal static class GoldenFile
{
    private const string UpdateVariable = "ASTRAL_UPDATE_GOLDEN";
    private const string GoldenFolder = "Golden";
    private const string TestProjectFolder = "AstralBreach.Application.Tests";
    private const int DifferencesToShow = 5;

    public static void AssertMatches(string name, IReadOnlyList<string> lines)
    {
        ArgumentNullException.ThrowIfNull(lines);
        string actual = string.Join('\n', lines) + "\n";
        string sourcePath = SourcePath(name, ".golden.txt");
        string actualPath = SourcePath(name, ".actual.txt");

        if (Environment.GetEnvironmentVariable(UpdateVariable) == "1")
        {
            File.WriteAllText(sourcePath, actual);
            File.Delete(actualPath);
            return;
        }

        // Read the checked-in file itself, not a build-output copy, so a run straight after regenerating (or
        // with --no-build) never compares against a stale copy.
        if (!File.Exists(sourcePath))
        {
            File.WriteAllText(actualPath, actual);
            Assert.Fail($"No golden file '{name}.golden.txt'. Review {actualPath}, then run with {UpdateVariable}=1 to create it.");
        }

        string expected = File.ReadAllText(sourcePath).ReplaceLineEndings("\n");
        if (expected == actual)
        {
            File.Delete(actualPath);
            return;
        }

        File.WriteAllText(actualPath, actual);
        Assert.Fail(DescribeMismatch(name, expected, actual, actualPath));
    }

    private static string DescribeMismatch(string name, string expected, string actual, string actualPath)
    {
        // Both texts end with a newline; trimming it keeps the reported counts equal to the file's line count.
        string[] expectedLines = expected.TrimEnd('\n').Split('\n');
        string[] actualLines = actual.TrimEnd('\n').Split('\n');
        var report = new StringBuilder();
        report.Append(CultureInfo.InvariantCulture,
            $"Golden master '{name}' changed ({expectedLines.Length} expected lines, {actualLines.Length} actual).\n");

        int shown = 0;
        int lineCount = Math.Max(expectedLines.Length, actualLines.Length);
        for (int i = 0; i < lineCount && shown < DifferencesToShow; i++)
        {
            string expectedLine = i < expectedLines.Length ? expectedLines[i] : "<missing>";
            string actualLine = i < actualLines.Length ? actualLines[i] : "<missing>";
            if (expectedLine != actualLine)
            {
                report.Append(CultureInfo.InvariantCulture, $"line {i + 1}:\n  expected: {expectedLine}\n  actual:   {actualLine}\n");
                shown++;
            }
        }

        report.Append(CultureInfo.InvariantCulture,
            $"Full output: {actualPath}\nIf the change is intended, rerun with {UpdateVariable}=1 and commit the golden file.");
        return report.ToString();
    }

    private static string SourcePath(string name, string extension)
    {
        string dataDirectory = TestHelpers.ResolveDataDirectory();
        DirectoryInfo repositoryRoot = Directory.GetParent(dataDirectory)
            ?? throw new DirectoryNotFoundException($"Content directory '{dataDirectory}' has no parent repository folder.");
        return Path.Combine(repositoryRoot.FullName, "tests", TestProjectFolder, GoldenFolder, name + extension);
    }
}
