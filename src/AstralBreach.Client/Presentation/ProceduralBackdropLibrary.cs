using AstralBreach.Art.Backdrops;
using Godot;

namespace AstralBreach.Client.Presentation;

/// <summary>
/// Builds full-screen backdrops from PixelForge vistas: the sky, the hazed far skyline and the foreground as
/// stacked nearest-filtered layers that drift sideways at different rates, so the scene has depth without a
/// single raster asset. A flat scrim on top keeps the UI readable.
/// </summary>
public static class ProceduralBackdropLibrary
{
    private const string DefaultKey = "bg_act_map";

    /// <summary>Extra width on each side of every layer, in screen pixels, so drifting never reveals an edge.</summary>
    private const float Overscan = 40f;

    /// <summary>Seconds for one sweep from one side to the other.</summary>
    private const double DriftSeconds = 14.0;

    private const float SkyDrift = 5f;
    private const float FarDrift = 12f;
    private const float NearDrift = 26f;
    private const float ScrimStrength = 0.72f;
    private static readonly Color ScrimColor = new(0.02f, 0.02f, 0.04f);

    public static bool IsKnownKey(string? key) => key is not null && BackdropRenderer.IsKnown(key);

    public static Control CreateBackdropNode(ArtLibrary art, string? backdropKey, float scrimAlpha = 0.44f)
    {
        BackdropTextures layers = art.GetBackdrop(IsKnownKey(backdropKey) ? backdropKey! : DefaultKey);
        var root = new Control { MouseFilter = Control.MouseFilterEnum.Ignore, ClipContents = true };
        root.SetAnchorsPreset(Control.LayoutPreset.FullRect);
        AddLayer(root, layers.Sky, SkyDrift);
        AddLayer(root, layers.Far, FarDrift);
        AddLayer(root, layers.Near, NearDrift);

        var scrim = new ColorRect
        {
            Color = ScrimColor with { A = Math.Clamp(scrimAlpha * ScrimStrength, 0f, 0.9f) },
            MouseFilter = Control.MouseFilterEnum.Ignore,
        };
        scrim.SetAnchorsPreset(Control.LayoutPreset.FullRect);
        root.AddChild(scrim);
        return root;
    }

    private static void AddLayer(Control root, Texture2D texture, float drift)
    {
        var rect = new TextureRect
        {
            Texture = texture,
            ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize,
            StretchMode = TextureRect.StretchModeEnum.KeepAspectCovered,
            TextureFilter = CanvasItem.TextureFilterEnum.Nearest,
            MouseFilter = Control.MouseFilterEnum.Ignore,
        };
        rect.SetAnchorsPreset(Control.LayoutPreset.FullRect);
        rect.OffsetLeft = -Overscan;
        rect.OffsetRight = Overscan;
        rect.Ready += () => StartDrift(rect, drift);
        root.AddChild(rect);
    }

    /// <summary>Nearer layers sweep further in the same time, which is what reads as depth.</summary>
    private static void StartDrift(TextureRect rect, float drift)
    {
        Callable shift = Callable.From<float>(dx =>
        {
            rect.OffsetLeft = dx - Overscan;
            rect.OffsetRight = dx + Overscan;
        });
        Tween tween = rect.CreateTween().SetLoops().SetTrans(Tween.TransitionType.Sine).SetEase(Tween.EaseType.InOut);
        tween.TweenMethod(shift, -drift, drift, DriftSeconds);
        tween.TweenMethod(shift, drift, -drift, DriftSeconds);
    }
}
