using UnrealSharp.Attributes;
using UnrealSharp.Core.Attributes;
using UnrealSharp.Interop;
using UnrealSharp.Core.Marshallers;

namespace UnrealSharp.UCode;

/// <summary>
/// StateTree condition to check if the character is grounded
/// </summary>
[UStruct, GeneratedType("StateTreeCharacterGroundedCondition", "UnrealSharp.UCode.StateTreeCharacterGroundedCondition")]
public partial struct FStateTreeCharacterGroundedCondition : MarshalledStruct<FStateTreeCharacterGroundedCondition>
{
    // Name
    
    static int Name_Offset;
    /// <summary>
    /// Name of the node.
    /// </summary>
    public FName Name;
    
    // BindingsBatch
    
    static int BindingsBatch_Offset;
    /// <summary>
    /// Property binding copy batch handle.
    /// </summary>
    public UnrealSharp.StateTreeModule.FStateTreeIndex16 BindingsBatch;
    
    // InstanceTemplateIndex
    
    static int InstanceTemplateIndex_Offset;
    /// <summary>
    /// Index of template instance data for the node. Can point to Shared or Default instance data in StateTree depending on node type.
    /// </summary>
    public UnrealSharp.StateTreeModule.FStateTreeIndex16 InstanceTemplateIndex;
    
    // InstanceDataHandle
    
    static int InstanceDataHandle_Offset;
    /// <summary>
    /// Data handle to access the instance data.
    /// </summary>
    public UnrealSharp.StateTreeModule.FStateTreeDataHandle InstanceDataHandle;
    
    // Operand
    
    static int Operand_Offset;
    public UnrealSharp.StateTreeModule.EStateTreeExpressionOperand Operand;
    
    // DeltaIndent
    
    static int DeltaIndent_Offset;
    public sbyte DeltaIndent;
    
    // EvaluationMode
    
    static int EvaluationMode_Offset;
    public UnrealSharp.StateTreeModule.EStateTreeConditionEvaluationMode EvaluationMode;
    
    
    static readonly IntPtr NativeClassPtr;
    public static IntPtr GetNativeClassPtr() => NativeClassPtr;
    public static readonly int NativeDataSize;
    public static int GetNativeDataSize() => NativeDataSize;
    static FStateTreeCharacterGroundedCondition()
    {
        NativeClassPtr = UCoreUObjectExporter.CallGetNativeStructFromName(typeof(FStateTreeCharacterGroundedCondition).GetAssemblyName(), "UnrealSharp.UCode", "StateTreeCharacterGroundedCondition");
        IntPtr Name_NativeProperty = FPropertyExporter.CallGetNativePropertyFromName(NativeClassPtr, "Name");
        Name_Offset = FPropertyExporter.CallGetPropertyOffset(Name_NativeProperty);
        IntPtr BindingsBatch_NativeProperty = FPropertyExporter.CallGetNativePropertyFromName(NativeClassPtr, "BindingsBatch");
        BindingsBatch_Offset = FPropertyExporter.CallGetPropertyOffset(BindingsBatch_NativeProperty);
        IntPtr InstanceTemplateIndex_NativeProperty = FPropertyExporter.CallGetNativePropertyFromName(NativeClassPtr, "InstanceTemplateIndex");
        InstanceTemplateIndex_Offset = FPropertyExporter.CallGetPropertyOffset(InstanceTemplateIndex_NativeProperty);
        IntPtr InstanceDataHandle_NativeProperty = FPropertyExporter.CallGetNativePropertyFromName(NativeClassPtr, "InstanceDataHandle");
        InstanceDataHandle_Offset = FPropertyExporter.CallGetPropertyOffset(InstanceDataHandle_NativeProperty);
        IntPtr Operand_NativeProperty = FPropertyExporter.CallGetNativePropertyFromName(NativeClassPtr, "Operand");
        Operand_Offset = FPropertyExporter.CallGetPropertyOffset(Operand_NativeProperty);
        IntPtr DeltaIndent_NativeProperty = FPropertyExporter.CallGetNativePropertyFromName(NativeClassPtr, "DeltaIndent");
        DeltaIndent_Offset = FPropertyExporter.CallGetPropertyOffset(DeltaIndent_NativeProperty);
        IntPtr EvaluationMode_NativeProperty = FPropertyExporter.CallGetNativePropertyFromName(NativeClassPtr, "EvaluationMode");
        EvaluationMode_Offset = FPropertyExporter.CallGetPropertyOffset(EvaluationMode_NativeProperty);
        NativeDataSize = UScriptStructExporter.CallGetNativeStructSize(NativeClassPtr);
    }
    
    
    [System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
    public FStateTreeCharacterGroundedCondition(IntPtr InNativeStruct)
    {
        unsafe
        {
            Name = BlittableMarshaller<FName>.FromNative(IntPtr.Add(InNativeStruct, Name_Offset), 0);
            BindingsBatch = StructMarshaller<UnrealSharp.StateTreeModule.FStateTreeIndex16>.FromNative(IntPtr.Add(InNativeStruct, BindingsBatch_Offset), 0);
            InstanceTemplateIndex = StructMarshaller<UnrealSharp.StateTreeModule.FStateTreeIndex16>.FromNative(IntPtr.Add(InNativeStruct, InstanceTemplateIndex_Offset), 0);
            InstanceDataHandle = StructMarshaller<UnrealSharp.StateTreeModule.FStateTreeDataHandle>.FromNative(IntPtr.Add(InNativeStruct, InstanceDataHandle_Offset), 0);
            Operand = EnumMarshaller<UnrealSharp.StateTreeModule.EStateTreeExpressionOperand>.FromNative(IntPtr.Add(InNativeStruct, Operand_Offset), 0);
            DeltaIndent = BlittableMarshaller<sbyte>.FromNative(IntPtr.Add(InNativeStruct, DeltaIndent_Offset), 0);
            EvaluationMode = EnumMarshaller<UnrealSharp.StateTreeModule.EStateTreeConditionEvaluationMode>.FromNative(IntPtr.Add(InNativeStruct, EvaluationMode_Offset), 0);
        }
    }
    
    public static FStateTreeCharacterGroundedCondition FromNative(IntPtr buffer) => new FStateTreeCharacterGroundedCondition(buffer);
    
    public void ToNative(IntPtr buffer)
    {
        unsafe
        {
            BlittableMarshaller<FName>.ToNative(IntPtr.Add(buffer, Name_Offset), 0, Name);
            StructMarshaller<UnrealSharp.StateTreeModule.FStateTreeIndex16>.ToNative(IntPtr.Add(buffer, BindingsBatch_Offset), 0, BindingsBatch);
            StructMarshaller<UnrealSharp.StateTreeModule.FStateTreeIndex16>.ToNative(IntPtr.Add(buffer, InstanceTemplateIndex_Offset), 0, InstanceTemplateIndex);
            StructMarshaller<UnrealSharp.StateTreeModule.FStateTreeDataHandle>.ToNative(IntPtr.Add(buffer, InstanceDataHandle_Offset), 0, InstanceDataHandle);
            EnumMarshaller<UnrealSharp.StateTreeModule.EStateTreeExpressionOperand>.ToNative(IntPtr.Add(buffer, Operand_Offset), 0, Operand);
            BlittableMarshaller<sbyte>.ToNative(IntPtr.Add(buffer, DeltaIndent_Offset), 0, DeltaIndent);
            EnumMarshaller<UnrealSharp.StateTreeModule.EStateTreeConditionEvaluationMode>.ToNative(IntPtr.Add(buffer, EvaluationMode_Offset), 0, EvaluationMode);
        }
    }
}

public static class FStateTreeCharacterGroundedConditionMarshaller
{
    public static FStateTreeCharacterGroundedCondition FromNative(IntPtr nativeBuffer, int arrayIndex)
    {
        return new FStateTreeCharacterGroundedCondition(nativeBuffer + (arrayIndex * GetNativeDataSize()));
    }
    
    public static void ToNative(IntPtr nativeBuffer, int arrayIndex, FStateTreeCharacterGroundedCondition obj)
    {
        obj.ToNative(nativeBuffer + (arrayIndex * GetNativeDataSize()));
    }
    
    public static int GetNativeDataSize()
    {
        return FStateTreeCharacterGroundedCondition.NativeDataSize;
    }
}