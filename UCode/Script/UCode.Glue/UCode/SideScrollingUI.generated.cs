using UnrealSharp.Attributes;
using UnrealSharp.Core.Attributes;
using UnrealSharp.Interop;
using UnrealSharp.Core.Marshallers;

namespace UnrealSharp.UCode;

/// <summary>
/// Simple Side Scrolling game UI
/// Displays and manages a pickup counter
/// </summary>
[UClass(ClassFlags.Abstract), GeneratedType("SideScrollingUI", "UnrealSharp.UCode.SideScrollingUI")]
public partial class USideScrollingUI : UnrealSharp.UMG.UUserWidget
{
    static readonly IntPtr NativeClassPtr;
    static USideScrollingUI()
    {
        NativeClassPtr = UCoreUObjectExporter.CallGetNativeClassFromName(typeof(USideScrollingUI).GetAssemblyName(), "UnrealSharp.UCode", "SideScrollingUI");
        IntPtr UpdatePickups_NativeFunction = UClassExporter.CallGetNativeFunctionFromClassAndName(NativeClassPtr, "UpdatePickups");
        UpdatePickups_ParamsSize = UFunctionExporter.CallGetNativeFunctionParamsSize(UpdatePickups_NativeFunction);
        UpdatePickups_Amount_Offset = FPropertyExporter.CallGetPropertyOffsetFromName(UpdatePickups_NativeFunction, "Amount");
    }
    // UpdatePickups
    IntPtr UpdatePickups_InstanceFunction;
    static int UpdatePickups_ParamsSize;
    static int UpdatePickups_Amount_Offset;
    
    /// <summary>
    /// Update the widget's pickup counter
    /// </summary>
    [UFunction(FunctionFlags.BlueprintEvent), GeneratedType("UpdatePickups", "UnrealSharp.UCode.UpdatePickups")]
    public virtual void UpdatePickups(int amount)
    {
        if (UpdatePickups_InstanceFunction == IntPtr.Zero)
        {
            UpdatePickups_InstanceFunction = UClassExporter.CallGetNativeFunctionFromInstanceAndName(NativeObject, "UpdatePickups");
        }
        if (!UFunctionExporter.IsFunctionImplemented(UpdatePickups_InstanceFunction))
        {
            throw new System.NotImplementedException("Tried calling SideScrollingUI.UpdatePickups which is not implemented in C# or Blueprint!");
        }
        unsafe
        {
            byte* paramsBufferAllocation = stackalloc byte[UpdatePickups_ParamsSize];
            nint paramsBuffer = (nint) paramsBufferAllocation;
            BlittableMarshaller<int>.ToNative(IntPtr.Add(paramsBuffer, UpdatePickups_Amount_Offset), 0, amount);
            
            UObjectExporter.CallInvokeNativeFunction(NativeObject, UpdatePickups_InstanceFunction, paramsBuffer, IntPtr.Zero);
            
        }
    }
    
    // Hide implementation function from Intellisense
    [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
    protected virtual void UpdatePickups_Implementation(int amount)
    {
    }
    void Invoke_UpdatePickups(IntPtr buffer, IntPtr returnBuffer)
    {
        unsafe
        {
            int amount =  BlittableMarshaller<int>.FromNative(IntPtr.Add(buffer, UpdatePickups_Amount_Offset), 0);
            UpdatePickups_Implementation(amount);
        }
    }
    
    
}