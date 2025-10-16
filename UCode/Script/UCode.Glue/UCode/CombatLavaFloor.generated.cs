using UnrealSharp.Attributes;
using UnrealSharp.Core.Attributes;
using UnrealSharp.Interop;
using UnrealSharp.Core.Marshallers;

namespace UnrealSharp.UCode;

/// <summary>
/// A basic actor that applies damage on contact through the ICombatDamageable interface.
/// </summary>
[UClass(ClassFlags.Abstract), GeneratedType("CombatLavaFloor", "UnrealSharp.UCode.CombatLavaFloor")]
public partial class ACombatLavaFloor : UnrealSharp.Engine.AActor
{
    static readonly IntPtr NativeClassPtr;
    static ACombatLavaFloor()
    {
        NativeClassPtr = UCoreUObjectExporter.CallGetNativeClassFromName(typeof(ACombatLavaFloor).GetAssemblyName(), "UnrealSharp.UCode", "CombatLavaFloor");
        IntPtr Mesh_NativeProperty = FPropertyExporter.CallGetNativePropertyFromName(NativeClassPtr, "Mesh");
        Mesh_Offset = FPropertyExporter.CallGetPropertyOffset(Mesh_NativeProperty);
        IntPtr Damage_NativeProperty = FPropertyExporter.CallGetNativePropertyFromName(NativeClassPtr, "Damage");
        Damage_Offset = FPropertyExporter.CallGetPropertyOffset(Damage_NativeProperty);
        OnFloorHit_NativeFunction = UClassExporter.CallGetNativeFunctionFromClassAndName(NativeClassPtr, "OnFloorHit");
        OnFloorHit_ParamsSize = UFunctionExporter.CallGetNativeFunctionParamsSize(OnFloorHit_NativeFunction);
        OnFloorHit_HitComponent_Offset = FPropertyExporter.CallGetPropertyOffsetFromName(OnFloorHit_NativeFunction, "HitComponent");
        OnFloorHit_OtherActor_Offset = FPropertyExporter.CallGetPropertyOffsetFromName(OnFloorHit_NativeFunction, "OtherActor");
        OnFloorHit_OtherComp_Offset = FPropertyExporter.CallGetPropertyOffsetFromName(OnFloorHit_NativeFunction, "OtherComp");
        OnFloorHit_NormalImpulse_Offset = FPropertyExporter.CallGetPropertyOffsetFromName(OnFloorHit_NativeFunction, "NormalImpulse");
        OnFloorHit_Hit_Offset = FPropertyExporter.CallGetPropertyOffsetFromName(OnFloorHit_NativeFunction, "Hit");
    }
    
    static int Mesh_Offset;
    
    /// <summary>
    /// Floor mesh
    /// </summary>
    public UnrealSharp.Engine.UStaticMeshComponent Mesh
    {
        get
        {
            return ObjectMarshaller<UnrealSharp.Engine.UStaticMeshComponent>.FromNative(IntPtr.Add(NativeObject, Mesh_Offset), 0);
        }
    }
    
    
    static int Damage_Offset;
    
    /// <summary>
    /// Amount of damage to deal on contact
    /// </summary>
    protected float Damage
    {
        get
        {
            return BlittableMarshaller<float>.FromNative(IntPtr.Add(NativeObject, Damage_Offset), 0);
        }
    }
    
    // OnFloorHit
    static IntPtr OnFloorHit_NativeFunction;
    static int OnFloorHit_ParamsSize;
    static int OnFloorHit_HitComponent_Offset;
    static int OnFloorHit_OtherActor_Offset;
    static int OnFloorHit_OtherComp_Offset;
    static int OnFloorHit_NormalImpulse_Offset;
    static int OnFloorHit_Hit_Offset;
    
    /// <summary>
    /// Blocking hit handler
    /// </summary>
    [UFunction, GeneratedType("OnFloorHit", "UnrealSharp.UCode.OnFloorHit")]
    protected void OnFloorHit(UnrealSharp.Engine.UPrimitiveComponent hitComponent, UnrealSharp.Engine.AActor otherActor, UnrealSharp.Engine.UPrimitiveComponent otherComp, UnrealSharp.CoreUObject.FVector normalImpulse, UnrealSharp.Engine.FHitResult hit)
    {
        unsafe
        {
            byte* paramsBufferAllocation = stackalloc byte[OnFloorHit_ParamsSize];
            nint paramsBuffer = (nint) paramsBufferAllocation;
            UFunctionExporter.CallInitializeFunctionParams(OnFloorHit_NativeFunction, paramsBuffer);
            ObjectMarshaller<UnrealSharp.Engine.UPrimitiveComponent>.ToNative(IntPtr.Add(paramsBuffer, OnFloorHit_HitComponent_Offset), 0, hitComponent);
            ObjectMarshaller<UnrealSharp.Engine.AActor>.ToNative(IntPtr.Add(paramsBuffer, OnFloorHit_OtherActor_Offset), 0, otherActor);
            ObjectMarshaller<UnrealSharp.Engine.UPrimitiveComponent>.ToNative(IntPtr.Add(paramsBuffer, OnFloorHit_OtherComp_Offset), 0, otherComp);
            BlittableMarshaller<UnrealSharp.CoreUObject.FVector>.ToNative(IntPtr.Add(paramsBuffer, OnFloorHit_NormalImpulse_Offset), 0, normalImpulse);
            StructMarshaller<UnrealSharp.Engine.FHitResult>.ToNative(IntPtr.Add(paramsBuffer, OnFloorHit_Hit_Offset), 0, hit);
            
            UObjectExporter.CallInvokeNativeFunctionOutParms(NativeObject, OnFloorHit_NativeFunction, paramsBuffer, IntPtr.Zero);
            
            
        }
    }
    
    
}