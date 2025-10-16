using UnrealSharp.Attributes;
using UnrealSharp.Core.Attributes;
using UnrealSharp.Interop;
using UnrealSharp.Core.Marshallers;

namespace UnrealSharp.UCode;

/// <summary>
/// A simple jump pad that launches characters into the air
/// </summary>
[UClass(ClassFlags.Abstract), GeneratedType("SideScrollingJumpPad", "UnrealSharp.UCode.SideScrollingJumpPad")]
public partial class ASideScrollingJumpPad : UnrealSharp.Engine.AActor
{
    static readonly IntPtr NativeClassPtr;
    static ASideScrollingJumpPad()
    {
        NativeClassPtr = UCoreUObjectExporter.CallGetNativeClassFromName(typeof(ASideScrollingJumpPad).GetAssemblyName(), "UnrealSharp.UCode", "SideScrollingJumpPad");
        IntPtr Box_NativeProperty = FPropertyExporter.CallGetNativePropertyFromName(NativeClassPtr, "Box");
        Box_Offset = FPropertyExporter.CallGetPropertyOffset(Box_NativeProperty);
        IntPtr ZStrength_NativeProperty = FPropertyExporter.CallGetNativePropertyFromName(NativeClassPtr, "ZStrength");
        ZStrength_Offset = FPropertyExporter.CallGetPropertyOffset(ZStrength_NativeProperty);
        BeginOverlap_NativeFunction = UClassExporter.CallGetNativeFunctionFromClassAndName(NativeClassPtr, "BeginOverlap");
        BeginOverlap_ParamsSize = UFunctionExporter.CallGetNativeFunctionParamsSize(BeginOverlap_NativeFunction);
        BeginOverlap_OverlappedActor_Offset = FPropertyExporter.CallGetPropertyOffsetFromName(BeginOverlap_NativeFunction, "OverlappedActor");
        BeginOverlap_OtherActor_Offset = FPropertyExporter.CallGetPropertyOffsetFromName(BeginOverlap_NativeFunction, "OtherActor");
    }
    
    static int Box_Offset;
    
    /// <summary>
    /// Jump pad bounding box
    /// </summary>
    public UnrealSharp.Engine.UBoxComponent Box
    {
        get
        {
            return ObjectMarshaller<UnrealSharp.Engine.UBoxComponent>.FromNative(IntPtr.Add(NativeObject, Box_Offset), 0);
        }
    }
    
    
    static int ZStrength_Offset;
    
    /// <summary>
    /// Vertical velocity to set the character to when they use the jump pad
    /// </summary>
    protected float ZStrength
    {
        get
        {
            return BlittableMarshaller<float>.FromNative(IntPtr.Add(NativeObject, ZStrength_Offset), 0);
        }
    }
    
    // BeginOverlap
    static IntPtr BeginOverlap_NativeFunction;
    static int BeginOverlap_ParamsSize;
    static int BeginOverlap_OverlappedActor_Offset;
    static int BeginOverlap_OtherActor_Offset;
    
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
    
    
}