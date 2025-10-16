using UnrealSharp.Attributes;
using UnrealSharp.Core.Attributes;
using UnrealSharp.Interop;
using UnrealSharp.Core.Marshallers;

namespace UnrealSharp.UCode;

/// <summary>
/// A simple invincible combat training dummy
/// </summary>
[UClass(ClassFlags.Abstract), GeneratedType("CombatDummy", "UnrealSharp.UCode.CombatDummy")]
public partial class ACombatDummy : UnrealSharp.Engine.AActor, UnrealSharp.UCode.ICombatDamageable
{
    static readonly IntPtr NativeClassPtr;
    static ACombatDummy()
    {
        NativeClassPtr = UCoreUObjectExporter.CallGetNativeClassFromName(typeof(ACombatDummy).GetAssemblyName(), "UnrealSharp.UCode", "CombatDummy");
        IntPtr Root_NativeProperty = FPropertyExporter.CallGetNativePropertyFromName(NativeClassPtr, "Root");
        Root_Offset = FPropertyExporter.CallGetPropertyOffset(Root_NativeProperty);
        IntPtr BasePlate_NativeProperty = FPropertyExporter.CallGetNativePropertyFromName(NativeClassPtr, "BasePlate");
        BasePlate_Offset = FPropertyExporter.CallGetPropertyOffset(BasePlate_NativeProperty);
        IntPtr Dummy_NativeProperty = FPropertyExporter.CallGetNativePropertyFromName(NativeClassPtr, "Dummy");
        Dummy_Offset = FPropertyExporter.CallGetPropertyOffset(Dummy_NativeProperty);
        IntPtr PhysicsConstraint_NativeProperty = FPropertyExporter.CallGetNativePropertyFromName(NativeClassPtr, "PhysicsConstraint");
        PhysicsConstraint_Offset = FPropertyExporter.CallGetPropertyOffset(PhysicsConstraint_NativeProperty);
        ApplyDamage_NativeFunction = UClassExporter.CallGetNativeFunctionFromClassAndName(NativeClassPtr, "ApplyDamage");
        ApplyDamage_ParamsSize = UFunctionExporter.CallGetNativeFunctionParamsSize(ApplyDamage_NativeFunction);
        ApplyDamage_Damage_Offset = FPropertyExporter.CallGetPropertyOffsetFromName(ApplyDamage_NativeFunction, "Damage");
        ApplyDamage_DamageCauser_Offset = FPropertyExporter.CallGetPropertyOffsetFromName(ApplyDamage_NativeFunction, "DamageCauser");
        ApplyDamage_DamageLocation_Offset = FPropertyExporter.CallGetPropertyOffsetFromName(ApplyDamage_NativeFunction, "DamageLocation");
        ApplyDamage_DamageImpulse_Offset = FPropertyExporter.CallGetPropertyOffsetFromName(ApplyDamage_NativeFunction, "DamageImpulse");
        HandleDeath_NativeFunction = UClassExporter.CallGetNativeFunctionFromClassAndName(NativeClassPtr, "HandleDeath");
        ApplyHealing_NativeFunction = UClassExporter.CallGetNativeFunctionFromClassAndName(NativeClassPtr, "ApplyHealing");
        ApplyHealing_ParamsSize = UFunctionExporter.CallGetNativeFunctionParamsSize(ApplyHealing_NativeFunction);
        ApplyHealing_Healing_Offset = FPropertyExporter.CallGetPropertyOffsetFromName(ApplyHealing_NativeFunction, "Healing");
        ApplyHealing_Healer_Offset = FPropertyExporter.CallGetPropertyOffsetFromName(ApplyHealing_NativeFunction, "Healer");
        IntPtr BP_OnDummyDamaged_NativeFunction = UClassExporter.CallGetNativeFunctionFromClassAndName(NativeClassPtr, "BP_OnDummyDamaged");
        BP_OnDummyDamaged_ParamsSize = UFunctionExporter.CallGetNativeFunctionParamsSize(BP_OnDummyDamaged_NativeFunction);
        BP_OnDummyDamaged_Location_Offset = FPropertyExporter.CallGetPropertyOffsetFromName(BP_OnDummyDamaged_NativeFunction, "Location");
        BP_OnDummyDamaged_Direction_Offset = FPropertyExporter.CallGetPropertyOffsetFromName(BP_OnDummyDamaged_NativeFunction, "Direction");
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
    
    
    static int BasePlate_Offset;
    
    /// <summary>
    /// Static base plate
    /// </summary>
    public UnrealSharp.Engine.UStaticMeshComponent BasePlate
    {
        get
        {
            return ObjectMarshaller<UnrealSharp.Engine.UStaticMeshComponent>.FromNative(IntPtr.Add(NativeObject, BasePlate_Offset), 0);
        }
    }
    
    
    static int Dummy_Offset;
    
    /// <summary>
    /// Physics enabled dummy mesh
    /// </summary>
    public UnrealSharp.Engine.UStaticMeshComponent Dummy
    {
        get
        {
            return ObjectMarshaller<UnrealSharp.Engine.UStaticMeshComponent>.FromNative(IntPtr.Add(NativeObject, Dummy_Offset), 0);
        }
    }
    
    
    static int PhysicsConstraint_Offset;
    
    /// <summary>
    /// Physics constraint holding the dummy and base plate together
    /// </summary>
    public UnrealSharp.Engine.UPhysicsConstraintComponent PhysicsConstraint
    {
        get
        {
            return ObjectMarshaller<UnrealSharp.Engine.UPhysicsConstraintComponent>.FromNative(IntPtr.Add(NativeObject, PhysicsConstraint_Offset), 0);
        }
    }
    
    // ApplyDamage
    static IntPtr ApplyDamage_NativeFunction;
    static int ApplyDamage_ParamsSize;
    static int ApplyDamage_Damage_Offset;
    static int ApplyDamage_DamageCauser_Offset;
    static int ApplyDamage_DamageLocation_Offset;
    static int ApplyDamage_DamageImpulse_Offset;
    
    /// <summary>
    /// Handles damage and knockback events
    /// </summary>
    [UFunction, GeneratedType("ApplyDamage", "UnrealSharp.UCode.ApplyDamage")]
    public void ApplyDamage(float damage, UnrealSharp.Engine.AActor damageCauser, UnrealSharp.CoreUObject.FVector damageLocation, UnrealSharp.CoreUObject.FVector damageImpulse)
    {
        unsafe
        {
            byte* paramsBufferAllocation = stackalloc byte[ApplyDamage_ParamsSize];
            nint paramsBuffer = (nint) paramsBufferAllocation;
            BlittableMarshaller<float>.ToNative(IntPtr.Add(paramsBuffer, ApplyDamage_Damage_Offset), 0, damage);
            ObjectMarshaller<UnrealSharp.Engine.AActor>.ToNative(IntPtr.Add(paramsBuffer, ApplyDamage_DamageCauser_Offset), 0, damageCauser);
            BlittableMarshaller<UnrealSharp.CoreUObject.FVector>.ToNative(IntPtr.Add(paramsBuffer, ApplyDamage_DamageLocation_Offset), 0, damageLocation);
            BlittableMarshaller<UnrealSharp.CoreUObject.FVector>.ToNative(IntPtr.Add(paramsBuffer, ApplyDamage_DamageImpulse_Offset), 0, damageImpulse);
            
            UObjectExporter.CallInvokeNativeFunctionOutParms(NativeObject, ApplyDamage_NativeFunction, paramsBuffer, IntPtr.Zero);
            
            
        }
    }
    
    // HandleDeath
    static IntPtr HandleDeath_NativeFunction;
    
    /// <summary>
    /// Handles death events
    /// </summary>
    [UFunction, GeneratedType("HandleDeath", "UnrealSharp.UCode.HandleDeath")]
    public void HandleDeath()
    {
        unsafe
        {
            UObjectExporter.CallInvokeNativeFunction(NativeObject, HandleDeath_NativeFunction, IntPtr.Zero, IntPtr.Zero);
        }
    }
    
    // ApplyHealing
    static IntPtr ApplyHealing_NativeFunction;
    static int ApplyHealing_ParamsSize;
    static int ApplyHealing_Healing_Offset;
    static int ApplyHealing_Healer_Offset;
    
    /// <summary>
    /// Handles healing events
    /// </summary>
    [UFunction, GeneratedType("ApplyHealing", "UnrealSharp.UCode.ApplyHealing")]
    public void ApplyHealing(float healing, UnrealSharp.Engine.AActor healer)
    {
        unsafe
        {
            byte* paramsBufferAllocation = stackalloc byte[ApplyHealing_ParamsSize];
            nint paramsBuffer = (nint) paramsBufferAllocation;
            BlittableMarshaller<float>.ToNative(IntPtr.Add(paramsBuffer, ApplyHealing_Healing_Offset), 0, healing);
            ObjectMarshaller<UnrealSharp.Engine.AActor>.ToNative(IntPtr.Add(paramsBuffer, ApplyHealing_Healer_Offset), 0, healer);
            
            UObjectExporter.CallInvokeNativeFunction(NativeObject, ApplyHealing_NativeFunction, paramsBuffer, IntPtr.Zero);
            
        }
    }
    
    // BP_OnDummyDamaged
    IntPtr BP_OnDummyDamaged_InstanceFunction;
    static int BP_OnDummyDamaged_ParamsSize;
    static int BP_OnDummyDamaged_Location_Offset;
    static int BP_OnDummyDamaged_Direction_Offset;
    
    /// <summary>
    /// Blueprint handle to apply damage effects
    /// </summary>
    [UFunction(FunctionFlags.BlueprintEvent), GeneratedType("BP_OnDummyDamaged", "UnrealSharp.UCode.BP_OnDummyDamaged")]
    protected virtual void OnDummyDamaged(UnrealSharp.CoreUObject.FVector location, UnrealSharp.CoreUObject.FVector direction)
    {
        if (BP_OnDummyDamaged_InstanceFunction == IntPtr.Zero)
        {
            BP_OnDummyDamaged_InstanceFunction = UClassExporter.CallGetNativeFunctionFromInstanceAndName(NativeObject, "BP_OnDummyDamaged");
        }
        if (!UFunctionExporter.IsFunctionImplemented(BP_OnDummyDamaged_InstanceFunction))
        {
            throw new System.NotImplementedException("Tried calling CombatDummy.OnDummyDamaged which is not implemented in C# or Blueprint!");
        }
        unsafe
        {
            byte* paramsBufferAllocation = stackalloc byte[BP_OnDummyDamaged_ParamsSize];
            nint paramsBuffer = (nint) paramsBufferAllocation;
            BlittableMarshaller<UnrealSharp.CoreUObject.FVector>.ToNative(IntPtr.Add(paramsBuffer, BP_OnDummyDamaged_Location_Offset), 0, location);
            BlittableMarshaller<UnrealSharp.CoreUObject.FVector>.ToNative(IntPtr.Add(paramsBuffer, BP_OnDummyDamaged_Direction_Offset), 0, direction);
            
            UObjectExporter.CallInvokeNativeFunctionOutParms(NativeObject, BP_OnDummyDamaged_InstanceFunction, paramsBuffer, IntPtr.Zero);
            
            
        }
    }
    
    // Hide implementation function from Intellisense
    [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
    protected virtual void OnDummyDamaged_Implementation(UnrealSharp.CoreUObject.FVector location, UnrealSharp.CoreUObject.FVector direction)
    {
    }
    void Invoke_BP_OnDummyDamaged(IntPtr buffer, IntPtr returnBuffer)
    {
        unsafe
        {
            UnrealSharp.CoreUObject.FVector location =  BlittableMarshaller<UnrealSharp.CoreUObject.FVector>.FromNative(IntPtr.Add(buffer, BP_OnDummyDamaged_Location_Offset), 0);
            UnrealSharp.CoreUObject.FVector direction =  BlittableMarshaller<UnrealSharp.CoreUObject.FVector>.FromNative(IntPtr.Add(buffer, BP_OnDummyDamaged_Direction_Offset), 0);
            OnDummyDamaged_Implementation(location, direction);
        }
    }
    
    
}