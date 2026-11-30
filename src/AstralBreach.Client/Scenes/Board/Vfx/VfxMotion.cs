using Godot;

namespace AstralBreach.Client.Scenes.Board.Vfx;

/// <summary>How a shader effect moves over its lifetime: along a flight path, and from one scale to another.</summary>
internal readonly record struct VfxMotion((Vector3 From, Vector3 To)? Flight, float StartScale, float EndScale)
{
    public static VfxMotion Still => new(null, 1.0f, 1.0f);

    public static VfxMotion Flying(Vector3 from, Vector3 to) => new((from, to), 1.0f, 1.0f);

    public static VfxMotion Swelling(float startScale, float endScale) => new(null, startScale, endScale);
}
