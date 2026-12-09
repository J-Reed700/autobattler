using PixelForge.Imaging;

namespace PixelForge.Scenery;

/// <summary>
/// A backdrop as three same-sized depth layers, back to front: the opaque sky with its celestial body, the
/// hazed far skyline, and the foreground. The client slides them at different rates for parallax.
/// </summary>
public sealed record PixelBackdrop(PixelCanvas Sky, PixelCanvas Far, PixelCanvas Near)
{
    /// <summary>The three layers composited into one opaque image.</summary>
    public PixelCanvas Flatten()
    {
        var flat = new PixelCanvas(Sky.Width, Sky.Height);
        flat.Blit(Sky, 0, 0);
        flat.Blit(Far, 0, 0);
        flat.Blit(Near, 0, 0);
        return flat;
    }
}
