using PixelForge.Sdf;

namespace AstralBreach.Art.Props.Banners;

/// <summary>A banner diorama: the subject the camera frames, and the full scene (subject plus stage) it renders.</summary>
public sealed record CardScene(SdfModel Subject, SdfModel Full);
