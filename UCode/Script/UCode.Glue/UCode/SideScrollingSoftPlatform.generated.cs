using UnrealSharp.Attributes;
using UnrealSharp.Core.Attributes;
using UnrealSharp.Interop;
using UnrealSharp.Core.Marshallers;

namespace UnrealSharp.UCode;

/// <summary>
/// A side scrolling game platform that the character can jump or drop through.
/// </summary>
[UClass(ClassFlags.Abstract), GeneratedType("SideScrollingSoftPlatform", "UnrealSharp.UCode.SideScrollingSoftPlatform")]
public partial class ASideScrollingSoftPlatform : UnrealSharp.Engine.AActor
{
    static readonly IntPtr NativeClassPtr;
    static ASideScrollingSoftPlatform()
    {
        NativeClassPtr = UCoreUObjectExporter.CallGetNativeClassFromName(typeof(ASideScrollingSoftPlatform).GetAssemblyName(), "UnrealSharp.UCode", "SideScrollingSoftPlatform");
        IntPtr Root_NativeProperty = FPropertyExporter.CallGetNativePropertyFromName(NativeClassPtr, "Root");
        Root_Offset = FPropertyExporter.CallGetPropertyOffset(Root_NativeProperty);
        IntPtr Mesh_NativeProperty = FPropertyExporter.CallGetNativePropertyFromName(NativeClassPtr, "Mesh");
        Mesh_Offset = FPropertyExporter.CallGetPropertyOffset(Mesh_NativeProperty);
        IntPtr CollisionCheckBox_NativeProperty = FPropertyExporter.CallGetNativePropertyFromName(NativeClassPtr, "CollisionCheckBox");
        CollisionCheckBox_Offset = FPropertyExporter.CallGetPropertyOffset(CollisionCheckBox_NativeProperty);
        OnSoftCollisionOverlap_NativeFunction = UClassExporter.CallGetNativeFunctionFromClassAndName(NativeClassPtr, "OnSoftCollisionOverlap");
        OnSoftCollisionOverlap_ParamsSize = UFunctionExporter.CallGetNativeFunctionParamsSize(OnSoftCollisionOverlap_NativeFunction);
        OnSoftCollisionOverlap_OverlappedComponent_Offset = FPropertyExporter.CallGetPropertyOffsetFromName(OnSoftCollisionOverlap_NativeFunction, "OverlappedComponent");
        OnSoftCollisionOverlap_OtherActor_Offset = FPropertyExporter.CallGetPropertyOffsetFromName(OnSoftCollisionOverlap_NativeFunction, "OtherActor");
        OnSoftCollisionOverlap_OtherComp_Offset = FPropertyExporter.CallGetPropertyOffsetFromName(OnSoftCollisionOverlap_NativeFunction, "OtherComp");
        OnSoftCollisionOverlap_OtherBodyIndex_Offset = FPropertyExporter.CallGetPropertyOffsetFromName(OnSoftCollisionOverlap_NativeFunction, "OtherBodyIndex");
        OnSoftCollisionOverlap_bFromSweep_Offset = FPropertyExporter.CallGetPropertyOffsetFromName(OnSoftCollisionOverlap_NativeFunction, "bFromSweep");
        OnSoftCollisionOverlap_SweepResult_Offset = FPropertyExporter.CallGetPropertyOffsetFromName(OnSoftCollisionOverlap_NativeFunction, "SweepResult");
    }
    
    static int Root_Offset;
    
    /// <summary>
    /// Root component
    /// </summary>
    public UnrealSharp.Engine.USceneComponent Root
    {
        get
        {
            return ObjectMarshaller<UnrealSharp.Engine.USceneComponent>.FromNative(IntPtr.Add(NativeObject, Root_Offset), 0);
        }
    }
    
    
    static int Mesh_Offset;
    
    /// <summary>
    /// Platform mesh. The part we collide against and see
    /// </summary>
    public UnrealSharp.Engine.UStaticMeshComponent Mesh
    {
        get
        {
            return ObjectMarshaller<UnrealSharp.Engine.UStaticMeshComponent>.FromNative(IntPtr.Add(NativeObject, Mesh_Offset), 0);
        }
    }
    
    
    static int CollisionCheckBox_Offset;
    
    /// <summary>
    /// Collision volume that toggles soft collision on the character when they're below the platform.
    /// </summary>
    public UnrealSharp.Engine.UBoxComponent CollisionCheckBox
    {
        get
        {
            return ObjectMarshaller<UnrealSharp.Engine.UBoxComponent>.FromNative(IntPtr.Add(NativeObject, CollisionCheckBox_Offset), 0);
        }
    }
    
    // OnSoftCollisionOverlap
    static IntPtr OnSoftCollisionOverlap_NativeFunction;
    static int OnSoftCollisionOverlap_ParamsSize;
    static int OnSoftCollisionOverlap_OverlappedComponent_Offset;
    static int OnSoftCollisionOverlap_OtherActor_Offset;
    static int OnSoftCollisionOverlap_OtherComp_Offset;
    static int OnSoftCollisionOverlap_OtherBodyIndex_Offset;
    static int OnSoftCollisionOverlap_bFromSweep_Offset;
    static int OnSoftCollisionOverlap_SweepResult_Offset;
    
    /// <summary>
    /// Handles soft collision check box overlaps
    /// </summary>
    [UFunction, GeneratedType("OnSoftCollisionOverlap", "UnrealSharp.UCode.OnSoftCollisionOverlap")]
    protected void OnSoftCollisionOverlap(UnrealSharp.Engine.UPrimitiveComponent overlappedComponent, UnrealSharp.Engine.AActor otherActor, UnrealSharp.Engine.UPrimitiveComponent otherComp, int otherBodyIndex, bool fromSweep, UnrealSharp.Engine.FHitResult sweepResult)
    {
        unsafe
        {
            byte* paramsBufferAllocation = stackalloc byte[OnSoftCollisionOverlap_ParamsSize];
            nint paramsBuffer = (nint) paramsBufferAllocation;
            UFunctionExporter.CallInitializeFunctionParams(OnSoftCollisionOverlap_NativeFunction, paramsBuffer);
            ObjectMarshaller<UnrealSharp.Engine.UPrimitiveComponent>.ToNative(IntPtr.Add(paramsBuffer, OnSoftCollisionOverlap_OverlappedComponent_Offset), 0, overlappedComponent);
            ObjectMarshaller<UnrealSharp.Engine.AActor>.ToNative(IntPtr.Add(paramsBuffer, OnSoftCollisionOverlap_OtherActor_Offset), 0, otherActor);
            ObjectMarshaller<UnrealSharp.Engine.UPrimitiveComponent>.ToNative(IntPtr.Add(paramsBuffer, OnSoftCollisionOverlap_OtherComp_Offset), 0, otherComp);
            BlittableMarshaller<int>.ToNative(IntPtr.Add(paramsBuffer, OnSoftCollisionOverlap_OtherBodyIndex_Offset), 0, otherBodyIndex);
            BoolMarshaller.ToNative(IntPtr.Add(paramsBuffer, OnSoftCollisionOverlap_bFromSweep_Offset), 0, fromSweep);
            StructMarshaller<UnrealSharp.Engine.FHitResult>.ToNative(IntPtr.Add(paramsBuffer, OnSoftCollisionOverlap_SweepResult_Offset), 0, sweepResult);
            
            UObjectExporter.CallInvokeNativeFunctionOutParms(NativeObject, OnSoftCollisionOverlap_NativeFunction, paramsBuffer, IntPtr.Zero);
            
            
        }
    }
    
    
}