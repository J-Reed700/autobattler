using System.Globalization;

namespace AstralBreach.Client.Scenes.UI.ActTransition;

/// <summary>An act's number as the act transition's chapter header prints it.</summary>
internal static class RomanActNumber
{
    /// <summary>The act's number in Roman numerals up to V, and in digits past it.</summary>
    public static string For(int actNumber) => actNumber switch
    {
        1 => "I",
        2 => "II",
        3 => "III",
        4 => "IV",
        5 => "V",
        _ => actNumber.ToString(CultureInfo.InvariantCulture)
    };
}
