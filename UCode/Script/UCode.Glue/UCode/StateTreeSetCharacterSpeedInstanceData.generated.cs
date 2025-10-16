using UnrealSharp.Attributes;
using UnrealSharp.Core.Attributes;
using UnrealSharp.Interop;
using UnrealSharp.Core.Marshallers;

namespace UnrealSharp.UCode;

/// <summary>
/// Instance data struct for the Set Character Speed StateTree task
/// </summary>
[UStruct, GeneratedType("StateTreeSetCharacterSpeedInstanceData", "UnrealSharp.UCode.StateTreeSetCharacterSpeedInstanceData")]
public partial struct FStateTreeSetCharacterSpeedInstanceData : MarshalledStruct<FStateTreeSetCharacterSpeedInstanceData>
{
    // Character
    
    static int Character_Offset;
    /// <summary>
    /// Character that will be affected
    /// </summary>
    public UnrealSharp.Engine.ACharacter Character;
    
    // Speed
    
    static int Speed_Offset;
    /// <summary>
    /// Max ground speed to set for the character
    /// </summary>
    public float Speed;
    
    
    static readonly IntPtr NativeClassPtr;
    public static IntPtr GetNativeClassPtr() => NativeClassPtr;
    public static readonly int NativeDataSize;
    public static int GetNativeDataSize() => NativeDataSize;
    static FStateTreeSetCharacterSpeedInstanceData()
    {
        NativeClassPtr = UCoreUObjectExporter.CallGetNativeStructFromName(typeof(FStateTreeSetCharacterSpeedInstanceData).GetAssemblyName(), "UnrealSharp.UCode", "StateTreeSetCharacterSpeedInstanceData");
        IntPtr Character_NativeProperty = FPropertyExporter.CallGetNativePropertyFromName(NativeClassPtr, "Character");
        Character_Offset = FPropertyExporter.CallGetPropertyOffset(Character_NativeProperty);
        IntPtr Speed_NativeProperty = FPropertyExporter.CallGetNativePropertyFromName(NativeClassPtr, "Speed");
        Speed_Offset = FPropertyExporter.CallGetPropertyOffset(Speed_NativeProperty);
        NativeDataSize = UScriptStructExporter.CallGetNativeStructSize(NativeClassPtr);
    }
    
    
    [System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
    public FStateTreeSetCharacterSpeedInstanceData(IntPtr InNativeStruct)
    {
        unsafe
        {
            Character = ObjectMarshaller<UnrealSharp.Engine.ACharacter>.FromNative(IntPtr.Add(InNativeStruct, Character_Offset), 0);
            Speed = BlittableMarshaller<float>.FromNative(IntPtr.Add(InNativeStruct, Speed_Offset), 0);
        }
    }
    
    public static FStateTreeSetCharacterSpeedInstanceData FromNative(IntPtr buffer) => new FStateTreeSetCharacterSpeedInstanceData(buffer);
    
    public void ToNative(IntPtr buffer)
    {
        unsafe
        {
            ObjectMarshaller<UnrealSharp.Engine.ACharacter>.ToNative(IntPtr.Add(buffer, Character_Offset), 0, Character);
            BlittableMarshaller<float>.ToNative(IntPtr.Add(buffer, Speed_Offset), 0, Speed);
        }
    }
}

public static class FStateTreeSetCharacterSpeedInstanceDataMarshaller
{
    public static FStateTreeSetCharacterSpeedInstanceData FromNative(IntPtr nativeBuffer, int arrayIndex)
    {
        return new FStateTreeSetCharacterSpeedInstanceData(nativeBuffer + (arrayIndex * GetNativeDataSize()));
    }
    
    public static void ToNative(IntPtr nativeBuffer, int arrayIndex, FStateTreeSetCharacterSpeedInstanceData obj)
    {
        obj.ToNative(nativeBuffer + (arrayIndex * GetNativeDataSize()));
    }
    
    public static int GetNativeDataSize()
    {
        return FStateTreeSetCharacterSpeedInstanceData.NativeDataSize;
    }
}