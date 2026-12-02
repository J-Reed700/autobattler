using Godot;

namespace AstralBreach.Client.Scenes.Board.Camera;

/// <summary>The board's tilted battle camera, shown each frame at the pose the board's <see cref="CameraMotion"/> gives.</summary>
internal sealed class BoardCamera
{
    private BoardCamera(Camera3D camera)
    {
        Node = camera;
    }

    public Camera3D Node { get; }

    /// <summary>Where camera-facing effects face: the camera itself, or its resting place before it is in the tree.</summary>
    public Vector3 Eye => Node.IsInsideTree() ? Node.GlobalPosition : CameraMotion.BasePosition;

    public static BoardCamera AddTo(SubViewport viewport)
    {
        var camera = new Camera3D
        {
            Name = "BattleCamera3D",
            Fov = CameraMotion.BaseFov,
            Current = true,
            Position = CameraMotion.BasePosition
        };
        viewport.AddChild(camera);
        camera.LookAtFromPosition(CameraMotion.BasePosition, CameraMotion.LookTarget, Vector3.Up);
        return new BoardCamera(camera);
    }

    /// <summary>Moves the camera to <paramref name="pose"/>; a camera outside the tree waits.</summary>
    public void Show(CameraPose pose)
    {
        if (!Node.IsInsideTree())
        {
            return;
        }

        Node.Fov = pose.Fov;
        Node.LookAtFromPosition(pose.Position, CameraMotion.LookTarget, Vector3.Up);
    }
}
