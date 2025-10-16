using UnrealSharp.Attributes;
using UnrealSharp.Core.Attributes;
using UnrealSharp.Interop;
using UnrealSharp.Core.Marshallers;

namespace UnrealSharp.UCode;

/// <summary>
/// A simple side scrolling game pickup
/// Increments a counter on the GameMode
/// </summary>
[UClass(ClassFlags.Abstract), GeneratedType("SideScrollingPickup", "UnrealSharp.UCode.SideScrollingPickup")]
public partial class ASideScrollingPickup : UnrealSharp.Engine.AActor
{
    static readonly IntPtr NativeClassPtr;
    static ASideScrollingPickup()
    {
        NativeClassPtr = UCoreUObjectExporter.CallGetNativeClassFromName(typeof(ASideScrollingPickup).GetAssemblyName(), "UnrealSharp.UCode", "SideScrollingPickup");
        IntPtr Sphere_NativeProperty = FPropertyExporter.CallGetNativePropertyFromName(NativeClassPtr, "Sphere");
        Sphere_Offset = FPropertyExporter.CallGetPropertyOffset(Sphere_NativeProperty);
        BeginOverlap_NativeFunction = UClassExporter.CallGetNativeFunctionFromClassAndName(NativeClassPtr, "BeginOverlap");
        BeginOverlap_ParamsSize = UFunctionExporter.CallGetNativeFunctionParamsSize(BeginOverlap_NativeFunction);
        BeginOverlap_OverlappedActor_Offset = FPropertyExporter.CallGetPropertyOffsetFromName(BeginOverlap_NativeFunction, "OverlappedActor");
        BeginOverlap_OtherActor_Offset = FPropertyExporter.CallGetPropertyOffsetFromName(BeginOverlap_NativeFunction, "OtherActor");
        IntPtr BP_OnPickedUp_NativeFunction = UClassExporter.CallGetNativeFunctionFromClassAndName(NativeClassPtr, "BP_OnPickedUp");
    }
    
    static int Sphere_Offset;
    
    /// <summary>
    /// Pickup bounding sphere
    /// </summary>
    public UnrealSharp.Engine.USphereComponent Sphere
    {
        get
        {
            return ObjectMarshaller<UnrealSharp.Engine.USphereComponent>.FromNative(IntPtr.Add(NativeObject, Sphere_Offset), 0);
        }
    }
    
    // BeginOverlap
    static IntPtr BeginOverlap_NativeFunction;
    static int BeginOverlap_ParamsSize;
    static int BeginOverlap_OverlappedActor_Offset;
    static int BeginOverlap_OtherActor_Offset;
    
    /// <summary>
    /// Handles pickup collision
    /// </summary>
    [UFunction, GeneratedType("BeginOverlap", "UnrealSharp.UCode.BeginOverlap")]
    protected void BeginOverlap(UnrealSharp.Engine.AActor overlappedActor, UnrealSharp.Engine.AActor otherActor)
    {
        unsafe
        {
            byte* paramsBufferAllocation = stackalloc byte[BeginOverlap_ParamsSize];
            nint paramsBuffer = (nint) paramsBufferAllocation;
            ObjectMarshaller<UnrealSharp.Engine.AActor>.ToNative(IntPtr.Add(paramsBuffer, BeginOverlap_OverlappedActor_Offset), 0, overlappedActor);
            ObjectMarshaller<UnrealSharp.Engine.AActor>.ToNative(IntPtr.Add(paramsBuffer, BeginOverlap_OtherActor_Offset), 0, otherActor);
            
            UObjectExporter.CallInvokeNativeFunction(NativeObject, BeginOverlap_NativeFunction, paramsBuffer, IntPtr.Zero);
            
        }
    }
    
    // BP_OnPickedUp
    IntPtr BP_OnPickedUp_InstanceFunction;
    
    /// <summary>
    /// Passes control to BP to play effects on pickup
    /// </summary>
    [UFunction(FunctionFlags.BlueprintEvent), GeneratedType("BP_OnPickedUp", "UnrealSharp.UCode.BP_OnPickedUp")]
    protected virtual void OnPickedUp()
    {
        if (BP_OnPickedUp_InstanceFunction == IntPtr.Zero)
        {
            BP_OnPickedUp_InstanceFunction = UClassExporter.CallGetNativeFunctionFromInstanceAndName(NativeObject, "BP_OnPickedUp");
        }
        if (!UFunctionExporter.IsFunctionImplemented(BP_OnPickedUp_InstanceFunction))
        {
            throw new System.NotImplementedException("Tried calling SideScrollingPickup.OnPickedUp which is not implemented in C# or Blueprint!");
        }
        unsafe
        {
            UObjectExporter.CallInvokeNativeFunction(NativeObject, BP_OnPickedUp_InstanceFunction, IntPtr.Zero, IntPtr.Zero);
        }
    }
    
    // Hide implementation function from Intellisense
    [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
    protected virtual void OnPickedUp_Implementation()
    {
    }
    void Invoke_BP_OnPickedUp(IntPtr buffer, IntPtr returnBuffer)
    {
        unsafe
        {
            OnPickedUp_Implementation();
        }
    }
    
    
}