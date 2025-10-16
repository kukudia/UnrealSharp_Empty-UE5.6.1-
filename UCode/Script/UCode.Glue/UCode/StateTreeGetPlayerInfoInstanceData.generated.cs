using UnrealSharp.Attributes;
using UnrealSharp.Core.Attributes;
using UnrealSharp.Interop;
using UnrealSharp.Core.Marshallers;

namespace UnrealSharp.UCode;

/// <summary>
/// Instance data struct for the Get Player Info task
/// </summary>
[UStruct, GeneratedType("StateTreeGetPlayerInfoInstanceData", "UnrealSharp.UCode.StateTreeGetPlayerInfoInstanceData")]
public partial struct FStateTreeGetPlayerInfoInstanceData : MarshalledStruct<FStateTreeGetPlayerInfoInstanceData>
{
    // Character
    
    static int Character_Offset;
    /// <summary>
    /// Character that owns this task
    /// </summary>
    public UnrealSharp.Engine.ACharacter Character;
    
    // TargetPlayerCharacter
    
    static int TargetPlayerCharacter_Offset;
    /// <summary>
    /// Character that owns this task
    /// </summary>
    public UnrealSharp.Engine.ACharacter TargetPlayerCharacter;
    
    // TargetPlayerLocation
    
    static int TargetPlayerLocation_Offset;
    /// <summary>
    /// Last known location for the target
    /// </summary>
    public UnrealSharp.CoreUObject.FVector TargetPlayerLocation;
    
    // DistanceToTarget
    
    static int DistanceToTarget_Offset;
    /// <summary>
    /// Distance to the target
    /// </summary>
    public float DistanceToTarget;
    
    
    static readonly IntPtr NativeClassPtr;
    public static IntPtr GetNativeClassPtr() => NativeClassPtr;
    public static readonly int NativeDataSize;
    public static int GetNativeDataSize() => NativeDataSize;
    static FStateTreeGetPlayerInfoInstanceData()
    {
        NativeClassPtr = UCoreUObjectExporter.CallGetNativeStructFromName(typeof(FStateTreeGetPlayerInfoInstanceData).GetAssemblyName(), "UnrealSharp.UCode", "StateTreeGetPlayerInfoInstanceData");
        IntPtr Character_NativeProperty = FPropertyExporter.CallGetNativePropertyFromName(NativeClassPtr, "Character");
        Character_Offset = FPropertyExporter.CallGetPropertyOffset(Character_NativeProperty);
        IntPtr TargetPlayerCharacter_NativeProperty = FPropertyExporter.CallGetNativePropertyFromName(NativeClassPtr, "TargetPlayerCharacter");
        TargetPlayerCharacter_Offset = FPropertyExporter.CallGetPropertyOffset(TargetPlayerCharacter_NativeProperty);
        IntPtr TargetPlayerLocation_NativeProperty = FPropertyExporter.CallGetNativePropertyFromName(NativeClassPtr, "TargetPlayerLocation");
        TargetPlayerLocation_Offset = FPropertyExporter.CallGetPropertyOffset(TargetPlayerLocation_NativeProperty);
        IntPtr DistanceToTarget_NativeProperty = FPropertyExporter.CallGetNativePropertyFromName(NativeClassPtr, "DistanceToTarget");
        DistanceToTarget_Offset = FPropertyExporter.CallGetPropertyOffset(DistanceToTarget_NativeProperty);
        NativeDataSize = UScriptStructExporter.CallGetNativeStructSize(NativeClassPtr);
    }
    
    
    [System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
    public FStateTreeGetPlayerInfoInstanceData(IntPtr InNativeStruct)
    {
        unsafe
        {
            Character = ObjectMarshaller<UnrealSharp.Engine.ACharacter>.FromNative(IntPtr.Add(InNativeStruct, Character_Offset), 0);
            TargetPlayerCharacter = ObjectMarshaller<UnrealSharp.Engine.ACharacter>.FromNative(IntPtr.Add(InNativeStruct, TargetPlayerCharacter_Offset), 0);
            TargetPlayerLocation = BlittableMarshaller<UnrealSharp.CoreUObject.FVector>.FromNative(IntPtr.Add(InNativeStruct, TargetPlayerLocation_Offset), 0);
            DistanceToTarget = BlittableMarshaller<float>.FromNative(IntPtr.Add(InNativeStruct, DistanceToTarget_Offset), 0);
        }
    }
    
    public static FStateTreeGetPlayerInfoInstanceData FromNative(IntPtr buffer) => new FStateTreeGetPlayerInfoInstanceData(buffer);
    
    public void ToNative(IntPtr buffer)
    {
        unsafe
        {
            ObjectMarshaller<UnrealSharp.Engine.ACharacter>.ToNative(IntPtr.Add(buffer, Character_Offset), 0, Character);
            ObjectMarshaller<UnrealSharp.Engine.ACharacter>.ToNative(IntPtr.Add(buffer, TargetPlayerCharacter_Offset), 0, TargetPlayerCharacter);
            BlittableMarshaller<UnrealSharp.CoreUObject.FVector>.ToNative(IntPtr.Add(buffer, TargetPlayerLocation_Offset), 0, TargetPlayerLocation);
            BlittableMarshaller<float>.ToNative(IntPtr.Add(buffer, DistanceToTarget_Offset), 0, DistanceToTarget);
        }
    }
}

public static class FStateTreeGetPlayerInfoInstanceDataMarshaller
{
    public static FStateTreeGetPlayerInfoInstanceData FromNative(IntPtr nativeBuffer, int arrayIndex)
    {
        return new FStateTreeGetPlayerInfoInstanceData(nativeBuffer + (arrayIndex * GetNativeDataSize()));
    }
    
    public static void ToNative(IntPtr nativeBuffer, int arrayIndex, FStateTreeGetPlayerInfoInstanceData obj)
    {
        obj.ToNative(nativeBuffer + (arrayIndex * GetNativeDataSize()));
    }
    
    public static int GetNativeDataSize()
    {
        return FStateTreeGetPlayerInfoInstanceData.NativeDataSize;
    }
}