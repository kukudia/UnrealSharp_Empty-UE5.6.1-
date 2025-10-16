using UnrealSharp.Attributes;
using UnrealSharp.Core.Attributes;
using UnrealSharp.Interop;
using UnrealSharp.Core.Marshallers;

namespace UnrealSharp.UCode;

[UInterface, GeneratedType("CombatAttacker", "UnrealSharp.UCode.CombatAttacker")]
public partial interface ICombatAttacker
{
    
    static ICombatAttacker Wrap(UnrealSharp.CoreUObject.UObject obj)
    {
        return new ICombatAttackerWrapper(obj);
    }
    /// <summary>
    /// Performs an attack's collision check. Usually called from a montage's AnimNotify
    /// </summary>
    [UFunction, GeneratedType("DoAttackTrace", "UnrealSharp.UCode.DoAttackTrace")]
    public void DoAttackTrace(FName damageSourceBone);
    /// <summary>
    /// Performs a combo attack's check to continue the string. Usually called from a montage's AnimNotify
    /// </summary>
    [UFunction, GeneratedType("CheckCombo", "UnrealSharp.UCode.CheckCombo")]
    public void CheckCombo();
    /// <summary>
    /// Performs a charged attack's check to loop the charge animation. Usually called from a montage's AnimNotify
    /// </summary>
    [UFunction, GeneratedType("CheckChargedAttack", "UnrealSharp.UCode.CheckChargedAttack")]
    public void CheckChargedAttack();
}

internal sealed class ICombatAttackerWrapper : ICombatAttacker, UnrealSharp.CoreUObject.IScriptInterface
{
    public UnrealSharp.CoreUObject.UObject Object { get; }
    private IntPtr NativeObject => Object.NativeObject;
    
    internal ICombatAttackerWrapper(UnrealSharp.CoreUObject.UObject obj)
    {
        Object = obj;
    }
    static readonly IntPtr NativeClassPtr;
    static ICombatAttackerWrapper()
    {
        NativeClassPtr = UCoreUObjectExporter.CallGetNativeClassFromName(typeof(ICombatAttacker).GetAssemblyName(), "UnrealSharp.UCode", "CombatAttacker");
        DoAttackTrace_NativeFunction = UClassExporter.CallGetNativeFunctionFromClassAndName(NativeClassPtr, "DoAttackTrace");
        DoAttackTrace_ParamsSize = UFunctionExporter.CallGetNativeFunctionParamsSize(DoAttackTrace_NativeFunction);
        DoAttackTrace_DamageSourceBone_Offset = FPropertyExporter.CallGetPropertyOffsetFromName(DoAttackTrace_NativeFunction, "DamageSourceBone");
        CheckCombo_NativeFunction = UClassExporter.CallGetNativeFunctionFromClassAndName(NativeClassPtr, "CheckCombo");
        CheckChargedAttack_NativeFunction = UClassExporter.CallGetNativeFunctionFromClassAndName(NativeClassPtr, "CheckChargedAttack");
    }
    // DoAttackTrace
    static IntPtr DoAttackTrace_NativeFunction;
    static int DoAttackTrace_ParamsSize;
    static int DoAttackTrace_DamageSourceBone_Offset;
    
    /// <summary>
    /// Performs an attack's collision check. Usually called from a montage's AnimNotify
    /// </summary>
    [UFunction, GeneratedType("DoAttackTrace", "UnrealSharp.UCode.DoAttackTrace")]
    public void DoAttackTrace(FName damageSourceBone)
    {
        unsafe
        {
            byte* paramsBufferAllocation = stackalloc byte[DoAttackTrace_ParamsSize];
            nint paramsBuffer = (nint) paramsBufferAllocation;
            BlittableMarshaller<FName>.ToNative(IntPtr.Add(paramsBuffer, DoAttackTrace_DamageSourceBone_Offset), 0, damageSourceBone);
            
            UObjectExporter.CallInvokeNativeFunction(NativeObject, DoAttackTrace_NativeFunction, paramsBuffer, IntPtr.Zero);
            
        }
    }
    
    // CheckCombo
    static IntPtr CheckCombo_NativeFunction;
    
    /// <summary>
    /// Performs a combo attack's check to continue the string. Usually called from a montage's AnimNotify
    /// </summary>
    [UFunction, GeneratedType("CheckCombo", "UnrealSharp.UCode.CheckCombo")]
    public void CheckCombo()
    {
        unsafe
        {
            UObjectExporter.CallInvokeNativeFunction(NativeObject, CheckCombo_NativeFunction, IntPtr.Zero, IntPtr.Zero);
        }
    }
    
    // CheckChargedAttack
    static IntPtr CheckChargedAttack_NativeFunction;
    
    /// <summary>
    /// Performs a charged attack's check to loop the charge animation. Usually called from a montage's AnimNotify
    /// </summary>
    [UFunction, GeneratedType("CheckChargedAttack", "UnrealSharp.UCode.CheckChargedAttack")]
    public void CheckChargedAttack()
    {
        unsafe
        {
            UObjectExporter.CallInvokeNativeFunction(NativeObject, CheckChargedAttack_NativeFunction, IntPtr.Zero, IntPtr.Zero);
        }
    }
    
}

public static class ICombatAttackerMarshaller
{
    public static void ToNative(IntPtr nativeBuffer, int arrayIndex, ICombatAttacker obj)
    {
        UnrealSharp.CoreUObject.ScriptInterfaceMarshaller<ICombatAttacker>.ToNative(nativeBuffer, arrayIndex, obj);
    }
    
    public static ICombatAttacker FromNative(IntPtr nativeBuffer, int arrayIndex)
    {
        return UnrealSharp.CoreUObject.ScriptInterfaceMarshaller<ICombatAttacker>.FromNative(nativeBuffer, arrayIndex);
    }
}