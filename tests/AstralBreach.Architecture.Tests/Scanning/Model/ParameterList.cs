namespace AstralBreach.Architecture.Tests.Scanning.Model;

/// <summary>Parameter list of a method, constructor, primary constructor, operator, indexer, delegate or local function.</summary>
internal sealed record ParameterList(MemberInfo Owner, int Count)
{
    public string Key => Owner.FullKey;
}
