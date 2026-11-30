namespace AstralBreach.Architecture.Tests.Scanning.Model;

/// <summary>Assigns collision-free <see cref="MemberInfo.LocalKey"/>s, outer members before local functions.</summary>
internal static class MemberKeyAssigner
{
    public static void Assign(IReadOnlyList<MemberInfo> members)
    {
        foreach (IGrouping<int, MemberInfo> level in members.GroupBy(m => m.Depth).OrderBy(g => g.Key))
        {
            IEnumerable<IGrouping<string, MemberInfo>> scopes = level.GroupBy(
                m => m.Parent is null ? m.TypePath : m.Parent.FullKey + m.ParentSuffix,
                StringComparer.Ordinal);
            foreach (IGrouping<string, MemberInfo> scope in scopes)
            {
                AssignScope([.. scope]);
            }
        }
    }

    private static void AssignScope(List<MemberInfo> scope)
    {
        foreach (IGrouping<string, MemberInfo> sameBase in scope.GroupBy(m => m.BaseKey, StringComparer.Ordinal))
        {
            List<MemberInfo> overloads = [.. sameBase];
            if (overloads.Count == 1)
            {
                overloads[0].LocalKey = overloads[0].BaseKey;
                continue;
            }

            foreach (IGrouping<string, MemberInfo> sameSignature in overloads.GroupBy(WithSignature, StringComparer.Ordinal))
            {
                List<MemberInfo> twins = [.. sameSignature.OrderBy(m => m.Line)];
                for (int i = 0; i < twins.Count; i++)
                {
                    twins[i].LocalKey = i == 0 ? sameSignature.Key : $"{sameSignature.Key}#{i + 1}";
                }
            }
        }
    }

    private static string WithSignature(MemberInfo member) =>
        member.ParameterCount is int count ? $"{member.Name}({count}:{member.ParameterSignature})" : member.Name;
}
