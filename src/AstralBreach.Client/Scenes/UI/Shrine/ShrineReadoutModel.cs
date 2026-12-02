namespace AstralBreach.Client.Scenes.UI.Shrine;

/// <summary>The shrine's telemetry readouts.</summary>
/// <param name="Hull">The hull readout, e.g. "62/88".</param>
/// <param name="CurrentHp">The commander's hull, which picks the readout's color.</param>
/// <param name="MaxHp">The commander's max hull, which picks the readout's color.</param>
/// <param name="Salvage">The Salvage readout, e.g. "80 ◈".</param>
internal sealed record ShrineReadoutModel(string Hull, int CurrentHp, int MaxHp, string Salvage);
