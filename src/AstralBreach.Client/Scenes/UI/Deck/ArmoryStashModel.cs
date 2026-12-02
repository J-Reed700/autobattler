namespace AstralBreach.Client.Scenes.UI.Deck;

/// <summary>The stash's section of the armory tab.</summary>
/// <param name="Title">Its heading, with the stash's count.</param>
/// <param name="Hint">What to do next: arm a module, or pick a target for the armed one.</param>
/// <param name="Armed">Whether a module is armed, which lights the hint in brass.</param>
/// <param name="Modules">The stash's modules, in the stash's order.</param>
internal sealed record ArmoryStashModel(string Title, string Hint, bool Armed, IReadOnlyList<StashModuleModel> Modules);
