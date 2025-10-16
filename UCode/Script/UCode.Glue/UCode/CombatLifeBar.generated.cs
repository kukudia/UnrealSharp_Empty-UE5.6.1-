using UnrealSharp.Attributes;
using UnrealSharp.Core.Attributes;
using UnrealSharp.Interop;
using UnrealSharp.Core.Marshallers;

namespace UnrealSharp.UCode;

/// <summary>
/// A basic life bar user widget.
/// </summary>
[UClass(ClassFlags.Abstract), GeneratedType("CombatLifeBar", "UnrealSharp.UCode.CombatLifeBar")]
public partial class UCombatLifeBar : UnrealSharp.UMG.UUserWidget
{
    static readonly IntPtr NativeClassPtr;
    static UCombatLifeBar()
    {
        NativeClassPtr = UCoreUObjectExporter.CallGetNativeClassFromName(typeof(UCombatLifeBar).GetAssemblyName(), "UnrealSharp.UCode", "CombatLifeBar");
        IntPtr SetLifePercentage_NativeFunction = UClassExporter.CallGetNativeFunctionFromClassAndName(NativeClassPtr, "SetLifePercentage");
        SetLifePercentage_ParamsSize = UFunctionExporter.CallGetNativeFunctionParamsSize(SetLifePercentage_NativeFunction);
        SetLifePercentage_Percent_Offset = FPropertyExporter.CallGetPropertyOffsetFromName(SetLifePercentage_NativeFunction, "Percent");
        IntPtr SetBarColor_NativeFunction = UClassExporter.CallGetNativeFunctionFromClassAndName(NativeClassPtr, "SetBarColor");
        SetBarColor_ParamsSize = UFunctionExporter.CallGetNativeFunctionParamsSize(SetBarColor_NativeFunction);
        SetBarColor_Color_Offset = FPropertyExporter.CallGetPropertyOffsetFromName(SetBarColor_NativeFunction, "Color");
    }
    // SetLifePercentage
    IntPtr SetLifePercentage_InstanceFunction;
    static int SetLifePercentage_ParamsSize;
    static int SetLifePercentage_Percent_Offset;
    
    /// <summary>
    /// Sets the life bar to the provided 0-1 percentage value
    /// </summary>
    [UFunction(FunctionFlags.BlueprintEvent), GeneratedType("SetLifePercentage", "UnrealSharp.UCode.SetLifePercentage")]
    public virtual void SetLifePercentage(float percent)
    {
        if (SetLifePercentage_InstanceFunction == IntPtr.Zero)
        {
            SetLifePercentage_InstanceFunction = UClassExporter.CallGetNativeFunctionFromInstanceAndName(NativeObject, "SetLifePercentage");
        }
        if (!UFunctionExporter.IsFunctionImplemented(SetLifePercentage_InstanceFunction))
        {
            throw new System.NotImplementedException("Tried calling CombatLifeBar.SetLifePercentage which is not implemented in C# or Blueprint!");
        }
        unsafe
        {
            byte* paramsBufferAllocation = stackalloc byte[SetLifePercentage_ParamsSize];
            nint paramsBuffer = (nint) paramsBufferAllocation;
            BlittableMarshaller<float>.ToNative(IntPtr.Add(paramsBuffer, SetLifePercentage_Percent_Offset), 0, percent);
            
            UObjectExporter.CallInvokeNativeFunction(NativeObject, SetLifePercentage_InstanceFunction, paramsBuffer, IntPtr.Zero);
            
        }
    }
    
    // Hide implementation function from Intellisense
    [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
    protected virtual void SetLifePercentage_Implementation(float percent)
    {
    }
    void Invoke_SetLifePercentage(IntPtr buffer, IntPtr returnBuffer)
    {
        unsafe
        {
            float percent =  BlittableMarshaller<float>.FromNative(IntPtr.Add(buffer, SetLifePercentage_Percent_Offset), 0);
            SetLifePercentage_Implementation(percent);
        }
    }
    
    // SetBarColor
    IntPtr SetBarColor_InstanceFunction;
    static int SetBarColor_ParamsSize;
    static int SetBarColor_Color_Offset;
    
    /// <summary>
    /// Sets the life bar fill color
    /// </summary>
    [UFunction(FunctionFlags.BlueprintEvent), GeneratedType("SetBarColor", "UnrealSharp.UCode.SetBarColor")]
    public virtual void SetBarColor(UnrealSharp.CoreUObject.FLinearColor color)
    {
        if (SetBarColor_InstanceFunction == IntPtr.Zero)
        {
            SetBarColor_InstanceFunction = UClassExporter.CallGetNativeFunctionFromInstanceAndName(NativeObject, "SetBarColor");
        }
        if (!UFunctionExporter.IsFunctionImplemented(SetBarColor_InstanceFunction))
        {
            throw new System.NotImplementedException("Tried calling CombatLifeBar.SetBarColor which is not implemented in C# or Blueprint!");
        }
        unsafe
        {
            byte* paramsBufferAllocation = stackalloc byte[SetBarColor_ParamsSize];
            nint paramsBuffer = (nint) paramsBufferAllocation;
            UFunctionExporter.CallInitializeFunctionParams(SetBarColor_InstanceFunction, paramsBuffer);
            StructMarshaller<UnrealSharp.CoreUObject.FLinearColor>.ToNative(IntPtr.Add(paramsBuffer, SetBarColor_Color_Offset), 0, color);
            
            UObjectExporter.CallInvokeNativeFunction(NativeObject, SetBarColor_InstanceFunction, paramsBuffer, IntPtr.Zero);
            
        }
    }
    
    // Hide implementation function from Intellisense
    [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
    protected virtual void SetBarColor_Implementation(UnrealSharp.CoreUObject.FLinearColor color)
    {
    }
    void Invoke_SetBarColor(IntPtr buffer, IntPtr returnBuffer)
    {
        unsafe
        {
            UnrealSharp.CoreUObject.FLinearColor color =  StructMarshaller<UnrealSharp.CoreUObject.FLinearColor>.FromNative(IntPtr.Add(buffer, SetBarColor_Color_Offset), 0);
            SetBarColor_Implementation(color);
        }
    }
    
    
}