using Godot;

namespace AstralBreach.Client.Presentation;

/// <summary>
/// The SIL OFL fonts the game bundles. Each loads once, the first time it is used, and a missing file throws.
/// </summary>
public static class ClientFonts
{
    private static readonly Lazy<FontFile> Symbols = new(() =>
    {
        FontFile font = BundledFiles.LoadFont("AstralSymbols.ttf");
        font.AllowSystemFallback = false;
        return font;
    });

    private static readonly Lazy<FontFile> Display = Bundled("ChakraPetch-SemiBold.ttf");
    private static readonly Lazy<FontFile> DisplayBold = Bundled("ChakraPetch-Bold.ttf");
    private static readonly Lazy<FontFile> Body = Bundled("Barlow-Regular.ttf");
    private static readonly Lazy<FontFile> BodyMedium = Bundled("Barlow-Medium.ttf");
    private static readonly Lazy<FontFile> BodySemiBold = Bundled("Barlow-SemiBold.ttf");
    private static readonly Lazy<FontFile> Mono = Bundled("IBMPlexMono-Medium.ttf");
    private static readonly Lazy<FontFile> MonoBold = Bundled("IBMPlexMono-SemiBold.ttf");

    public static Font DisplayFont => Display.Value;
    public static Font DisplayBoldFont => DisplayBold.Value;
    public static Font BodyFont => Body.Value;
    public static Font BodyMediumFont => BodyMedium.Value;
    public static Font BodySemiBoldFont => BodySemiBold.Value;
    public static Font MonoFont => Mono.Value;
    public static Font MonoBoldFont => MonoBold.Value;

    private static Lazy<FontFile> Bundled(string fileName) => new(() =>
    {
        FontFile font = BundledFiles.LoadFont(fileName);
        font.Fallbacks = [Symbols.Value];
        return font;
    });
}
