using UnrealSharp.Attributes;
using UnrealSharp.Core.Attributes;
using UnrealSharp.Interop;
using UnrealSharp.Core.Marshallers;

namespace UnrealSharp.UCode;

/// <summary>
/// A basic AI Controller capable of running StateTree
/// </summary>
[UClass(ClassFlags.Abstract), GeneratedType("SideScrollingAIController", "UnrealSharp.UCode.SideScrollingAIController")]
public partial class ASideScrollingAIController : UnrealSharp.AIModule.AAIController
{
    static readonly IntPtr NativeClassPtr;
    static ASideScrollingAIController()
    {
        NativeClassPtr = UCoreUObjectExporter.CallGetNativeClassFromName(typeof(ASideScrollingAIController).GetAssemblyName(), "UnrealSharp.UCode", "SideScrollingAIController");
        IntPtr StateTreeAI_NativeProperty = FPropertyExporter.CallGetNativePropertyFromName(NativeClassPtr, "StateTreeAI");
        StateTreeAI_Offset = FPropertyExporter.CallGetPropertyOffset(StateTreeAI_NativeProperty);
    }
    
    static int StateTreeAI_Offset;
    
    /// <summary>
    /// StateTree Component
    /// </summary>
    public UnrealSharp.GameplayStateTreeModule.UStateTreeAIComponent StateTreeAI
    {
        get
        {
            return ObjectMarshaller<UnrealSharp.GameplayStateTreeModule.UStateTreeAIComponent>.FromNative(IntPtr.Add(NativeObject, StateTreeAI_Offset), 0);
        }
    }
    
    
}