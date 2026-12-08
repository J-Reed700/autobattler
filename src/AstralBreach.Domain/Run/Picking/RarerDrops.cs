namespace AstralBreach.Domain.Run.Picking;

/// <summary>Single owner of when the run's drops start leaning rarer: relics, items and hero trophies all ask it.</summary>
internal static class RarerDrops
{
    private const int FromAct = 2;

    /// <summary>Whether drops in <paramref name="actNumber"/> lean rarer, whatever dropped them.</summary>
    public static bool LeanIn(int actNumber) => actNumber >= FromAct;
}
