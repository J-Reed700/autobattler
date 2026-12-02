namespace AstralBreach.Architecture.Tests.Scanning.Model;

internal sealed record StaticStateDeclaration(string TypePath, string MemberName, StaticStateKind Kind, int Line)
{
    public string Key => $"{TypePath}.{MemberName}";
}
