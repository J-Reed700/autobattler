using AstralBreach.Architecture.Tests.Scanning;
using AstralBreach.Architecture.Tests.Scanning.Model;

namespace AstralBreach.Architecture.Tests.Rules;

/// <summary>The Client's rendering policy, checked from source text.</summary>
internal static class RenderingRules
{
    private const string TextureFilter = "TextureFilter";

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
}
