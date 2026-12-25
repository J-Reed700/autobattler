namespace AstralBreach.Application.Snapshots;

/// <summary>Computes a rounded whole-number win percentage for run-record snapshots.</summary>
internal static class WinRate
{
    public static int Percent(int victories, int runs) =>
        runs > 0 ? (int)Math.Round(victories * 100.0 / runs) : 0;
}
