namespace AstralBreach.Client.Presentation.Glossary;

/// <summary>The words in a text that name a glossary entry.</summary>
/// <param name="Start">The index of the first character.</param>
/// <param name="Length">How many characters.</param>
/// <param name="Entry">The entry they name.</param>
public readonly record struct GlossarySpan(int Start, int Length, GlossaryEntry Entry);
