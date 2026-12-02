using Godot;

namespace AstralBreach.Client.Presentation;

/// <summary>
/// Loads the fonts and shaders the game ships. Each file is read from disk first, so a headless run with no import
/// metadata still gets it, and from the engine's resource loader second, which is where an exported game keeps it. A
/// file neither finds is a broken install, so loading it throws.
/// </summary>
internal static class BundledFiles
{
    private const string FontDir = "res://Assets/Fonts";

    /// <summary>Loads the bundled font file called <paramref name="fileName"/>, or throws when neither path finds it.</summary>
    public static Font LoadFont(string fileName)
    {
        string resPath = $"{FontDir}/{fileName}";
        string absPath = ProjectSettings.GlobalizePath(resPath);
        if (!string.IsNullOrEmpty(absPath) && File.Exists(absPath))
        {
            var fontFile = new FontFile();
            if (fontFile.LoadDynamicFont(absPath) == Error.Ok)
            {
                fontFile.Antialiasing = TextServer.FontAntialiasing.Gray;
                fontFile.SubpixelPositioning = TextServer.SubpixelPositioning.Auto;
                return fontFile;
            }
        }

        return ResourceLoader.Exists(resPath)
            ? ResourceLoader.Load<Font>(resPath) ?? throw new FileNotFoundException($"The bundled font {fileName} did not load.", resPath)
            : throw new FileNotFoundException($"The bundled font {fileName} is missing.", resPath);
    }

    /// <summary>Loads the bundled shader at <paramref name="resPath"/>, or throws when neither path finds it.</summary>
    public static Shader LoadShader(string resPath)
    {
        string absPath = ProjectSettings.GlobalizePath(resPath);
        if (!string.IsNullOrEmpty(absPath) && File.Exists(absPath))
        {
            string code = File.ReadAllText(absPath);
            if (!string.IsNullOrWhiteSpace(code))
            {
                return new Shader { Code = code };
            }
        }

        return ResourceLoader.Exists(resPath)
            ? ResourceLoader.Load<Shader>(resPath) ?? throw new FileNotFoundException($"The bundled shader {resPath} did not load.", resPath)
            : throw new FileNotFoundException($"The bundled shader {resPath} is missing.", resPath);
    }
}
