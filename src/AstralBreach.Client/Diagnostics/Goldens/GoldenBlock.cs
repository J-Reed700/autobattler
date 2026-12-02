namespace AstralBreach.Client.Diagnostics.Goldens;

/// <summary>
/// One keyed piece of a golden checkpoint: a node, a resource, or a record of the subject's own (such as the draw
/// calls a view makes). <see cref="Text"/> starts with a header line naming the key, so a checkpoint reads on its own.
/// </summary>
internal sealed record GoldenBlock(string Key, string Text);
