using PixelForge.Passes;

/// <summary>
/// A tier's pixel overrides together with the canvas they were painted on. Painted pixels are coordinates on that canvas, so
/// they apply only to a render of the same size, and a render of another size is refused rather than painted shifted.
/// </summary>
public sealed record PaintedOverrides(int CanvasWidth, int CanvasHeight, PixelOverrideSet Set)
{
    /// <summary>
    /// The one place an override set meets a render: the set, for <paramref name="unitId"/>'s <paramref name="render"/> of
    /// <paramref name="width"/> by <paramref name="height"/>, or an exception naming the unit, the render and both sizes when
    /// the set was painted on another canvas.
    /// </summary>
    public PixelOverrideSet ForRender(string unitId, string render, int width, int height)
    {
        if (CanvasWidth != width || CanvasHeight != height)
        {
            throw new InvalidDataException(
                $"The overrides of {unitId}'s {render} were painted on a {CanvasWidth}x{CanvasHeight} canvas, but the render is {width}x{height}.");
        }

        return Set;
    }
}
