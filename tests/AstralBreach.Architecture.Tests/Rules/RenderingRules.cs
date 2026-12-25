using System.Globalization;
using AstralBreach.Architecture.Tests.Scanning;
using AstralBreach.Architecture.Tests.Scanning.Model;

namespace AstralBreach.Architecture.Tests.Rules;

/// <summary>The Client's rendering and palette policy, checked from source text.</summary>
internal static class RenderingRules
{
    private const string TextureFilter = "TextureFilter";
    private const string PaletteFileSuffix = "Palette.cs";

    /// <summary>
    /// The Client never assigns <c>TextureFilter</c>, in a statement or an initializer. Canvas art samples by one
    /// policy, the project's default canvas texture filter, so no widget can forget it or disagree with the others.
    /// One violation per file, at its first assignment.
    /// </summary>
    public static IEnumerable<Violation> TextureFilterPolicy(SourceTree tree)
    {
        ArgumentNullException.ThrowIfNull(tree);
        foreach (ParsedSourceFile file in tree.FilesUnder(SourceTree.ClientRoot))
        {
            int assignment = FirstAssignment(file.Tokens);
            if (assignment >= 0)
            {
                yield return new Violation(
                    RuleNames.TextureFilterPolicy,
                    file.RelativePath,
                    TextureFilter,
                    "assigns TextureFilter; the project's default_texture_filter is the only texture-filter policy",
                    file.Tokens[assignment].Line);
            }
        }
    }

    /// <summary>
    /// The Client constructs <c>Color</c> only inside <c>*Palette.cs</c> files, so every hue and shade has a single
    /// named owner. One violation per file, reporting the site count.
    /// </summary>
    public static IEnumerable<Violation> HardcodedClientColor(SourceTree tree)
    {
        ArgumentNullException.ThrowIfNull(tree);
        foreach (ParsedSourceFile file in tree.FilesUnder(SourceTree.ClientRoot))
        {
            if (file.RelativePath.EndsWith(PaletteFileSuffix, StringComparison.Ordinal))
            {
                continue;
            }

            (int count, int firstLine) = CountColorConstructions(file.Tokens);
            if (count > 0)
            {
                yield return new Violation(
                    RuleNames.HardcodedClientColor,
                    file.RelativePath,
                    "Color",
                    string.Create(CultureInfo.InvariantCulture, $"constructs Color directly ({count} site(s)); move colors into a *Palette.cs file"),
                    firstLine);
            }
        }
    }

    private static int FirstAssignment(TokenStream tokens)
    {
        for (int i = 0; i < tokens.Count; i++)
        {
            if (tokens[i].IsKeyword(TextureFilter) && tokens[i + 1].Is("="))
            {
                return i;
            }
        }

        return -1;
    }

    private static (int Count, int FirstLine) CountColorConstructions(TokenStream tokens)
    {
        int count = 0;
        int firstLine = 0;
        for (int i = 0; i < tokens.Count - 2; i++)
        {
            bool plainColor = tokens[i].IsKeyword("new") && tokens[i + 1].IsKeyword("Color") && tokens[i + 2].Is("(");
            bool qualifiedColor = i + 4 < tokens.Count
                && tokens[i].IsKeyword("new")
                && tokens[i + 1].IsKeyword("Godot")
                && tokens[i + 2].Is(".")
                && tokens[i + 3].IsKeyword("Color")
                && tokens[i + 4].Is("(");
            if (plainColor || qualifiedColor)
            {
                if (count == 0)
                {
                    firstLine = tokens[i].Line;
                }

                count++;
            }
        }

        return (count, firstLine);
    }
}
