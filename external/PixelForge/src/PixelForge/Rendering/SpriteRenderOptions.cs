using System.Collections.Immutable;
using PixelForge.Passes;

namespace PixelForge.Rendering;

/// <summary>Optional raymarching quality overrides and bone-anchored pixel stamps for <see cref="SpriteRenderer"/>.</summary>
public sealed record SpriteRenderOptions(
    MarchSettings? March = null,
    ImmutableArray<PixelStamp> Stamps = default);
