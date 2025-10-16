using UnrealSharp.Attributes;
using UnrealSharp.Core.Attributes;
using UnrealSharp.Interop;
using UnrealSharp.Core.Marshallers;

namespace UnrealSharp.UCode;

[UClass(ClassFlags.Abstract), GeneratedType("CombatCheckpointVolume", "UnrealSharp.UCode.CombatCheckpointVolume")]
public partial class ACombatCheckpointVolume : UnrealSharp.Engine.AActor
{
    static readonly IntPtr NativeClassPtr;
    static ACombatCheckpointVolume()
    {
        NativeClassPtr = UCoreUObjectExporter.CallGetNativeClassFromName(typeof(ACombatCheckpointVolume).GetAssemblyName(), "UnrealSharp.UCode", "CombatCheckpointVolume");
        IntPtr Box_NativeProperty = FPropertyExporter.CallGetNativePropertyFromName(NativeClassPtr, "Box");
        Box_Offset = FPropertyExporter.CallGetPropertyOffset(Box_NativeProperty);
        OnOverlap_NativeFunction = UClassExporter.CallGetNativeFunctionFromClassAndName(NativeClassPtr, "OnOverlap");
        OnOverlap_ParamsSize = UFunctionExporter.CallGetNativeFunctionParamsSize(OnOverlap_NativeFunction);
        OnOverlap_OverlappedComponent_Offset = FPropertyExporter.CallGetPropertyOffsetFromName(OnOverlap_NativeFunction, "OverlappedComponent");
        OnOverlap_OtherActor_Offset = FPropertyExporter.CallGetPropertyOffsetFromName(OnOverlap_NativeFunction, "OtherActor");
        OnOverlap_OtherComp_Offset = FPropertyExporter.CallGetPropertyOffsetFromName(OnOverlap_NativeFunction, "OtherComp");
        OnOverlap_OtherBodyIndex_Offset = FPropertyExporter.CallGetPropertyOffsetFromName(OnOverlap_NativeFunction, "OtherBodyIndex");
        OnOverlap_bFromSweep_Offset = FPropertyExporter.CallGetPropertyOffsetFromName(OnOverlap_NativeFunction, "bFromSweep");
        OnOverlap_SweepResult_Offset = FPropertyExporter.CallGetPropertyOffsetFromName(OnOverlap_NativeFunction, "SweepResult");
    }
    
    static int Box_Offset;
    
    /// <summary>
    /// Collision box volume
    /// </summary>
    public UnrealSharp.Engine.UBoxComponent Box
    {
        get
        {
            return ObjectMarshaller<UnrealSharp.Engine.UBoxComponent>.FromNative(IntPtr.Add(NativeObject, Box_Offset), 0);
        }
    }
    
    // OnOverlap
    static IntPtr OnOverlap_NativeFunction;
    static int OnOverlap_ParamsSize;
    static int OnOverlap_OverlappedComponent_Offset;
    static int OnOverlap_OtherActor_Offset;
    static int OnOverlap_OtherComp_Offset;
    static int OnOverlap_OtherBodyIndex_Offset;
    static int OnOverlap_bFromSweep_Offset;
    static int OnOverlap_SweepResult_Offset;
    
    /// <summary>
    /// Handles overlaps with the box volume
    /// </summary>
    [UFunction, GeneratedType("OnOverlap", "UnrealSharp.UCode.OnOverlap")]
    protected void OnOverlap(UnrealSharp.Engine.UPrimitiveComponent overlappedComponent, UnrealSharp.Engine.AActor otherActor, UnrealSharp.Engine.UPrimitiveComponent otherComp, int otherBodyIndex, bool fromSweep, UnrealSharp.Engine.FHitResult sweepResult)
    {
        unsafe
        {
            byte* paramsBufferAllocation = stackalloc byte[OnOverlap_ParamsSize];
            nint paramsBuffer = (nint) paramsBufferAllocation;
            UFunctionExporter.CallInitializeFunctionParams(OnOverlap_NativeFunction, paramsBuffer);
            ObjectMarshaller<UnrealSharp.Engine.UPrimitiveComponent>.ToNative(IntPtr.Add(paramsBuffer, OnOverlap_OverlappedComponent_Offset), 0, overlappedComponent);
            ObjectMarshaller<UnrealSharp.Engine.AActor>.ToNative(IntPtr.Add(paramsBuffer, OnOverlap_OtherActor_Offset), 0, otherActor);
            ObjectMarshaller<UnrealSharp.Engine.UPrimitiveComponent>.ToNative(IntPtr.Add(paramsBuffer, OnOverlap_OtherComp_Offset), 0, otherComp);
            BlittableMarshaller<int>.ToNative(IntPtr.Add(paramsBuffer, OnOverlap_OtherBodyIndex_Offset), 0, otherBodyIndex);
            BoolMarshaller.ToNative(IntPtr.Add(paramsBuffer, OnOverlap_bFromSweep_Offset), 0, fromSweep);
            StructMarshaller<UnrealSharp.Engine.FHitResult>.ToNative(IntPtr.Add(paramsBuffer, OnOverlap_SweepResult_Offset), 0, sweepResult);
            
            UObjectExporter.CallInvokeNativeFunctionOutParms(NativeObject, OnOverlap_NativeFunction, paramsBuffer, IntPtr.Zero);
            
            
        }
    }
    
    
}