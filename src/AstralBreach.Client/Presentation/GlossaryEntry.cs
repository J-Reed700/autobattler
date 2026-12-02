using Godot;

namespace AstralBreach.Client.Presentation;

public sealed record GlossaryEntry(
    string Id,
    string Title,
    GlossaryKind Kind,
    string Meta,
    Color Accent,
    string Body,
    IReadOnlyList<string> RelatedIds);
