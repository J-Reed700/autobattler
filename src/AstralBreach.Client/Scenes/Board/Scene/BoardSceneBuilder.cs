using AstralBreach.Client.Scenes.Board.Camera;
using AstralBreach.Client.Scenes.Board.Geometry;
using AstralBreach.Client.Scenes.Board.Lighting;
using Godot;

namespace AstralBreach.Client.Scenes.Board.Scene;

/// <summary>
/// Builds the board's 3D scene under the board Control: a viewport container filling it, and inside the viewport the
/// environment, camera, lights, backdrop, slabs, and the layers standees and effects go on, in that order.
/// </summary>
internal static class BoardSceneBuilder
{
    /// <summary>Builds the scene under <paramref name="board"/>, its lights set as <paramref name="theme"/> says and its slabs laid out in <paramref name="space"/>.</summary>
    public static BoardScene Build(Control board, ActTheme theme, BoardSpace space)
    {
        SubViewport viewport = AddViewport(board);
        BoardEnvironment.AddTo(viewport);
        BoardCamera camera = BoardCamera.AddTo(viewport);
        LightingRig lights = LightingRig.AddTo(viewport, theme);
        SkyBackdrop sky = SkyBackdrop.AddTo(viewport, space);

        // Floating fractured obsidian monolith pillars around the arena perimeter
        PerimeterMonoliths monoliths = PerimeterMonoliths.AddTo(viewport, space);

        // Rising astral dust embers
        AstralEmbers.AddTo(viewport);

        HexSlabs slabs = HexSlabs.AddTo(viewport, space);

        var standeeLayer = new Node3D { Name = "StandeeLayer" };
        viewport.AddChild(standeeLayer);

        var vfxLayer = new Node3D { Name = "Vfx3DLayer" };
        viewport.AddChild(vfxLayer);

        return new BoardScene(viewport, camera, new BoardBackdrop(lights, sky, monoliths), slabs, standeeLayer, vfxLayer);
    }

    private static SubViewport AddViewport(Control board)
    {
        var viewportContainer = new SubViewportContainer
        {
            Name = "BoardViewportContainer",
            Stretch = true,
            MouseFilter = Control.MouseFilterEnum.Ignore
        };
        viewportContainer.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
        board.AddChild(viewportContainer);

        var viewport = new SubViewport
        {
            Name = "BoardViewport",
            RenderTargetUpdateMode = SubViewport.UpdateMode.Always,
            Msaa3D = Viewport.Msaa.Msaa4X,
            OwnWorld3D = true,
            TransparentBg = false
        };
        viewportContainer.AddChild(viewport);
        return viewport;
    }
}
