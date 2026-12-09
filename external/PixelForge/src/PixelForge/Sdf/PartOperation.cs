namespace PixelForge.Sdf;

public enum PartOperation
{
    /// <summary>Adds the shape to everything before it.</summary>
    Union = 0,

    /// <summary>Carves the shape out of everything before it.</summary>
    Subtract,

    /// <summary>Keeps only the volume inside both everything before it and this shape.</summary>
    Intersect,
}
