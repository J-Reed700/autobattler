using System.Globalization;

namespace AstralBreach.Client.Presentation;

/// <summary>An amount of Salvage as the run's screens print it: the number, then the Salvage glyph.</summary>
public static class SalvageAmountText
{
    /// <summary>The amount, e.g. "80 ◈".</summary>
    public static string For(int salvage) => string.Create(CultureInfo.InvariantCulture, $"{salvage} ◈");

    /// <summary>A change of Salvage, signed, e.g. "+12 ◈" or "-50 ◈".</summary>
    public static string Delta(int delta) => string.Create(CultureInfo.InvariantCulture, $"{(delta > 0 ? "+" : string.Empty)}{delta} ◈");
}
