using System.Collections.Immutable;

namespace PixelForge.Passes;

/// <summary>An ordered list of palette-space pixel edits executed at <see cref="Stage"/>.</summary>
public sealed record SemanticOverrideLayer(
    string Id,
    string Name,
    OverrideStage Stage,
    bool Visible,
    bool Locked,
    ImmutableArray<SemanticOverrideOp> Ops);
