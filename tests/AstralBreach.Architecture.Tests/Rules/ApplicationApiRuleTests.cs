using System.Reflection;
using System.Reflection.Emit;
using AstralBreach.Domain.Battle;
using AstralBreach.Domain.Combat;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Architecture.Tests.Rules;

/// <summary>Published-language rule on synthetic assemblies for protected members and generic constraints.</summary>
public sealed class ApplicationApiRuleTests
{
    [Fact]
    public void UnsealedProtectedMembersLeakWhileSealedProtectedMembersDoNot()
    {
        ModuleBuilder module = DefineModule("ProtectedLeakTest");

        TypeBuilder unsealed = module.DefineType("AstralBreach.Application.UnsealedService", TypeAttributes.Public | TypeAttributes.Class);
        unsealed.DefineMethod(
            "Leak",
            MethodAttributes.Family,
            typeof(BattleAggregate),
            Type.EmptyTypes).GetILGenerator().Emit(OpCodes.Ret);
        unsealed.CreateType();

        TypeBuilder sealedType = module.DefineType(
            "AstralBreach.Application.SealedService",
            TypeAttributes.Public | TypeAttributes.Class | TypeAttributes.Sealed);
        sealedType.DefineMethod(
            "Hidden",
            MethodAttributes.Family,
            typeof(BattleAggregate),
            Type.EmptyTypes).GetILGenerator().Emit(OpCodes.Ret);
        sealedType.CreateType();

        string[] keys = [.. ApplicationApiRule.Check(module.Assembly).Select(v => v.Key)];
        Assert.Equal(["ApplicationApi | AstralBreach.Application.UnsealedService | Leak(0) -> AstralBreach.Domain.Battle.BattleAggregate"], keys);
    }

    [Fact]
    public void GenericTypeAndMethodConstraintsLeakWithoutRecursingOnFBoundedConstraints()
    {
        ModuleBuilder module = DefineModule("GenericConstraintLeakTest");

        TypeBuilder box = module.DefineType("AstralBreach.Application.ConstrainedBox`1", TypeAttributes.Public | TypeAttributes.Class | TypeAttributes.Sealed);
        GenericTypeParameterBuilder[] boxArgs = box.DefineGenericParameters("T");
        boxArgs[0].SetInterfaceConstraints(typeof(IBattleCombatContext));
        box.CreateType();

        TypeBuilder helper = module.DefineType("AstralBreach.Application.Helper", TypeAttributes.Public | TypeAttributes.Class | TypeAttributes.Sealed);
        MethodBuilder act = helper.DefineMethod("Act", MethodAttributes.Public | MethodAttributes.Static, typeof(UnitDefId), Type.EmptyTypes);
        GenericTypeParameterBuilder[] actArgs = act.DefineGenericParameters("T");
        actArgs[0].SetInterfaceConstraints(typeof(IBattleCombatContext));
        act.GetILGenerator().Emit(OpCodes.Ret);

        MethodBuilder fBounded = helper.DefineMethod("Compare", MethodAttributes.Public | MethodAttributes.Static, typeof(UnitDefId), Type.EmptyTypes);
        GenericTypeParameterBuilder[] cmpArgs = fBounded.DefineGenericParameters("T");
        cmpArgs[0].SetInterfaceConstraints(typeof(IComparable<>).MakeGenericType(cmpArgs[0]));
        fBounded.GetILGenerator().Emit(OpCodes.Ret);
        helper.CreateType();

        string[] keys = [.. ApplicationApiRule.Check(module.Assembly).Select(v => v.Key)];
        Assert.Equal(
            [
                "ApplicationApi | AstralBreach.Application.ConstrainedBox`1 | (type)<T> -> AstralBreach.Domain.Combat.IBattleCombatContext",
                "ApplicationApi | AstralBreach.Application.Helper | Act(0)<T> -> AstralBreach.Domain.Combat.IBattleCombatContext",
            ],
            keys);
    }

    private static ModuleBuilder DefineModule(string name)
    {
        AssemblyBuilder assembly = AssemblyBuilder.DefineDynamicAssembly(new AssemblyName(name), AssemblyBuilderAccess.Run);
        return assembly.DefineDynamicModule(name);
    }
}
