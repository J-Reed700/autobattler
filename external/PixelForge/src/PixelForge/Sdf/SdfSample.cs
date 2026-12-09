namespace PixelForge.Sdf;

/// <summary>The distance to the nearest surface of a model, its material, its part group id, and its pattern tone bias.</summary>
public readonly record struct SdfSample(float Distance, MaterialSlot Material, int GroupId = 0, int ToneBias = 0);
