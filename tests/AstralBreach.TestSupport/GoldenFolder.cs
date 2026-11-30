using System.Globalization;
using System.Text;
using Xunit;

namespace AstralBreach.TestSupport;

/// <summary>
/// A folder of golden files, <c>&lt;name&gt;.golden.txt</c>. Comparing, a mismatch (or a missing golden) writes the
/// generated text next to it as <c>&lt;name&gt;.actual.txt</c> so the two can be diffed, and a match removes a stale
/// one. Updating rewrites the golden instead. <see cref="GoldenFile"/> picks the folder, and the mode from
/// <see cref="UpdateVariable"/> through <see cref="ModeFrom"/>.
/// </summary>
public sealed class GoldenFolder
{
    /// <summary>Set to <c>1</c> to update goldens instead of comparing; the failure messages say so.</summary>
    public const string UpdateVariable = "ASTRAL_UPDATE_GOLDEN";

    private const int DifferencesToShow = 5;

    private readonly string _directory;
    private readonly GoldenMode _mode;

    /// <param name="directory">The folder that holds the goldens.</param>
    /// <param name="mode">Whether to compare with the goldens or rewrite them.</param>
    public GoldenFolder(string directory, GoldenMode mode)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(directory);
        _directory = directory;
        _mode = mode;
    }

    /// <summary>
    /// The mode an update variable's value asks for, <see cref="UpdateVariable"/> or the architecture baseline's.
    /// Only exactly <c>1</c> updates. Anything else, unset included, compares, so a stray value can never make every
    /// check pass by rewriting its expectation.
    /// </summary>
    public static GoldenMode ModeFrom(string? updateVariableValue) =>
        string.Equals(updateVariableValue, "1", StringComparison.Ordinal) ? GoldenMode.Update : GoldenMode.Compare;

    /// <param name="name">The golden's file name without <c>.golden.txt</c>.</param>
    /// <param name="lines">The generated text, one entry per line.</param>
    public void AssertMatches(string name, IReadOnlyList<string> lines)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentNullException.ThrowIfNull(lines);
        string actual = string.Join('\n', lines) + "\n";
        string goldenPath = Path.Combine(_directory, name + ".golden.txt");
        string actualPath = Path.Combine(_directory, name + ".actual.txt");

        if (_mode == GoldenMode.Update)
        {
            File.WriteAllText(goldenPath, actual);
            File.Delete(actualPath);
            return;
        }

        if (!File.Exists(goldenPath))
        {
            File.WriteAllText(actualPath, actual);
            Assert.Fail($"No golden file '{name}.golden.txt'. Review {actualPath}, then run with {UpdateVariable}=1 to create it.");
        }

        string expected = File.ReadAllText(goldenPath).ReplaceLineEndings("\n");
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
}
