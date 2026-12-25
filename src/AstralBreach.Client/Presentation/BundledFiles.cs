using Godot;

namespace AstralBreach.Client.Presentation;

/// <summary>
/// Loads the fonts, shaders, manifests and images the game ships. Each file is read from disk first, so a headless run
/// with no import metadata still gets it, and from the engine's resource or pack loaders second, which is where an
/// exported game keeps it. A file neither finds is a broken install, so loading it throws.
/// </summary>
internal static class BundledFiles
{
    private const string FontDir = "res://Assets/Fonts";

    /// <summary>
    /// Loads the bundled font file called <paramref name="fileName"/>, or throws when neither path finds it or the
    /// resource it finds is not a <see cref="FontFile"/>.
    /// </summary>
    public static FontFile LoadFont(string fileName)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(fileName);
        string resPath = $"{FontDir}/{fileName}";
        if (TryGlobalPath(resPath, out string absPath))
        {
            var fontFile = new FontFile();
            if (fontFile.LoadDynamicFont(absPath) == Error.Ok)
            {
                fontFile.Antialiasing = TextServer.FontAntialiasing.Gray;
                fontFile.SubpixelPositioning = TextServer.SubpixelPositioning.Auto;
                return fontFile;
            }
        }

        if (!ResourceLoader.Exists(resPath))
        {
            throw new FileNotFoundException($"The bundled font {fileName} is missing.", resPath);
        }

        Resource resource = ResourceLoader.Load(resPath)
            ?? throw new FileNotFoundException($"The bundled font {fileName} did not load.", resPath);
        return resource as FontFile
            ?? throw new InvalidDataException($"The bundled font {fileName} loaded as {resource.GetType().Name}, not a FontFile.");
    }

    /// <summary>Loads the bundled shader at <paramref name="resPath"/>, or throws when neither path finds it.</summary>
    public static Shader LoadShader(string resPath)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(resPath);
        if (TryGlobalPath(resPath, out string absPath))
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

    /// <summary>Loads bundled UTF-8 text at <paramref name="resPath"/> from disk or the exported pack, or throws.</summary>
    public static string LoadText(string resPath)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(resPath);
        if (TryGlobalPath(resPath, out string absPath))
        {
            return File.ReadAllText(absPath);
        }

        if (Godot.FileAccess.FileExists(resPath))
        {
            using Godot.FileAccess? file = Godot.FileAccess.Open(resPath, Godot.FileAccess.ModeFlags.Read);
            if (file is not null)
            {
                return file.GetAsText();
            }
        }

        throw new FileNotFoundException($"The bundled file {resPath} is missing.", resPath);
    }

    /// <summary>Loads the bundled image at <paramref name="resPath"/> from disk, imported resources or the pack, or throws.</summary>
    public static Image LoadImage(string resPath)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(resPath);
        if (TryGlobalPath(resPath, out string absPath))
        {
            return LoadImageFromDisk(resPath, absPath);
        }

        if (ResourceLoader.Exists(resPath))
        {
            Texture2D texture = ResourceLoader.Load<Texture2D>(resPath)
                ?? throw new FileNotFoundException($"The bundled image {resPath} did not load.", resPath);
            return texture.GetImage()
                ?? throw new InvalidOperationException($"The bundled texture {resPath} has no readable image data.");
        }

        return LoadImageFromPack(resPath);
    }

    private static Image LoadImageFromDisk(string resPath, string absPath)
    {
        var image = new Image();
        Error error = image.Load(absPath);
        return error == Error.Ok
            ? image
            : throw new InvalidOperationException($"The bundled image {resPath} did not load: {error}.");
    }

    private static Image LoadImageFromPack(string resPath)
    {
        if (!Godot.FileAccess.FileExists(resPath))
        {
            throw new FileNotFoundException($"The bundled image {resPath} is missing.", resPath);
        }

        using Godot.FileAccess? file = Godot.FileAccess.Open(resPath, Godot.FileAccess.ModeFlags.Read);
        if (file is null)
        {
            throw new FileNotFoundException($"The bundled image {resPath} could not be opened.", resPath);
        }

        byte[] bytes = file.GetBuffer((long)file.GetLength());
        var image = new Image();
        Error error = image.LoadPngFromBuffer(bytes);
        return error == Error.Ok
            ? image
            : throw new InvalidOperationException($"The bundled image {resPath} did not decode: {error}.");
    }

    private static bool TryGlobalPath(string resPath, out string absPath)
    {
        absPath = ProjectSettings.GlobalizePath(resPath);
        return !string.IsNullOrEmpty(absPath) && File.Exists(absPath);
    }
}
