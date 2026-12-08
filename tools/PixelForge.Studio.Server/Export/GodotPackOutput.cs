namespace PixelForge.Studio.Server.Export;

/// <summary>Describes one PNG artifact extracted from a <c>GodotUnitPack</c> rendered by the UnitForge harness.</summary>
public sealed record GodotPackOutput(
    string CanvasProperty,
    string ManifestKey,
    string FileSuffix);
