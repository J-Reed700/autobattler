namespace AstralBreach.Client.Scenes.UI.MapNavigation;

/// <summary>The commander's hull readout.</summary>
/// <param name="Text">The hull out of its max, e.g. "62/88".</param>
/// <param name="CurrentHp">The commander's hull, which picks the readout's color.</param>
/// <param name="MaxHp">The commander's max hull, which picks the readout's color.</param>
internal sealed record HullReadout(string Text, int CurrentHp, int MaxHp);
