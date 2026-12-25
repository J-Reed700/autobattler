using System.Collections.Frozen;

namespace AstralBreach.Architecture.Tests.Rules;

/// <summary>
/// Collects declared member types per owner type alongside flat enum/non-enum member name sets,
/// then computes unambiguous two-hop <c>(ParentMember, LeafMember)</c> pairs whose leaf is always an enum.
/// </summary>
internal sealed class MemberDeclarationIndex(FrozenSet<string> enumNames)
{
    private readonly HashSet<string> _enumProps = new(StringComparer.Ordinal);
    private readonly HashSet<string> _nonEnumProps = new(StringComparer.Ordinal);
    private readonly Dictionary<(string Owner, string Member), HashSet<string>> _memberTypes = [];

    public FrozenSet<string> EnumNames { get; } = enumNames;

    public void Record(string? owner, string typeName, string memberName)
    {
        if (EnumNames.Contains(typeName))
        {
            _enumProps.Add(memberName);
        }
        else
        {
            _nonEnumProps.Add(memberName);
        }

        if (owner is null)
        {
            return;
        }

        if (!_memberTypes.TryGetValue((owner, memberName), out HashSet<string>? types))
        {
            types = new HashSet<string>(StringComparer.Ordinal);
            _memberTypes[(owner, memberName)] = types;
        }

        types.Add(typeName);
    }

    public FrozenSet<string> BuildUnambiguousEnumProperties()
    {
        var result = new HashSet<string>(_enumProps, StringComparer.Ordinal);
        result.ExceptWith(_nonEnumProps);
        return result.ToFrozenSet(StringComparer.Ordinal);
    }

    public FrozenSet<(string ParentMember, string LeafMember)> BuildChainEnumPairs()
    {
        var byOwner = new Dictionary<string, List<(string Member, HashSet<string> Types)>>(StringComparer.Ordinal);
        foreach (((string owner, string member), HashSet<string> types) in _memberTypes)
        {
            if (!byOwner.TryGetValue(owner, out List<(string, HashSet<string>)>? list))
            {
                list = [];
                byOwner[owner] = list;
            }

            list.Add((member, types));
        }

        var enumPairs = new HashSet<(string, string)>();
        var nonEnumPairs = new HashSet<(string, string)>();
        foreach (((_, string parentMember), HashSet<string> midTypes) in _memberTypes)
        {
            ClassifyLeafPairs(byOwner, parentMember, midTypes, enumPairs, nonEnumPairs);
        }

        enumPairs.ExceptWith(nonEnumPairs);
        return enumPairs.ToFrozenSet();
    }

    private void ClassifyLeafPairs(
        Dictionary<string, List<(string Member, HashSet<string> Types)>> byOwner,
        string parentMember,
        HashSet<string> midTypes,
        HashSet<(string, string)> enumPairs,
        HashSet<(string, string)> nonEnumPairs)
    {
        foreach (string mid in midTypes)
        {
            if (!byOwner.TryGetValue(mid, out List<(string Member, HashSet<string> Types)>? leaves))
            {
                continue;
            }

            foreach ((string leafMember, HashSet<string> leafTypes) in leaves)
            {
                foreach (string leafType in leafTypes)
                {
                    if (EnumNames.Contains(leafType))
                    {
                        enumPairs.Add((parentMember, leafMember));
                    }
                    else
                    {
                        nonEnumPairs.Add((parentMember, leafMember));
                    }
                }
            }
        }
    }
}
