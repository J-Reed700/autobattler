# PixelForge

PixelForge is a C# library that renders 3D scenes as pixel art. There are no image assets and no AI models:
you describe a scene as 3D shapes, and PixelForge raymarches it at pixel resolution and shades it the way a
pixel artist would. Each colour gets a hand-picked set of shades, light falls into flat bands, and outlines
and glow are drawn after shading.

It is pure and deterministic. It has no engine dependency and does no I/O. The same scene always produces the
same pixels, and the result is a plain RGBA canvas you can hand to Godot, Unity, MonoGame, a PNG encoder, or
anything else.

## Pipeline

1. **Model.** Signed-distance-field shapes (sphere, box, capsule, cone, torus, hex prism, octahedron, ...)
   are placed, rotated, smoothly blended or carved, and each is tagged with a material slot.
2. **Raymarch.** An orthographic camera (the 2.5D look) traces each pixel into a G-buffer: depth, normal,
   material, ambient occlusion and soft shadow. Each ray's hit tolerance is half the pixel's width, so
   details thinner than a pixel still land as unbroken one-pixel lines.
3. **Cel shade.** Light is quantised into palette bands. Only the band edges are Bayer-dithered. Rim light
   and specular glints come from the same light rig.
4. **Palette.** Every material gets a ramp of shades in OKLCH. Shadows rotate toward violet and highlights
   toward warm yellow, the way pixel artists shift hue.
5. **Line work.** An edge-line pass draws:
   - seams where one part stands in front of another, measured against the surface's tangent plane so
     receding floors stay clean;
   - crease lines on folds that turn inward;
   - a lightened edge on folds that turn outward.

   After that, isolated stray pixels are cleaned up, an outline tinted by the colour it borders is drawn
   around the silhouette, and emissive parts get a glow.
6. **Compose.** Skies, nebulae, starfields, celestial bodies and aerial-perspective haze make full-scene
   backdrops built from parallax layers.

## Layout

| Namespace | Contents |
|---|---|
| `PixelForge.Sdf` | Shapes, parts, `ModelBuilder`, rotations |
| `PixelForge.Rendering` | `OrthoCamera`, `Raymarcher`, auto `CameraFraming`, `SpriteRenderer` (the whole pipeline) |
| `PixelForge.Shading` / `Passes` / `Palette` | Cel shading, edge lines, outline, glow, OKLCH ramps |
| `PixelForge.Composition` | Portrait and banner backgrounds |
| `PixelForge.Sky` / `Celestial` / `Scenery` | Painted skies, 3D planets, black holes, eclipses, rifts; layered backdrops and haze |
| `PixelForge.Kit` | Reusable props (crystals, chests, towers, columns, rocks) |

## Example

```csharp
var model = new ModelBuilder();
VistaKit.Tower(model, Vector3.Zero, halfWidth: 0.6f, height: 4f);
VistaKit.Crystals(model, new Vector3(1.4f, 0f, 0.4f), scale: 0.8f, seed: 7u);

OrthoCamera camera = CameraFraming.Fit(model.Build(), CameraAngle.ThreeQuarter, 64, 64, FrameMargins.Uniform(3));
PixelCanvas sprite = SpriteRenderer.Render(model.Build(), camera, myPalette, LightRig.Portrait(Rgb.FromHex("#5ff2ff")));
byte[] rgba = sprite.ToRgbaBytes();
```

## Build

Requires the .NET 11 SDK.

```sh
dotnet build PixelForge.slnx
dotnet test tests/PixelForge.Tests/PixelForge.Tests.csproj
```

## Roadmap

- A data-driven scene format (JSON): shapes, materials, lights, camera, passes and layers, plus
  parameterised, seeded prefabs.
- A CLI: `pixelforge render scene.json -o out.png --scale 4`, with a watch mode for live iteration.
- A live editor with a scene tree, sliders, a pixel preview, and batch generation of seeded variants.
