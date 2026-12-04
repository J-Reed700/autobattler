using System.Globalization;

namespace AstralBreach.Client.Presentation;

/// <summary>The commander's hull as a readout prints it, with <see cref="HullColor"/> coloring it.</summary>
public static class HullReadoutText
{
    /// <summary>The hull left out of its max, e.g. "62/88".</summary>
    public static string For(int currentHp, int maxHp) => string.Create(CultureInfo.InvariantCulture, $"{currentHp}/{maxHp}");
}
