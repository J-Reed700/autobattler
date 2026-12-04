using Godot;

namespace AstralBreach.Client.Presentation;

/// <summary>
/// The SIL OFL fonts the game bundles. Each loads once, the first time it is used, and a missing file throws.
/// </summary>
public static class ClientFonts
{
    private static readonly Lazy<Font> Symbols = new(() =>
    {
        Font font = BundledFiles.LoadFont("AstralSymbols.ttf");
        if (font is FontFile fontFile)
        {
            fontFile.AllowSystemFallback = false;
        }

        return font;
    });

    private static readonly Lazy<Font> Display = Bundled("ChakraPetch-SemiBold.ttf");
    private static readonly Lazy<Font> DisplayBold = Bundled("ChakraPetch-Bold.ttf");
    private static readonly Lazy<Font> Body = Bundled("Barlow-Regular.ttf");
    private static readonly Lazy<Font> BodyMedium = Bundled("Barlow-Medium.ttf");
    private static readonly Lazy<Font> BodySemiBold = Bundled("Barlow-SemiBold.ttf");
    private static readonly Lazy<Font> Mono = Bundled("IBMPlexMono-Medium.ttf");
    private static readonly Lazy<Font> MonoBold = Bundled("IBMPlexMono-SemiBold.ttf");

    public static Font DisplayFont => Display.Value;
    public static Font DisplayBoldFont => DisplayBold.Value;
    public static Font BodyFont => Body.Value;
    public static Font BodyMediumFont => BodyMedium.Value;
    public static Font BodySemiBoldFont => BodySemiBold.Value;
    public static Font MonoFont => Mono.Value;
    public static Font MonoBoldFont => MonoBold.Value;

    private static Lazy<Font> Bundled(string fileName) => new(() =>
    {
        Font font = BundledFiles.LoadFont(fileName);
        if (font is FontFile fontFile)
        {
            fontFile.Fallbacks = [Symbols.Value];
        }

        return font;
    });
}
