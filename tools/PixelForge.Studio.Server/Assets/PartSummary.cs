namespace PixelForge.Studio.Server.Assets;

/// <summary>Catalog entry describing a reusable UnitForge <c>IPart</c> kit component.</summary>
public sealed class PartSummary
{
    /// <summary>C# type name of the part (for example <c>PlatePauldrons</c>).</summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>Source file name under <c>art/unitforge/harness/Parts/</c>.</summary>
    public string FileName { get; init; } = string.Empty;

    /// <summary>Extracted XML <c>&lt;summary&gt;</c> documentation.</summary>
    public string Summary { get; init; } = string.Empty;

    /// <summary>Public configurable property signatures or defaults.</summary>
    public IReadOnlyList<string> Properties { get; init; } = [];

    /// <summary>Unit IDs that instantiate this part across <c>Designs*.cs</c>.</summary>
    public IReadOnlyList<string> UsedByUnits { get; init; } = [];

    /// <summary>Ready-to-paste C# snippet for attaching this part.</summary>
    public string Snippet { get; init; } = string.Empty;
}
