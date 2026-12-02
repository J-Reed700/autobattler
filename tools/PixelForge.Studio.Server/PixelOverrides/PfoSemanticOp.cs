namespace PixelForge.Studio.Server.PixelOverrides;

/// <summary>One pixel operation inside a <see cref="PfoSemanticLayer"/>.</summary>
public sealed class PfoSemanticOp
{
    /// <summary>Native pixel X coordinate.</summary>
    public int X { get; init; }

    /// <summary>Native pixel Y coordinate.</summary>
    public int Y { get; init; }

    /// <summary>Operation kind (<c>set</c>, <c>delta</c>, or <c>erase</c>).</summary>
    public string Op { get; init; } = "set";

    /// <summary><c>ToneKind</c> name when <see cref="Op"/> is <c>set</c>.</summary>
    public string? Kind { get; init; }

    /// <summary><c>MaterialSlot</c> name when <see cref="Op"/> is <c>set</c>.</summary>
    public string? Material { get; init; }

    /// <summary>Ramp tone index when <see cref="Op"/> is <c>set</c>.</summary>
    public int? Tone { get; init; }

    /// <summary>Signed tone shift when <see cref="Op"/> is <c>delta</c>.</summary>
    public int? ToneDelta { get; init; }
}
