namespace AstralBreach.BalanceRunner.Arguments;

/// <summary>
/// The flags as far as the command line has been read. It exists to keep the order in which errors are reported: the
/// trial count and the depth are checked as each is read, so they fail before the suite, the mode and the act, which
/// stay text until the whole line has been read and are then checked in that order.
/// </summary>
internal sealed record RawOptions(string Suite, int Trials, string Mode, string Act, int Depth)
{
    /// <summary>What a flag left out of the command line is.</summary>
    public static readonly RawOptions Defaults = new(Suite: "encounters", Trials: 20, Mode: "tactical", Act: "all", Depth: 0);
}
