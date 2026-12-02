using Godot;

namespace AstralBreach.Client.Scenes.Board.Vfx;

/// <summary>Turns a flat ribbon quad to run along a direction while facing the camera as squarely as it can.</summary>
internal static class RibbonBasis
{
    public static Basis Facing(Vector3 eye, Vector3 referencePos, Vector3 dirNormalized)
    {
        Vector3 toCam = eye - referencePos;
        Vector3 camDir = toCam.LengthSquared() > 1e-5f ? toCam.Normalized() : Vector3.Back;

        Vector3 xAxis = dirNormalized;
        Vector3 yAxis = camDir.Cross(xAxis);
        if (yAxis.LengthSquared() < 1e-4f)
        {
            yAxis = xAxis.Cross(Vector3.Up);
            if (yAxis.LengthSquared() < 1e-4f)
            {
                yAxis = Vector3.Right;
            }
        }

        yAxis = yAxis.Normalized();
        Vector3 zAxis = xAxis.Cross(yAxis).Normalized();
        return new Basis(xAxis, yAxis, zAxis);
    }
}
