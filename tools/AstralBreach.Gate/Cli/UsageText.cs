namespace AstralBreach.Gate.Cli;

/// <summary>The gate's usage, printed for --help and after a usage error.</summary>
internal static class UsageText
{
    public const string Text = """
        Usage: tools/gate.sh [--full | --list | --explain <path> | ab]

          (none)            Run the checks of docs/ARCHITECTURE.md §4 that the branch's changes (since its merge-base
                            with main, committed or not) can affect and that have not passed on the same inputs.
          --full            Run every check, reading no recorded pass. Once at the branch tip before landing.
          --list            Print every check, what it runs and every input it reads.
          --explain <path>  Print which checks a change to <path> selects, and why.
          ab                Build and run the balance runner at the merge-base and in the working tree, and print every
                            changed row, rating flip and the difficulty spread of both.

        Environment: DOTNET, GODOT (tool paths, set by tools/gate.sh), GATE_JOBS (processes at once across every gate
        run on the machine), GATE_GODOT_JOBS (Godot runs at once among them), and the Godot scripts'
        watchdogs (CLIENT_GOLDENS_STALL_SECONDS, CLIENT_GOLDENS_TIMEOUT_SECONDS, SMOKE_TIMEOUT_SECONDS,
        SFX_GOLDEN_TIMEOUT_SECONDS), which the gate loosens unless set. The gate refuses to run checks while any
        ASTRAL_* variable is set: those switch tests into writing goldens or traces, whose result is no pass.

        Exit code: 0 when every check passed (for ab: the two reports match), 1 when one failed (for ab: they differ),
        2 when the gate could not run.
        """;
}
