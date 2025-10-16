using UnrealSharp.Attributes;
using UnrealSharp.Core.Attributes;
using UnrealSharp.Interop;
using UnrealSharp.Core.Marshallers;

namespace UnrealSharp.UCode;

/// <summary>
/// Simple platforming NPC
/// Its behaviors will be dictated by a possessing AI Controller
/// It can be temporarily deactivated through Actor interactions
/// </summary>
[UClass(ClassFlags.Abstract), GeneratedType("SideScrollingNPC", "UnrealSharp.UCode.SideScrollingNPC")]
public partial class ASideScrollingNPC : UnrealSharp.Engine.ACharacter, UnrealSharp.UCode.ISideScrollingInteractable
{
    static readonly IntPtr NativeClassPtr;
    static ASideScrollingNPC()
    {
        NativeClassPtr = UCoreUObjectExporter.CallGetNativeClassFromName(typeof(ASideScrollingNPC).GetAssemblyName(), "UnrealSharp.UCode", "SideScrollingNPC");
        IntPtr LaunchImpulse_NativeProperty = FPropertyExporter.CallGetNativePropertyFromName(NativeClassPtr, "LaunchImpulse");
        LaunchImpulse_Offset = FPropertyExporter.CallGetPropertyOffset(LaunchImpulse_NativeProperty);
        IntPtr LaunchVerticalImpulse_NativeProperty = FPropertyExporter.CallGetNativePropertyFromName(NativeClassPtr, "LaunchVerticalImpulse");
        LaunchVerticalImpulse_Offset = FPropertyExporter.CallGetPropertyOffset(LaunchVerticalImpulse_NativeProperty);
        IntPtr DeactivationTime_NativeProperty = FPropertyExporter.CallGetNativePropertyFromName(NativeClassPtr, "DeactivationTime");
        DeactivationTime_Offset = FPropertyExporter.CallGetPropertyOffset(DeactivationTime_NativeProperty);
        IntPtr bDeactivated_NativeProperty = FPropertyExporter.CallGetNativePropertyFromName(NativeClassPtr, "bDeactivated");
        bDeactivated_Offset = FPropertyExporter.CallGetPropertyOffset(bDeactivated_NativeProperty);
        Interaction_NativeFunction = UClassExporter.CallGetNativeFunctionFromClassAndName(NativeClassPtr, "Interaction");
        Interaction_ParamsSize = UFunctionExporter.CallGetNativeFunctionParamsSize(Interaction_NativeFunction);
        Interaction_Interactor_Offset = FPropertyExporter.CallGetPropertyOffsetFromName(Interaction_NativeFunction, "Interactor");
    }
    
    static int LaunchImpulse_Offset;
    
    /// <summary>
    /// Horizontal impulse to apply to the NPC when it's interacted with
    /// </summary>
    protected float LaunchImpulse
    {
        get
        {
            return BlittableMarshaller<float>.FromNative(IntPtr.Add(NativeObject, LaunchImpulse_Offset), 0);
        }
    }
    
    
    static int LaunchVerticalImpulse_Offset;
    
    /// <summary>
    /// Vertical impulse to apply to the NPC when it's interacted with
    /// </summary>
    protected float LaunchVerticalImpulse
    {
        get
        {
            return BlittableMarshaller<float>.FromNative(IntPtr.Add(NativeObject, LaunchVerticalImpulse_Offset), 0);
        }
    }
    
    
    static int DeactivationTime_Offset;
    
    /// <summary>
    /// Time that the NPC remains deactivated after being interacted with
    /// </summary>
    protected float DeactivationTime
    {
        get
        {
            return BlittableMarshaller<float>.FromNative(IntPtr.Add(NativeObject, DeactivationTime_Offset), 0);
        }
    }
    
    
    static int bDeactivated_Offset;
    
    /// <summary>
    /// If true, this NPC is deactivated and will not be interacted with
    /// </summary>
    public bool Deactivated
    {
        get
        {
            return BoolMarshaller.FromNative(IntPtr.Add(NativeObject, bDeactivated_Offset), 0);
        }
    }
    
    // Interaction
    static IntPtr Interaction_NativeFunction;
    static int Interaction_ParamsSize;
    static int Interaction_Interactor_Offset;
    
    /// <summary>
    /// Triggers an interaction by the provided Actor
    /// </summary>
    [UFunction, GeneratedType("Interaction", "UnrealSharp.UCode.Interaction")]
    public void Interaction(UnrealSharp.Engine.AActor interactor)
    {
        unsafe
        {
            byte* paramsBufferAllocation = stackalloc byte[Interaction_ParamsSize];
            nint paramsBuffer = (nint) paramsBufferAllocation;
            ObjectMarshaller<UnrealSharp.Engine.AActor>.ToNative(IntPtr.Add(paramsBuffer, Interaction_Interactor_Offset), 0, interactor);
            
            UObjectExporter.CallInvokeNativeFunction(NativeObject, Interaction_NativeFunction, paramsBuffer, IntPtr.Zero);
            
        }
    }
    
    
}