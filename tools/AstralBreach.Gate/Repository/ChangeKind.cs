namespace AstralBreach.Gate.Repository;

/// <summary>How a path differs from the base: in its content, or in whether it exists at all.</summary>
internal enum ChangeKind
{
    Edited,
    Added,
    Deleted,
}
