namespace AstralBreach.Architecture.Tests.Scanning.Model;

/// <summary>
/// A member (method, constructor, operator, property, indexer, event, delegate signature or local
/// function) used to build stable violation keys. Keys never contain line numbers:
/// <c>Type.Name(parameterCount)</c> for parameterized members, <c>Type.Name</c> otherwise, and
/// <c>Type.Outer(n)/Local(m)</c> for local functions. When two members collide the key gains the
/// parameter type list, and only if that still collides an ordinal (<c>#2</c>) in declaration order.
/// </summary>
internal sealed class MemberInfo
{
    public MemberInfo(string typePath, string name, int? parameterCount, string parameterSignature, int line)
    {
        TypePath = typePath;
        Name = name;
        ParameterCount = parameterCount;
        ParameterSignature = parameterSignature;
        Line = line;
        LocalKey = BaseKey;
    }

    public string TypePath { get; }

    public string Name { get; }

    /// <summary>Null for members without a parameter list (properties, fields, events).</summary>
    public int? ParameterCount { get; }

    /// <summary>Parameter types, comma separated, used only to disambiguate overloads.</summary>
    public string ParameterSignature { get; }

    public int Line { get; }

    /// <summary>For a local function: the enclosing member and the accessor suffix of the enclosing body.</summary>
    public MemberInfo? Parent { get; init; }

    public string ParentSuffix { get; init; } = string.Empty;

    public string BaseKey => ParameterCount is int count ? $"{Name}({count})" : Name;

    /// <summary>Key relative to the type (or to the parent member for local functions); set by <see cref="MemberKeyAssigner"/>.</summary>
    public string LocalKey { get; set; }

    public int Depth => Parent is null ? 0 : Parent.Depth + 1;

    public string FullKey => Parent is null ? $"{TypePath}.{LocalKey}" : $"{Parent.FullKey}{ParentSuffix}/{LocalKey}";
}
