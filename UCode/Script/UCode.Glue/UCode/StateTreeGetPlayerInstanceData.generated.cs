using UnrealSharp.Attributes;
using UnrealSharp.Core.Attributes;
using UnrealSharp.Interop;
using UnrealSharp.Core.Marshallers;

namespace UnrealSharp.UCode;

/// <summary>
/// Instance data for the FStateTreeGetPlayerTask task
/// </summary>
[UStruct, GeneratedType("StateTreeGetPlayerInstanceData", "UnrealSharp.UCode.StateTreeGetPlayerInstanceData")]
public partial struct FStateTreeGetPlayerInstanceData : MarshalledStruct<FStateTreeGetPlayerInstanceData>
{
    // NPC
    
    static int NPC_Offset;
    /// <summary>
    /// NPC owning this task
    /// </summary>
    public UnrealSharp.Engine.APawn NPC;
    
    // Controller
    
    static int Controller_Offset;
    /// <summary>
    /// Holds the found player pawn
    /// </summary>
    public UnrealSharp.AIModule.AAIController Controller;
    
    // TargetPlayer
    
    static int TargetPlayer_Offset;
    /// <summary>
    /// Holds the found player pawn
    /// </summary>
    public UnrealSharp.Engine.APawn TargetPlayer;
    
    // ValidTarget
    
    static int bValidTarget_Offset;
    /// <summary>
    /// Is the pawn close enough to be considered a valid target?
    /// </summary>
    public bool ValidTarget;
    
    // RangeMax
    
    static int RangeMax_Offset;
    /// <summary>
    /// Max distance to be considered a valid target
    /// </summary>
    public float RangeMax;
    
    
    static readonly IntPtr NativeClassPtr;
    public static IntPtr GetNativeClassPtr() => NativeClassPtr;
    public static readonly int NativeDataSize;
    public static int GetNativeDataSize() => NativeDataSize;
    static FStateTreeGetPlayerInstanceData()
    {
        NativeClassPtr = UCoreUObjectExporter.CallGetNativeStructFromName(typeof(FStateTreeGetPlayerInstanceData).GetAssemblyName(), "UnrealSharp.UCode", "StateTreeGetPlayerInstanceData");
        IntPtr NPC_NativeProperty = FPropertyExporter.CallGetNativePropertyFromName(NativeClassPtr, "NPC");
        NPC_Offset = FPropertyExporter.CallGetPropertyOffset(NPC_NativeProperty);
        IntPtr Controller_NativeProperty = FPropertyExporter.CallGetNativePropertyFromName(NativeClassPtr, "Controller");
        Controller_Offset = FPropertyExporter.CallGetPropertyOffset(Controller_NativeProperty);
        IntPtr TargetPlayer_NativeProperty = FPropertyExporter.CallGetNativePropertyFromName(NativeClassPtr, "TargetPlayer");
        TargetPlayer_Offset = FPropertyExporter.CallGetPropertyOffset(TargetPlayer_NativeProperty);
        IntPtr bValidTarget_NativeProperty = FPropertyExporter.CallGetNativePropertyFromName(NativeClassPtr, "bValidTarget");
        bValidTarget_Offset = FPropertyExporter.CallGetPropertyOffset(bValidTarget_NativeProperty);
        IntPtr RangeMax_NativeProperty = FPropertyExporter.CallGetNativePropertyFromName(NativeClassPtr, "RangeMax");
        RangeMax_Offset = FPropertyExporter.CallGetPropertyOffset(RangeMax_NativeProperty);
        NativeDataSize = UScriptStructExporter.CallGetNativeStructSize(NativeClassPtr);
    }
    
    
    [System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
    public FStateTreeGetPlayerInstanceData(IntPtr InNativeStruct)
    {
        unsafe
        {
            NPC = ObjectMarshaller<UnrealSharp.Engine.APawn>.FromNative(IntPtr.Add(InNativeStruct, NPC_Offset), 0);
            Controller = ObjectMarshaller<UnrealSharp.AIModule.AAIController>.FromNative(IntPtr.Add(InNativeStruct, Controller_Offset), 0);
            TargetPlayer = ObjectMarshaller<UnrealSharp.Engine.APawn>.FromNative(IntPtr.Add(InNativeStruct, TargetPlayer_Offset), 0);
            ValidTarget = BoolMarshaller.FromNative(IntPtr.Add(InNativeStruct, bValidTarget_Offset), 0);
            RangeMax = BlittableMarshaller<float>.FromNative(IntPtr.Add(InNativeStruct, RangeMax_Offset), 0);
        }
    }
    
    public static FStateTreeGetPlayerInstanceData FromNative(IntPtr buffer) => new FStateTreeGetPlayerInstanceData(buffer);
    
    public void ToNative(IntPtr buffer)
    {
        unsafe
        {
            ObjectMarshaller<UnrealSharp.Engine.APawn>.ToNative(IntPtr.Add(buffer, NPC_Offset), 0, NPC);
            ObjectMarshaller<UnrealSharp.AIModule.AAIController>.ToNative(IntPtr.Add(buffer, Controller_Offset), 0, Controller);
            ObjectMarshaller<UnrealSharp.Engine.APawn>.ToNative(IntPtr.Add(buffer, TargetPlayer_Offset), 0, TargetPlayer);
            BoolMarshaller.ToNative(IntPtr.Add(buffer, bValidTarget_Offset), 0, ValidTarget);
            BlittableMarshaller<float>.ToNative(IntPtr.Add(buffer, RangeMax_Offset), 0, RangeMax);
        }
    }
}

public static class FStateTreeGetPlayerInstanceDataMarshaller
{
    public static FStateTreeGetPlayerInstanceData FromNative(IntPtr nativeBuffer, int arrayIndex)
    {
        return new FStateTreeGetPlayerInstanceData(nativeBuffer + (arrayIndex * GetNativeDataSize()));
    }
    
    public static void ToNative(IntPtr nativeBuffer, int arrayIndex, FStateTreeGetPlayerInstanceData obj)
    {
        obj.ToNative(nativeBuffer + (arrayIndex * GetNativeDataSize()));
    }
    
    public static int GetNativeDataSize()
    {
        return FStateTreeGetPlayerInstanceData.NativeDataSize;
    }
}