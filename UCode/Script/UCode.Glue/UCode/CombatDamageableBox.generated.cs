using UnrealSharp.Attributes;
using UnrealSharp.Core.Attributes;
using UnrealSharp.Interop;
using UnrealSharp.Core.Marshallers;

namespace UnrealSharp.UCode;

/// <summary>
/// A simple physics box that reacts to damage through the ICombatDamageable interface
/// </summary>
[UClass(ClassFlags.Abstract), GeneratedType("CombatDamageableBox", "UnrealSharp.UCode.CombatDamageableBox")]
public partial class ACombatDamageableBox : UnrealSharp.Engine.AActor, UnrealSharp.UCode.ICombatDamageable
{
    static readonly IntPtr NativeClassPtr;
    static ACombatDamageableBox()
    {
        NativeClassPtr = UCoreUObjectExporter.CallGetNativeClassFromName(typeof(ACombatDamageableBox).GetAssemblyName(), "UnrealSharp.UCode", "CombatDamageableBox");
        IntPtr Mesh_NativeProperty = FPropertyExporter.CallGetNativePropertyFromName(NativeClassPtr, "Mesh");
        Mesh_Offset = FPropertyExporter.CallGetPropertyOffset(Mesh_NativeProperty);
        IntPtr CurrentHP_NativeProperty = FPropertyExporter.CallGetNativePropertyFromName(NativeClassPtr, "CurrentHP");
        CurrentHP_Offset = FPropertyExporter.CallGetPropertyOffset(CurrentHP_NativeProperty);
        IntPtr DeathDelayTime_NativeProperty = FPropertyExporter.CallGetNativePropertyFromName(NativeClassPtr, "DeathDelayTime");
        DeathDelayTime_Offset = FPropertyExporter.CallGetPropertyOffset(DeathDelayTime_NativeProperty);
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
        IntPtr OnBoxDamaged_NativeFunction = UClassExporter.CallGetNativeFunctionFromClassAndName(NativeClassPtr, "OnBoxDamaged");
        OnBoxDamaged_ParamsSize = UFunctionExporter.CallGetNativeFunctionParamsSize(OnBoxDamaged_NativeFunction);
        OnBoxDamaged_DamageLocation_Offset = FPropertyExporter.CallGetPropertyOffsetFromName(OnBoxDamaged_NativeFunction, "DamageLocation");
        OnBoxDamaged_DamageImpulse_Offset = FPropertyExporter.CallGetPropertyOffsetFromName(OnBoxDamaged_NativeFunction, "DamageImpulse");
        IntPtr OnBoxDestroyed_NativeFunction = UClassExporter.CallGetNativeFunctionFromClassAndName(NativeClassPtr, "OnBoxDestroyed");
    }
    
    static int Mesh_Offset;
    
    /// <summary>
    /// Damageable box mesh
    /// </summary>
    public UnrealSharp.Engine.UStaticMeshComponent Mesh
    {
        get
        {
            return ObjectMarshaller<UnrealSharp.Engine.UStaticMeshComponent>.FromNative(IntPtr.Add(NativeObject, Mesh_Offset), 0);
        }
    }
    
    
    static int CurrentHP_Offset;
    
    /// <summary>
    /// Amount of HP this box starts with.
    /// </summary>
    protected float CurrentHP
    {
        get
        {
            return BlittableMarshaller<float>.FromNative(IntPtr.Add(NativeObject, CurrentHP_Offset), 0);
        }
    }
    
    
    static int DeathDelayTime_Offset;
    
    /// <summary>
    /// Time to wait before we remove this box from the level.
    /// </summary>
    protected float DeathDelayTime
    {
        get
        {
            return BlittableMarshaller<float>.FromNative(IntPtr.Add(NativeObject, DeathDelayTime_Offset), 0);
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
    
    // OnBoxDamaged
    IntPtr OnBoxDamaged_InstanceFunction;
    static int OnBoxDamaged_ParamsSize;
    static int OnBoxDamaged_DamageLocation_Offset;
    static int OnBoxDamaged_DamageImpulse_Offset;
    
    /// <summary>
    /// Blueprint damage handler for effect playback
    /// </summary>
    [UFunction(FunctionFlags.BlueprintEvent), GeneratedType("OnBoxDamaged", "UnrealSharp.UCode.OnBoxDamaged")]
    protected virtual void OnBoxDamaged(UnrealSharp.CoreUObject.FVector damageLocation, UnrealSharp.CoreUObject.FVector damageImpulse)
    {
        if (OnBoxDamaged_InstanceFunction == IntPtr.Zero)
        {
            OnBoxDamaged_InstanceFunction = UClassExporter.CallGetNativeFunctionFromInstanceAndName(NativeObject, "OnBoxDamaged");
        }
        if (!UFunctionExporter.IsFunctionImplemented(OnBoxDamaged_InstanceFunction))
        {
            throw new System.NotImplementedException("Tried calling CombatDamageableBox.OnBoxDamaged which is not implemented in C# or Blueprint!");
        }
        unsafe
        {
            byte* paramsBufferAllocation = stackalloc byte[OnBoxDamaged_ParamsSize];
            nint paramsBuffer = (nint) paramsBufferAllocation;
            BlittableMarshaller<UnrealSharp.CoreUObject.FVector>.ToNative(IntPtr.Add(paramsBuffer, OnBoxDamaged_DamageLocation_Offset), 0, damageLocation);
            BlittableMarshaller<UnrealSharp.CoreUObject.FVector>.ToNative(IntPtr.Add(paramsBuffer, OnBoxDamaged_DamageImpulse_Offset), 0, damageImpulse);
            
            UObjectExporter.CallInvokeNativeFunctionOutParms(NativeObject, OnBoxDamaged_InstanceFunction, paramsBuffer, IntPtr.Zero);
            
            
        }
    }
    
    // Hide implementation function from Intellisense
    [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
    protected virtual void OnBoxDamaged_Implementation(UnrealSharp.CoreUObject.FVector damageLocation, UnrealSharp.CoreUObject.FVector damageImpulse)
    {
    }
    void Invoke_OnBoxDamaged(IntPtr buffer, IntPtr returnBuffer)
    {
        unsafe
        {
            UnrealSharp.CoreUObject.FVector damageLocation =  BlittableMarshaller<UnrealSharp.CoreUObject.FVector>.FromNative(IntPtr.Add(buffer, OnBoxDamaged_DamageLocation_Offset), 0);
            UnrealSharp.CoreUObject.FVector damageImpulse =  BlittableMarshaller<UnrealSharp.CoreUObject.FVector>.FromNative(IntPtr.Add(buffer, OnBoxDamaged_DamageImpulse_Offset), 0);
            OnBoxDamaged_Implementation(damageLocation, damageImpulse);
        }
    }
    
    // OnBoxDestroyed
    IntPtr OnBoxDestroyed_InstanceFunction;
    
    /// <summary>
    /// Blueprint destruction handler for effect playback
    /// </summary>
    [UFunction(FunctionFlags.BlueprintEvent), GeneratedType("OnBoxDestroyed", "UnrealSharp.UCode.OnBoxDestroyed")]
    protected virtual void OnBoxDestroyed()
    {
        if (OnBoxDestroyed_InstanceFunction == IntPtr.Zero)
        {
            OnBoxDestroyed_InstanceFunction = UClassExporter.CallGetNativeFunctionFromInstanceAndName(NativeObject, "OnBoxDestroyed");
        }
        if (!UFunctionExporter.IsFunctionImplemented(OnBoxDestroyed_InstanceFunction))
        {
            throw new System.NotImplementedException("Tried calling CombatDamageableBox.OnBoxDestroyed which is not implemented in C# or Blueprint!");
        }
        unsafe
        {
            UObjectExporter.CallInvokeNativeFunction(NativeObject, OnBoxDestroyed_InstanceFunction, IntPtr.Zero, IntPtr.Zero);
        }
    }
    
    // Hide implementation function from Intellisense
    [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
    protected virtual void OnBoxDestroyed_Implementation()
    {
    }
    void Invoke_OnBoxDestroyed(IntPtr buffer, IntPtr returnBuffer)
    {
        unsafe
        {
            OnBoxDestroyed_Implementation();
        }
    }
    
    
}