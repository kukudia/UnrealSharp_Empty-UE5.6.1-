using UnrealSharp.Attributes;
using UnrealSharp.Core.Attributes;
using UnrealSharp.Interop;
using UnrealSharp.Core.Marshallers;

namespace UnrealSharp.UCode;

[UInterface, GeneratedType("CombatActivatable", "UnrealSharp.UCode.CombatActivatable")]
public partial interface ICombatActivatable
{
    
    static ICombatActivatable Wrap(UnrealSharp.CoreUObject.UObject obj)
    {
        return new ICombatActivatableWrapper(obj);
    }
    /// <summary>
    /// Toggles the Interactable Actor
    /// </summary>
    [UFunction, GeneratedType("ToggleInteraction", "UnrealSharp.UCode.ToggleInteraction")]
    public void ToggleInteraction(UnrealSharp.Engine.AActor activationInstigator);
    /// <summary>
    /// Activates the Interactable Actor
    /// </summary>
    [UFunction, GeneratedType("ActivateInteraction", "UnrealSharp.UCode.ActivateInteraction")]
    public void ActivateInteraction(UnrealSharp.Engine.AActor activationInstigator);
    /// <summary>
    /// Deactivates the Interactable Actor
    /// </summary>
    [UFunction, GeneratedType("DeactivateInteraction", "UnrealSharp.UCode.DeactivateInteraction")]
    public void DeactivateInteraction(UnrealSharp.Engine.AActor activationInstigator);
}

internal sealed class ICombatActivatableWrapper : ICombatActivatable, UnrealSharp.CoreUObject.IScriptInterface
{
    public UnrealSharp.CoreUObject.UObject Object { get; }
    private IntPtr NativeObject => Object.NativeObject;
    
    internal ICombatActivatableWrapper(UnrealSharp.CoreUObject.UObject obj)
    {
        Object = obj;
    }
    static readonly IntPtr NativeClassPtr;
    static ICombatActivatableWrapper()
    {
        NativeClassPtr = UCoreUObjectExporter.CallGetNativeClassFromName(typeof(ICombatActivatable).GetAssemblyName(), "UnrealSharp.UCode", "CombatActivatable");
        ToggleInteraction_NativeFunction = UClassExporter.CallGetNativeFunctionFromClassAndName(NativeClassPtr, "ToggleInteraction");
        ToggleInteraction_ParamsSize = UFunctionExporter.CallGetNativeFunctionParamsSize(ToggleInteraction_NativeFunction);
        ToggleInteraction_ActivationInstigator_Offset = FPropertyExporter.CallGetPropertyOffsetFromName(ToggleInteraction_NativeFunction, "ActivationInstigator");
        ActivateInteraction_NativeFunction = UClassExporter.CallGetNativeFunctionFromClassAndName(NativeClassPtr, "ActivateInteraction");
        ActivateInteraction_ParamsSize = UFunctionExporter.CallGetNativeFunctionParamsSize(ActivateInteraction_NativeFunction);
        ActivateInteraction_ActivationInstigator_Offset = FPropertyExporter.CallGetPropertyOffsetFromName(ActivateInteraction_NativeFunction, "ActivationInstigator");
        DeactivateInteraction_NativeFunction = UClassExporter.CallGetNativeFunctionFromClassAndName(NativeClassPtr, "DeactivateInteraction");
        DeactivateInteraction_ParamsSize = UFunctionExporter.CallGetNativeFunctionParamsSize(DeactivateInteraction_NativeFunction);
        DeactivateInteraction_ActivationInstigator_Offset = FPropertyExporter.CallGetPropertyOffsetFromName(DeactivateInteraction_NativeFunction, "ActivationInstigator");
    }
    // ToggleInteraction
    static IntPtr ToggleInteraction_NativeFunction;
    static int ToggleInteraction_ParamsSize;
    static int ToggleInteraction_ActivationInstigator_Offset;
    
    /// <summary>
    /// Toggles the Interactable Actor
    /// </summary>
    [UFunction, GeneratedType("ToggleInteraction", "UnrealSharp.UCode.ToggleInteraction")]
    public void ToggleInteraction(UnrealSharp.Engine.AActor activationInstigator)
    {
        unsafe
        {
            byte* paramsBufferAllocation = stackalloc byte[ToggleInteraction_ParamsSize];
            nint paramsBuffer = (nint) paramsBufferAllocation;
            ObjectMarshaller<UnrealSharp.Engine.AActor>.ToNative(IntPtr.Add(paramsBuffer, ToggleInteraction_ActivationInstigator_Offset), 0, activationInstigator);
            
            UObjectExporter.CallInvokeNativeFunction(NativeObject, ToggleInteraction_NativeFunction, paramsBuffer, IntPtr.Zero);
            
        }
    }
    
    // ActivateInteraction
    static IntPtr ActivateInteraction_NativeFunction;
    static int ActivateInteraction_ParamsSize;
    static int ActivateInteraction_ActivationInstigator_Offset;
    
    /// <summary>
    /// Activates the Interactable Actor
    /// </summary>
    [UFunction, GeneratedType("ActivateInteraction", "UnrealSharp.UCode.ActivateInteraction")]
    public void ActivateInteraction(UnrealSharp.Engine.AActor activationInstigator)
    {
        unsafe
        {
            byte* paramsBufferAllocation = stackalloc byte[ActivateInteraction_ParamsSize];
            nint paramsBuffer = (nint) paramsBufferAllocation;
            ObjectMarshaller<UnrealSharp.Engine.AActor>.ToNative(IntPtr.Add(paramsBuffer, ActivateInteraction_ActivationInstigator_Offset), 0, activationInstigator);
            
            UObjectExporter.CallInvokeNativeFunction(NativeObject, ActivateInteraction_NativeFunction, paramsBuffer, IntPtr.Zero);
            
        }
    }
    
    // DeactivateInteraction
    static IntPtr DeactivateInteraction_NativeFunction;
    static int DeactivateInteraction_ParamsSize;
    static int DeactivateInteraction_ActivationInstigator_Offset;
    
    /// <summary>
    /// Deactivates the Interactable Actor
    /// </summary>
    [UFunction, GeneratedType("DeactivateInteraction", "UnrealSharp.UCode.DeactivateInteraction")]
    public void DeactivateInteraction(UnrealSharp.Engine.AActor activationInstigator)
    {
        unsafe
        {
            byte* paramsBufferAllocation = stackalloc byte[DeactivateInteraction_ParamsSize];
            nint paramsBuffer = (nint) paramsBufferAllocation;
            ObjectMarshaller<UnrealSharp.Engine.AActor>.ToNative(IntPtr.Add(paramsBuffer, DeactivateInteraction_ActivationInstigator_Offset), 0, activationInstigator);
            
            UObjectExporter.CallInvokeNativeFunction(NativeObject, DeactivateInteraction_NativeFunction, paramsBuffer, IntPtr.Zero);
            
        }
    }
    
}

public static class ICombatActivatableMarshaller
{
    public static void ToNative(IntPtr nativeBuffer, int arrayIndex, ICombatActivatable obj)
    {
        UnrealSharp.CoreUObject.ScriptInterfaceMarshaller<ICombatActivatable>.ToNative(nativeBuffer, arrayIndex, obj);
    }
    
    public static ICombatActivatable FromNative(IntPtr nativeBuffer, int arrayIndex)
    {
        return UnrealSharp.CoreUObject.ScriptInterfaceMarshaller<ICombatActivatable>.FromNative(nativeBuffer, arrayIndex);
    }
}