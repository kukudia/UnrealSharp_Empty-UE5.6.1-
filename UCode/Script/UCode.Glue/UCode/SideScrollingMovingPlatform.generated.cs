using UnrealSharp.Attributes;
using UnrealSharp.Core.Attributes;
using UnrealSharp.Interop;
using UnrealSharp.Core.Marshallers;

namespace UnrealSharp.UCode;

/// <summary>
/// Simple moving platform that can be triggered through interactions by other actors.
/// The actual movement is performed by Blueprint code through latent execution nodes.
/// </summary>
[UClass(ClassFlags.Abstract), GeneratedType("SideScrollingMovingPlatform", "UnrealSharp.UCode.SideScrollingMovingPlatform")]
public partial class ASideScrollingMovingPlatform : UnrealSharp.Engine.AActor, UnrealSharp.UCode.ISideScrollingInteractable
{
    static readonly IntPtr NativeClassPtr;
    static ASideScrollingMovingPlatform()
    {
        NativeClassPtr = UCoreUObjectExporter.CallGetNativeClassFromName(typeof(ASideScrollingMovingPlatform).GetAssemblyName(), "UnrealSharp.UCode", "SideScrollingMovingPlatform");
        IntPtr PlatformTarget_NativeProperty = FPropertyExporter.CallGetNativePropertyFromName(NativeClassPtr, "PlatformTarget");
        PlatformTarget_Offset = FPropertyExporter.CallGetPropertyOffset(PlatformTarget_NativeProperty);
        IntPtr MoveDuration_NativeProperty = FPropertyExporter.CallGetNativePropertyFromName(NativeClassPtr, "MoveDuration");
        MoveDuration_Offset = FPropertyExporter.CallGetPropertyOffset(MoveDuration_NativeProperty);
        IntPtr bOneShot_NativeProperty = FPropertyExporter.CallGetNativePropertyFromName(NativeClassPtr, "bOneShot");
        bOneShot_Offset = FPropertyExporter.CallGetPropertyOffset(bOneShot_NativeProperty);
        ResetInteraction_NativeFunction = UClassExporter.CallGetNativeFunctionFromClassAndName(NativeClassPtr, "ResetInteraction");
        Interaction_NativeFunction = UClassExporter.CallGetNativeFunctionFromClassAndName(NativeClassPtr, "Interaction");
        Interaction_ParamsSize = UFunctionExporter.CallGetNativeFunctionParamsSize(Interaction_NativeFunction);
        Interaction_Interactor_Offset = FPropertyExporter.CallGetPropertyOffsetFromName(Interaction_NativeFunction, "Interactor");
        IntPtr BP_MoveToTarget_NativeFunction = UClassExporter.CallGetNativeFunctionFromClassAndName(NativeClassPtr, "BP_MoveToTarget");
    }
    
    static int PlatformTarget_Offset;
    
    /// <summary>
    /// Destination of the platform in world space
    /// </summary>
    protected UnrealSharp.CoreUObject.FVector PlatformTarget
    {
        get
        {
            return BlittableMarshaller<UnrealSharp.CoreUObject.FVector>.FromNative(IntPtr.Add(NativeObject, PlatformTarget_Offset), 0);
        }
    }
    
    
    static int MoveDuration_Offset;
    
    /// <summary>
    /// Time for the platform to move to the destination
    /// </summary>
    protected float MoveDuration
    {
        get
        {
            return BlittableMarshaller<float>.FromNative(IntPtr.Add(NativeObject, MoveDuration_Offset), 0);
        }
    }
    
    
    static int bOneShot_Offset;
    
    /// <summary>
    /// If this is true, the platform will only move once.
    /// </summary>
    protected bool OneShot
    {
        get
        {
            return BoolMarshaller.FromNative(IntPtr.Add(NativeObject, bOneShot_Offset), 0);
        }
    }
    
    // ResetInteraction
    static IntPtr ResetInteraction_NativeFunction;
    
    /// <summary>
    /// Resets the interaction state. Must be called from BP code to reset the platform
    /// </summary>
    [UFunction, GeneratedType("ResetInteraction", "UnrealSharp.UCode.ResetInteraction")]
    public void ResetInteraction()
    {
        unsafe
        {
            UObjectExporter.CallInvokeNativeFunction(NativeObject, ResetInteraction_NativeFunction, IntPtr.Zero, IntPtr.Zero);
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
    
    // BP_MoveToTarget
    IntPtr BP_MoveToTarget_InstanceFunction;
    
    /// <summary>
    /// Allows Blueprint code to do the actual platform movement
    /// </summary>
    [UFunction(FunctionFlags.BlueprintEvent), GeneratedType("BP_MoveToTarget", "UnrealSharp.UCode.BP_MoveToTarget")]
    public virtual void MovetoTarget()
    {
        if (BP_MoveToTarget_InstanceFunction == IntPtr.Zero)
        {
            BP_MoveToTarget_InstanceFunction = UClassExporter.CallGetNativeFunctionFromInstanceAndName(NativeObject, "BP_MoveToTarget");
        }
        if (!UFunctionExporter.IsFunctionImplemented(BP_MoveToTarget_InstanceFunction))
        {
            throw new System.NotImplementedException("Tried calling SideScrollingMovingPlatform.MovetoTarget which is not implemented in C# or Blueprint!");
        }
        unsafe
        {
            UObjectExporter.CallInvokeNativeFunction(NativeObject, BP_MoveToTarget_InstanceFunction, IntPtr.Zero, IntPtr.Zero);
        }
    }
    
    // Hide implementation function from Intellisense
    [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
    protected virtual void MovetoTarget_Implementation()
    {
    }
    void Invoke_BP_MoveToTarget(IntPtr buffer, IntPtr returnBuffer)
    {
        unsafe
        {
            MovetoTarget_Implementation();
        }
    }
    
    
}