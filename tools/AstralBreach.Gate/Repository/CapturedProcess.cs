using System.Diagnostics;

namespace AstralBreach.Gate.Repository;

/// <summary>
/// Runs a short command to completion and hands back what it printed: git queries and tool version probes. A command
/// that exits non-zero throws with its error output, so a failed query never reads as an empty answer.
/// </summary>
internal static class CapturedProcess
{
    public static string Run(string fileName, string workingDirectory, IEnumerable<string> arguments) =>
        Start(fileName, workingDirectory, arguments, standardInput: "");

    public static string RunWithInput(string fileName, string workingDirectory, string standardInput, IEnumerable<string> arguments) =>
        Start(fileName, workingDirectory, arguments, standardInput);

    private static string Start(string fileName, string workingDirectory, IEnumerable<string> arguments, string standardInput)
    {
        var start = new ProcessStartInfo(fileName)
        {
            WorkingDirectory = workingDirectory,
            RedirectStandardInput = true,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
        };
        foreach (string argument in arguments)
        {
            start.ArgumentList.Add(argument);
        }

        using Process process = Process.Start(start)
            ?? throw new GateException($"Could not start {fileName}.");
        Task<string> output = process.StandardOutput.ReadToEndAsync();
        Task<string> errors = process.StandardError.ReadToEndAsync();
        process.StandardInput.Write(standardInput);
        process.StandardInput.Close();
        process.WaitForExit();
        string printed = output.GetAwaiter().GetResult();
        string complaint = errors.GetAwaiter().GetResult();
        return process.ExitCode == 0
            ? printed
            : throw new GateException(
                $"{fileName} {string.Join(' ', start.ArgumentList)} failed with exit code {process.ExitCode} in {workingDirectory}: {complaint.Trim()}");
    }
}
