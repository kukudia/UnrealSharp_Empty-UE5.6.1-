using UnrealSharp.Attributes;
using UnrealSharp.Core.Attributes;
using UnrealSharp.Interop;
using UnrealSharp.Core.Marshallers;

namespace UnrealSharp.UCode;

/// <summary>
/// StateTree task to change a Character's ground speed
/// </summary>
[UStruct, GeneratedType("StateTreeSetCharacterSpeedTask", "UnrealSharp.UCode.StateTreeSetCharacterSpeedTask")]
public partial struct FStateTreeSetCharacterSpeedTask : MarshalledStruct<FStateTreeSetCharacterSpeedTask>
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
    
    // TaskEnabled
    
    static byte bTaskEnabled_FieldMask;
    static int bTaskEnabled_Offset;
    /// <summary>
    /// True if the node is Enabled (i.e. not explicitly disabled in the asset).
    /// </summary>
    public bool TaskEnabled;
    
    // TransitionHandlingPriority
    
    static int TransitionHandlingPriority_Offset;
    public UnrealSharp.StateTreeModule.EStateTreeTransitionPriority TransitionHandlingPriority;
    
    // ConsideredForCompletion
    
    static byte bConsideredForCompletion_FieldMask;
    static int bConsideredForCompletion_Offset;
    /// <summary>
    /// True if the task is considered for completion.
    /// False if the task runs in the background without affecting the state completion.
    /// </summary>
    public bool ConsideredForCompletion;
    
    // CanEditConsideredForCompletion
    
    static byte bCanEditConsideredForCompletion_FieldMask;
    static int bCanEditConsideredForCompletion_Offset;
    /// <summary>
    /// True if the user can edit bConsideredForCompletion in the editor.
    /// </summary>
    public bool CanEditConsideredForCompletion;
    
    
    static readonly IntPtr NativeClassPtr;
    public static IntPtr GetNativeClassPtr() => NativeClassPtr;
    public static readonly int NativeDataSize;
    public static int GetNativeDataSize() => NativeDataSize;
    static FStateTreeSetCharacterSpeedTask()
    {
        NativeClassPtr = UCoreUObjectExporter.CallGetNativeStructFromName(typeof(FStateTreeSetCharacterSpeedTask).GetAssemblyName(), "UnrealSharp.UCode", "StateTreeSetCharacterSpeedTask");
        IntPtr Name_NativeProperty = FPropertyExporter.CallGetNativePropertyFromName(NativeClassPtr, "Name");
        Name_Offset = FPropertyExporter.CallGetPropertyOffset(Name_NativeProperty);
        IntPtr BindingsBatch_NativeProperty = FPropertyExporter.CallGetNativePropertyFromName(NativeClassPtr, "BindingsBatch");
        BindingsBatch_Offset = FPropertyExporter.CallGetPropertyOffset(BindingsBatch_NativeProperty);
        IntPtr InstanceTemplateIndex_NativeProperty = FPropertyExporter.CallGetNativePropertyFromName(NativeClassPtr, "InstanceTemplateIndex");
        InstanceTemplateIndex_Offset = FPropertyExporter.CallGetPropertyOffset(InstanceTemplateIndex_NativeProperty);
        IntPtr InstanceDataHandle_NativeProperty = FPropertyExporter.CallGetNativePropertyFromName(NativeClassPtr, "InstanceDataHandle");
        InstanceDataHandle_Offset = FPropertyExporter.CallGetPropertyOffset(InstanceDataHandle_NativeProperty);
        bTaskEnabled_FieldMask = FPropertyExporter.CallGetBoolPropertyFieldMaskFromName(NativeClassPtr, "bTaskEnabled");
        IntPtr bTaskEnabled_NativeProperty = FPropertyExporter.CallGetNativePropertyFromName(NativeClassPtr, "bTaskEnabled");
        bTaskEnabled_Offset = FPropertyExporter.CallGetPropertyOffset(bTaskEnabled_NativeProperty);
        IntPtr TransitionHandlingPriority_NativeProperty = FPropertyExporter.CallGetNativePropertyFromName(NativeClassPtr, "TransitionHandlingPriority");
        TransitionHandlingPriority_Offset = FPropertyExporter.CallGetPropertyOffset(TransitionHandlingPriority_NativeProperty);
        #if WITH_EDITOR
        bConsideredForCompletion_FieldMask = FPropertyExporter.CallGetBoolPropertyFieldMaskFromName(NativeClassPtr, "bConsideredForCompletion");
        IntPtr bConsideredForCompletion_NativeProperty = FPropertyExporter.CallGetNativePropertyFromName(NativeClassPtr, "bConsideredForCompletion");
        bConsideredForCompletion_Offset = FPropertyExporter.CallGetPropertyOffset(bConsideredForCompletion_NativeProperty);
        #endif
        #if WITH_EDITOR
        bCanEditConsideredForCompletion_FieldMask = FPropertyExporter.CallGetBoolPropertyFieldMaskFromName(NativeClassPtr, "bCanEditConsideredForCompletion");
        IntPtr bCanEditConsideredForCompletion_NativeProperty = FPropertyExporter.CallGetNativePropertyFromName(NativeClassPtr, "bCanEditConsideredForCompletion");
        bCanEditConsideredForCompletion_Offset = FPropertyExporter.CallGetPropertyOffset(bCanEditConsideredForCompletion_NativeProperty);
        #endif
        NativeDataSize = UScriptStructExporter.CallGetNativeStructSize(NativeClassPtr);
    }
    
    
    [System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
    public FStateTreeSetCharacterSpeedTask(IntPtr InNativeStruct)
    {
        unsafe
        {
            Name = BlittableMarshaller<FName>.FromNative(IntPtr.Add(InNativeStruct, Name_Offset), 0);
            BindingsBatch = StructMarshaller<UnrealSharp.StateTreeModule.FStateTreeIndex16>.FromNative(IntPtr.Add(InNativeStruct, BindingsBatch_Offset), 0);
            InstanceTemplateIndex = StructMarshaller<UnrealSharp.StateTreeModule.FStateTreeIndex16>.FromNative(IntPtr.Add(InNativeStruct, InstanceTemplateIndex_Offset), 0);
            InstanceDataHandle = StructMarshaller<UnrealSharp.StateTreeModule.FStateTreeDataHandle>.FromNative(IntPtr.Add(InNativeStruct, InstanceDataHandle_Offset), 0);
            TaskEnabled = BitfieldBoolMarshaller.FromNative(IntPtr.Add(InNativeStruct, bTaskEnabled_Offset), bTaskEnabled_FieldMask);
            TransitionHandlingPriority = EnumMarshaller<UnrealSharp.StateTreeModule.EStateTreeTransitionPriority>.FromNative(IntPtr.Add(InNativeStruct, TransitionHandlingPriority_Offset), 0);
            #if WITH_EDITOR
            ConsideredForCompletion = BitfieldBoolMarshaller.FromNative(IntPtr.Add(InNativeStruct, bConsideredForCompletion_Offset), bConsideredForCompletion_FieldMask);
            #endif
            #if WITH_EDITOR
            CanEditConsideredForCompletion = BitfieldBoolMarshaller.FromNative(IntPtr.Add(InNativeStruct, bCanEditConsideredForCompletion_Offset), bCanEditConsideredForCompletion_FieldMask);
            #endif
        }
    }
    
    public static FStateTreeSetCharacterSpeedTask FromNative(IntPtr buffer) => new FStateTreeSetCharacterSpeedTask(buffer);
    
    public void ToNative(IntPtr buffer)
    {
        unsafe
        {
            BlittableMarshaller<FName>.ToNative(IntPtr.Add(buffer, Name_Offset), 0, Name);
            StructMarshaller<UnrealSharp.StateTreeModule.FStateTreeIndex16>.ToNative(IntPtr.Add(buffer, BindingsBatch_Offset), 0, BindingsBatch);
            StructMarshaller<UnrealSharp.StateTreeModule.FStateTreeIndex16>.ToNative(IntPtr.Add(buffer, InstanceTemplateIndex_Offset), 0, InstanceTemplateIndex);
            StructMarshaller<UnrealSharp.StateTreeModule.FStateTreeDataHandle>.ToNative(IntPtr.Add(buffer, InstanceDataHandle_Offset), 0, InstanceDataHandle);
            BitfieldBoolMarshaller.ToNative(IntPtr.Add(buffer, bTaskEnabled_Offset), bTaskEnabled_FieldMask, TaskEnabled);
            EnumMarshaller<UnrealSharp.StateTreeModule.EStateTreeTransitionPriority>.ToNative(IntPtr.Add(buffer, TransitionHandlingPriority_Offset), 0, TransitionHandlingPriority);
            #if WITH_EDITOR
            BitfieldBoolMarshaller.ToNative(IntPtr.Add(buffer, bConsideredForCompletion_Offset), bConsideredForCompletion_FieldMask, ConsideredForCompletion);
            #endif
            #if WITH_EDITOR
            BitfieldBoolMarshaller.ToNative(IntPtr.Add(buffer, bCanEditConsideredForCompletion_Offset), bCanEditConsideredForCompletion_FieldMask, CanEditConsideredForCompletion);
            #endif
        }
    }
}

public static class FStateTreeSetCharacterSpeedTaskMarshaller
{
    public static FStateTreeSetCharacterSpeedTask FromNative(IntPtr nativeBuffer, int arrayIndex)
    {
        return new FStateTreeSetCharacterSpeedTask(nativeBuffer + (arrayIndex * GetNativeDataSize()));
    }
    
    public static void ToNative(IntPtr nativeBuffer, int arrayIndex, FStateTreeSetCharacterSpeedTask obj)
    {
        obj.ToNative(nativeBuffer + (arrayIndex * GetNativeDataSize()));
    }
    
    public static int GetNativeDataSize()
    {
        return FStateTreeSetCharacterSpeedTask.NativeDataSize;
    }
}