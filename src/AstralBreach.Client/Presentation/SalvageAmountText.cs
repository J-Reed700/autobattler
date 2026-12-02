using System.Globalization;

namespace AstralBreach.Client.Presentation;

/// <summary>An amount of Salvage as the run's screens print it: the number, then the Salvage glyph.</summary>
public static class SalvageAmountText
{
    /// <summary>The amount, e.g. "80 ◈".</summary>
    public static string For(int salvage) => string.Create(CultureInfo.InvariantCulture, $"{salvage} ◈");
}
