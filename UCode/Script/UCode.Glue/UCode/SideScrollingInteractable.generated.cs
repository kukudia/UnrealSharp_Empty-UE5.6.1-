using UnrealSharp.Attributes;
using UnrealSharp.Core.Attributes;
using UnrealSharp.Interop;
using UnrealSharp.Core.Marshallers;

namespace UnrealSharp.UCode;

[UInterface, GeneratedType("SideScrollingInteractable", "UnrealSharp.UCode.SideScrollingInteractable")]
public partial interface ISideScrollingInteractable
{
    
    static ISideScrollingInteractable Wrap(UnrealSharp.CoreUObject.UObject obj)
    {
        return new ISideScrollingInteractableWrapper(obj);
    }
    /// <summary>
    /// Triggers an interaction by the provided Actor
    /// </summary>
    [UFunction, GeneratedType("Interaction", "UnrealSharp.UCode.Interaction")]
    public void Interaction(UnrealSharp.Engine.AActor interactor);
}

internal sealed class ISideScrollingInteractableWrapper : ISideScrollingInteractable, UnrealSharp.CoreUObject.IScriptInterface
{
    public UnrealSharp.CoreUObject.UObject Object { get; }
    private IntPtr NativeObject => Object.NativeObject;
    
    internal ISideScrollingInteractableWrapper(UnrealSharp.CoreUObject.UObject obj)
    {
        Object = obj;
    }
    static readonly IntPtr NativeClassPtr;
    static ISideScrollingInteractableWrapper()
    {
        NativeClassPtr = UCoreUObjectExporter.CallGetNativeClassFromName(typeof(ISideScrollingInteractable).GetAssemblyName(), "UnrealSharp.UCode", "SideScrollingInteractable");
        Interaction_NativeFunction = UClassExporter.CallGetNativeFunctionFromClassAndName(NativeClassPtr, "Interaction");
        Interaction_ParamsSize = UFunctionExporter.CallGetNativeFunctionParamsSize(Interaction_NativeFunction);
        Interaction_Interactor_Offset = FPropertyExporter.CallGetPropertyOffsetFromName(Interaction_NativeFunction, "Interactor");
    }
    // Interaction
    static IntPtr Interaction_NativeFunction;
    static int Interaction_ParamsSize;
    static int Interaction_Interactor_Offset;
    
    /// <summary>
    /// Triggers an interaction by the provided Actor
    /// </summary>
    [UFunction, GeneratedType("Interaction", "UnrealSharp.UCode.Interaction")]
    public void Interaction(UnrealSharp.Engine.AActor interactor)
    {
        unsafe
        {
            byte* paramsBufferAllocation = stackalloc byte[Interaction_ParamsSize];
            nint paramsBuffer = (nint) paramsBufferAllocation;
            ObjectMarshaller<UnrealSharp.Engine.AActor>.ToNative(IntPtr.Add(paramsBuffer, Interaction_Interactor_Offset), 0, interactor);
            
            UObjectExporter.CallInvokeNativeFunction(NativeObject, Interaction_NativeFunction, paramsBuffer, IntPtr.Zero);
            
        }
    }
    
}

public static class ISideScrollingInteractableMarshaller
{
    public static void ToNative(IntPtr nativeBuffer, int arrayIndex, ISideScrollingInteractable obj)
    {
        UnrealSharp.CoreUObject.ScriptInterfaceMarshaller<ISideScrollingInteractable>.ToNative(nativeBuffer, arrayIndex, obj);
    }
    
    public static ISideScrollingInteractable FromNative(IntPtr nativeBuffer, int arrayIndex)
    {
        return UnrealSharp.CoreUObject.ScriptInterfaceMarshaller<ISideScrollingInteractable>.FromNative(nativeBuffer, arrayIndex);
    }
}