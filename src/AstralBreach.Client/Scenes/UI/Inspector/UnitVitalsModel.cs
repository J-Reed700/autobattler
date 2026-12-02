namespace AstralBreach.Client.Scenes.UI.Inspector;

/// <summary>A unit's vital bars.</summary>
/// <param name="Hp">The HP bar.</param>
/// <param name="Shield">The shield bar; null for a unit with no shield.</param>
/// <param name="Mana">The mana bar; null for a unit with no mana to fill, which shows a passive line in its place.</param>
internal sealed record UnitVitalsModel(VitalBarModel Hp, VitalBarModel? Shield, VitalBarModel? Mana);
