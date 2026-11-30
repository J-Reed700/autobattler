using System.Reflection;
using System.Reflection.Metadata;
using System.Reflection.Metadata.Ecma335;
using System.Reflection.PortableExecutable;

namespace AstralBreach.Architecture.Tests.Compiled;

/// <summary>
/// An assembly that defines its own <c>System.Security.UnverifiableCodeAttribute</c> and marks its module with it, as
/// the compiler does when such an assembly is built with unsafe code allowed: the mark's constructor is then a method
/// of the assembly rather than a reference to the runtime's. Written as metadata in memory, so the control for that
/// form of the mark needs no project of its own. (<c>PersistedAssemblyBuilder</c> cannot write it: it encodes module
/// attributes before it numbers the methods, so the constructor comes out as row 0.)
/// </summary>
internal static class SelfMarkedAssembly
{
    private const string Name = "SelfMarked";

    /// <summary>A new image of the assembly, positioned at its start; the caller disposes it.</summary>
    public static MemoryStream Image()
    {
        var metadata = new MetadataBuilder();
        var code = new BlobBuilder();
        metadata.AddModule(0, metadata.GetOrAddString(Name + ".dll"), metadata.GetOrAddGuid(Guid.Empty), default, default);
        metadata.AddAssembly(metadata.GetOrAddString(Name), new Version(1, 0, 0, 0), default, default, default, AssemblyHashAlgorithm.None);
        MethodDefinitionHandle constructor = DefineMark(metadata, new MethodBodyStreamEncoder(code));
        metadata.AddCustomAttribute(EntityHandle.ModuleDefinition, constructor, metadata.GetOrAddBlob(NoArguments()));

        var image = new BlobBuilder();
        new ManagedPEBuilder(PEHeaderBuilder.CreateLibraryHeader(), new MetadataRootBuilder(metadata), code).Serialize(image);
        var stream = new MemoryStream();
        image.WriteContentTo(stream);
        stream.Position = 0;
        return stream;
    }

    /// <summary>The attribute type, deriving from the runtime's <c>Attribute</c>, and its constructor.</summary>
    private static MethodDefinitionHandle DefineMark(MetadataBuilder metadata, MethodBodyStreamEncoder bodies)
    {
        AssemblyReferenceHandle runtime = metadata.AddAssemblyReference(
            metadata.GetOrAddString("System.Runtime"), new Version(11, 0, 0, 0), default, default, default, default);
        TypeReferenceHandle attribute = metadata.AddTypeReference(runtime, metadata.GetOrAddString("System"), metadata.GetOrAddString("Attribute"));
        BlobHandle signature = metadata.GetOrAddBlob(ParameterlessInstanceMethod());
        MemberReferenceHandle baseConstructor = metadata.AddMemberReference(attribute, metadata.GetOrAddString(".ctor"), signature);

        var body = new InstructionEncoder(new BlobBuilder());
        body.OpCode(ILOpCode.Ldarg_0);
        body.Call(baseConstructor);
        body.OpCode(ILOpCode.Ret);

        MethodDefinitionHandle constructor = metadata.AddMethodDefinition(
            MethodAttributes.Public | MethodAttributes.HideBySig | MethodAttributes.SpecialName | MethodAttributes.RTSpecialName,
            MethodImplAttributes.IL,
            metadata.GetOrAddString(".ctor"),
            signature,
            bodies.AddMethodBody(body),
            MetadataTokens.ParameterHandle(1));

        // Each type's methods run from its own first method to the next type's, so <Module> has none.
        metadata.AddTypeDefinition(default, default, metadata.GetOrAddString("<Module>"), default, MetadataTokens.FieldDefinitionHandle(1), constructor);
        metadata.AddTypeDefinition(
            TypeAttributes.Public | TypeAttributes.Sealed,
            metadata.GetOrAddString("System.Security"),
            metadata.GetOrAddString("UnverifiableCodeAttribute"),
            attribute,
            MetadataTokens.FieldDefinitionHandle(1),
            constructor);
        return constructor;
    }

    private static BlobBuilder ParameterlessInstanceMethod()
    {
        var signature = new BlobBuilder();
        new BlobEncoder(signature).MethodSignature(isInstanceMethod: true).Parameters(0, returnType => returnType.Void(), _ => { });
        return signature;
    }

    private static BlobBuilder NoArguments()
    {
        var value = new BlobBuilder();
        new BlobEncoder(value).CustomAttributeSignature(out _, out CustomAttributeNamedArgumentsEncoder named);
        named.Count(0);
        return value;
    }
}
