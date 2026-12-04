namespace PixelForge.Studio.Server.PixelOverrides;

/// <summary>A named layer of palette-space <c>ToneMap</c> operations.</summary>
public sealed class PfoSemanticLayer
{
    /// <summary>Layer identifier.</summary>
    public string Id { get; init; } = "sem-1";

    /// <summary>Human-readable layer name.</summary>
    public string Name { get; init; } = "Semantic Override";

    /// <summary>Pipeline stage (<c>pre_outline</c> or <c>post_outline</c>).</summary>
    public string Stage { get; init; } = "pre_outline";

    /// <summary>Whether the layer is active during rendering.</summary>
    public bool Visible { get; init; } = true;

    /// <summary>Whether editing is locked in the Studio UI.</summary>
    public bool Locked { get; init; }

    /// <summary>Individual pixel operations in this layer.</summary>
    public List<PfoSemanticOp> Ops { get; init; } = [];
}
