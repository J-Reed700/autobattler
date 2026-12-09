using System.Numerics;
using PixelForge.Sdf;

namespace PixelForge.Passes;

/// <summary>Built-in low-resolution pixel stamps for faces, visors and faction heraldry.</summary>
public static class StampLibrary
{
    public static PixelStamp SternEyes(Vector3 anchor) => PixelStamp.FromMirroredHalf(
        anchor,
        [
            "##.",
            "#H.",
            ".S.",
        ],
        centerColumn: "...",
        MaterialSlot.Skin,
        depthBias: 0.22f);

    public static PixelStamp FierceEyes(Vector3 anchor) => PixelStamp.FromMirroredHalf(
        anchor,
        [
            "#..",
            "##.",
            ".E.",
        ],
        centerColumn: "...",
        MaterialSlot.Energy,
        depthBias: 0.22f);

    public static PixelStamp ArcaneEyes(Vector3 anchor) => PixelStamp.FromMirroredHalf(
        anchor,
        [
            "#E.",
            "#H.",
        ],
        centerColumn: "..",
        MaterialSlot.Energy,
        depthBias: 0.24f);

    public static PixelStamp ScarredEyes(Vector3 anchor) => PixelStamp.FromMirroredHalf(
        anchor,
        [
            "A#.",
            "#H.",
            ".S.",
        ],
        centerColumn: "...",
        MaterialSlot.Trim,
        depthBias: 0.22f);

    public static PixelStamp VisorSlit(Vector3 anchor) => PixelStamp.FromMirroredHalf(
        anchor,
        [
            "#EE",
            ".SS",
        ],
        centerColumn: "HS",
        MaterialSlot.Energy,
        depthBias: 0.24f);

    public static PixelStamp SkullSockets(Vector3 anchor) => PixelStamp.FromMirroredHalf(
        anchor,
        [
            "##.",
            "#E.",
            ".#.",
        ],
        centerColumn: "..#",
        MaterialSlot.Energy,
        depthBias: 0.22f);

    public static PixelStamp BeastEyes(Vector3 anchor) => PixelStamp.FromMirroredHalf(
        anchor,
        [
            "#E.",
            ".H.",
        ],
        centerColumn: "..",
        MaterialSlot.Energy,
        depthBias: 0.22f);

    /// <summary>Mirrored 4-eye arachnid/insectoid cluster centered cleanly on the brow plate.</summary>
    public static PixelStamp SpiderEyes(Vector3 anchor) => PixelStamp.FromMirroredHalf(
        anchor,
        [
            ".E.#",
            "#H.E",
        ],
        centerColumn: "..",
        MaterialSlot.Energy,
        depthBias: 0.24f);

    public static PixelStamp ChevronEmblem(Vector3 anchor, MaterialSlot material = MaterialSlot.Trim) => PixelStamp.FromAscii(
        anchor,
        [
            "..AA..",
            ".A##A.",
            "A....A",
        ],
        material,
        depthBias: 0.14f);

    public static PixelStamp DiamondEmblem(Vector3 anchor, MaterialSlot material = MaterialSlot.Energy) => PixelStamp.FromAscii(
        anchor,
        [
            "..A..",
            ".AEA.",
            "AEHEA",
            ".AEA.",
            "..A..",
        ],
        material,
        depthBias: 0.14f);

    public static PixelStamp CrossEmblem(Vector3 anchor, MaterialSlot material = MaterialSlot.Gold) => PixelStamp.FromAscii(
        anchor,
        [
            "..A..",
            ".AHA.",
            "AAHAA",
            "..A..",
            "..A..",
        ],
        material,
        depthBias: 0.14f);

    public static PixelStamp CrescentEmblem(Vector3 anchor, MaterialSlot material = MaterialSlot.Energy) => PixelStamp.FromAscii(
        anchor,
        [
            ".AAA.",
            "AE..#",
            "AE..#",
            ".AAA.",
        ],
        material,
        depthBias: 0.14f);

    public static PixelStamp SkullEmblem(Vector3 anchor, MaterialSlot material = MaterialSlot.Bone) => PixelStamp.FromAscii(
        anchor,
        [
            ".AAA.",
            "A#A#A",
            ".AAA.",
            ".#.#.",
        ],
        material,
        depthBias: 0.14f);

    public static PixelStamp GearEmblem(Vector3 anchor, MaterialSlot material = MaterialSlot.Trim) => PixelStamp.FromAscii(
        anchor,
        [
            "A.A.A",
            ".AAA.",
            "AAHAA",
            ".AAA.",
            "A.A.A",
        ],
        material,
        depthBias: 0.14f);

    public static PixelStamp VoidEyeEmblem(Vector3 anchor, MaterialSlot material = MaterialSlot.Energy) => PixelStamp.FromAscii(
        anchor,
        [
            ".#A#.",
            "AEHEA",
            ".#A#.",
        ],
        material,
        depthBias: 0.14f);
}
