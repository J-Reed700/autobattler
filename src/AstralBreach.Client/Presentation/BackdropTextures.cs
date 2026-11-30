using Godot;

namespace AstralBreach.Client.Presentation;

/// <summary>A PixelForge backdrop's three depth layers as textures, back to front.</summary>
public sealed record BackdropTextures(Texture2D Sky, Texture2D Far, Texture2D Near);
