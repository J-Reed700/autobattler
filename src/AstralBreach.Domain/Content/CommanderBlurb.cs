namespace AstralBreach.Domain.Content;

/// <summary>What a commander is introduced by.</summary>
/// <param name="Title">The title shown under the commander's name.</param>
/// <param name="Description">Who the commander is, in words.</param>
public sealed record CommanderBlurb(string Title, string Description);
