using System.Collections.Immutable;

namespace AstralBreach.Client.Presentation.Glossary;

/// <summary>Every term of the glossary, in the order its codex lists them.</summary>
public static class GlossaryCatalog
{
    /// <summary>The terms, with the patterns that find them.</summary>
    internal static ImmutableArray<GlossaryTerm> Terms { get; } =
    [
        .. StatusTerms.All,
        .. MechanicTerms.All,
        .. StatTerms.All,
        .. ResourceTerms.All,
        .. ArchetypeTerms.All,
        .. TraitTerms.All,
    ];

    /// <summary>The entries, in canonical order.</summary>
    public static ImmutableArray<GlossaryEntry> Entries { get; } = [.. Terms.Select(static term => term.Entry)];
}
