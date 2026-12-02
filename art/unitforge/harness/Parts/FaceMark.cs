using System.Numerics;
using PixelForge.Sdf;

/// <summary>
/// One hand-drawn feature of a face set: where it sits in the head's bind space, the way it faces, and its stamps up close,
/// turned away, at board size and close up (see <see cref="Feature"/>). A paired mark is drawn on the left and mirrored
/// onto the right. A whole face is one mark: a <see cref="Stamp.Mirrored"/> stamp anchored between the eyes, with the
/// head's <paramref name="Skin"/> so it shades only the skin and smooths the creases there, the head's
/// <paramref name="Hair"/> so a moustache or a mouth may cover the beard, reaching back to the edges of its cheeks.
/// </summary>
public sealed record FaceMark(Vector3 At, Vector3 Normal, Stamp Near, Stamp? Far = null, Stamp? Small = null, bool Paired = false, Stamp? Close = null, MaterialSlot? Skin = null, float Reach = 0.035f, MaterialSlot? Hair = null)
{
    /// <summary>The pixels this mark draws.</summary>
    public Feature Draw => new(Near, Far ?? Near, Small, Close, Skin, Reach, Hair);
}
