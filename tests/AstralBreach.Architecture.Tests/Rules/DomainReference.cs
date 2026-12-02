namespace AstralBreach.Architecture.Tests.Rules;

/// <summary>One reference from Domain namespace <see cref="From"/> to Domain namespace <see cref="To"/>, found in <see cref="Path"/>.</summary>
/// <param name="From">The referencing Domain namespace (the file's own namespace).</param>
/// <param name="To">The referenced Domain namespace.</param>
/// <param name="Path">Repository-relative path of the file that contains the reference.</param>
/// <param name="Evidence">File, line and the directive or name that created the reference.</param>
internal sealed record DomainReference(string From, string To, string Path, string Evidence);
