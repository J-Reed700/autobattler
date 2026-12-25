using System.Collections.Immutable;
using PixelForge.Passes;
using PixelForge.Rendering;

namespace PixelForge.Composition;

/// <summary>Optional raymarching quality overrides and bone-anchored pixel stamps for <see cref="SpriteRenderer"/>.</summary>
public sealed record SpriteRenderOptions(
    MarchSettings? March = null,
    ImmutableArray<PixelStamp> Stamps = default);
