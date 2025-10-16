using UnrealSharp.Attributes;
using UnrealSharp.Core.Attributes;
using UnrealSharp.Interop;
using UnrealSharp.Core.Marshallers;

namespace UnrealSharp.UCode;

[UInterface, GeneratedType("CombatDamageable", "UnrealSharp.UCode.CombatDamageable")]
public partial interface ICombatDamageable
{
    
    static ICombatDamageable Wrap(UnrealSharp.CoreUObject.UObject obj)
    {
        return new ICombatDamageableWrapper(obj);
    }
    /// <summary>
    /// Handles damage and knockback events
    /// </summary>
    [UFunction, GeneratedType("ApplyDamage", "UnrealSharp.UCode.ApplyDamage")]
    public void ApplyDamage(float damage, UnrealSharp.Engine.AActor damageCauser, UnrealSharp.CoreUObject.FVector damageLocation, UnrealSharp.CoreUObject.FVector damageImpulse);
    /// <summary>
    /// Handles death events
    /// </summary>
    [UFunction, GeneratedType("HandleDeath", "UnrealSharp.UCode.HandleDeath")]
    public void HandleDeath();
    /// <summary>
    /// Handles healing events
    /// </summary>
    [UFunction, GeneratedType("ApplyHealing", "UnrealSharp.UCode.ApplyHealing")]
    public void ApplyHealing(float healing, UnrealSharp.Engine.AActor healer);
}

internal sealed class ICombatDamageableWrapper : ICombatDamageable, UnrealSharp.CoreUObject.IScriptInterface
{
    public UnrealSharp.CoreUObject.UObject Object { get; }
    private IntPtr NativeObject => Object.NativeObject;
    
    internal ICombatDamageableWrapper(UnrealSharp.CoreUObject.UObject obj)
    {
        Object = obj;
    }
    static readonly IntPtr NativeClassPtr;
    static ICombatDamageableWrapper()
    {
        NativeClassPtr = UCoreUObjectExporter.CallGetNativeClassFromName(typeof(ICombatDamageable).GetAssemblyName(), "UnrealSharp.UCode", "CombatDamageable");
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
    
}

public static class ICombatDamageableMarshaller
{
    public static void ToNative(IntPtr nativeBuffer, int arrayIndex, ICombatDamageable obj)
    {
        UnrealSharp.CoreUObject.ScriptInterfaceMarshaller<ICombatDamageable>.ToNative(nativeBuffer, arrayIndex, obj);
    }
    
    public static ICombatDamageable FromNative(IntPtr nativeBuffer, int arrayIndex)
    {
        return UnrealSharp.CoreUObject.ScriptInterfaceMarshaller<ICombatDamageable>.FromNative(nativeBuffer, arrayIndex);
    }
}