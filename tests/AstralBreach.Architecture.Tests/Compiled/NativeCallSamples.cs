using System.Reflection.Emit;
using System.Runtime.InteropServices;

namespace AstralBreach.Architecture.Tests.Compiled;

/// <summary>
/// One of each way to call native code that <see cref="PureLayerRules.NativeCalls"/> must see, compiled into this
/// test assembly so the rule's positive control reads them from real metadata. None of it is ever run, and the
/// libraries and the COM interface it names do not exist.
/// </summary>
internal static partial class NativeCallSamples
{
    public const string DllImportLibrary = "astral-sample-dllimport";

    public const string LibraryImportLibrary = "astral-sample-libraryimport";

    /// <summary>
    /// A COM interface: the runtime implements it by calling a native object. Nested, so the control also shows a
    /// nested type named after the type it is declared in.
    /// </summary>
    [ComImport]
    [Guid("5E1F0A3C-7B2D-4C9E-8A61-3F0D2B4C6E8A")]
    [InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    internal interface ISampleComObject
    {
        void Call();
    }

    [DllImport(DllImportLibrary)]
    internal static extern int ImportedByDllImport();

    [LibraryImport(LibraryImportLibrary)]
    internal static partial int ImportedByLibraryImport();

    // Loads a library and calls one of its exports with no P/Invoke of the assembly's own.
    internal static void CallThroughNativeLibrary()
    {
        IntPtr library = NativeLibrary.Load("astral-sample-loaded");
        Marshal.GetDelegateForFunctionPointer<Action>(NativeLibrary.GetExport(library, "sample"))();
    }

    // Generated code can define a P/Invoke or call a function pointer that no metadata of this assembly shows.
    internal static DynamicMethod GeneratedAtRunTime() => new("Sample", null, Type.EmptyTypes);

    internal static unsafe int CallThroughFunctionPointer(IntPtr address) => ((delegate* unmanaged<int>)address)();
}
