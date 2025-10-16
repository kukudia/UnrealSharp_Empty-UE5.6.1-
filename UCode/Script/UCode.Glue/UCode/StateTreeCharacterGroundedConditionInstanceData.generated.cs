using UnrealSharp.Attributes;
using UnrealSharp.Core.Attributes;
using UnrealSharp.Interop;
using UnrealSharp.Core.Marshallers;

namespace UnrealSharp.UCode;

/// <summary>
/// Instance data struct for the FStateTreeCharacterGroundedCondition condition
/// </summary>
[UStruct, GeneratedType("StateTreeCharacterGroundedConditionInstanceData", "UnrealSharp.UCode.StateTreeCharacterGroundedConditionInstanceData")]
public partial struct FStateTreeCharacterGroundedConditionInstanceData : MarshalledStruct<FStateTreeCharacterGroundedConditionInstanceData>
{
    // Character
    
    static int Character_Offset;
    /// <summary>
    /// Character to check grounded status on
    /// </summary>
    public UnrealSharp.Engine.ACharacter Character;
    
    // MustBeOnAir
    
    static int bMustBeOnAir_Offset;
    /// <summary>
    /// If true, the condition passes if the character is not grounded instead
    /// </summary>
    public bool MustBeOnAir;
    
    
    static readonly IntPtr NativeClassPtr;
    public static IntPtr GetNativeClassPtr() => NativeClassPtr;
    public static readonly int NativeDataSize;
    public static int GetNativeDataSize() => NativeDataSize;
    static FStateTreeCharacterGroundedConditionInstanceData()
    {
        NativeClassPtr = UCoreUObjectExporter.CallGetNativeStructFromName(typeof(FStateTreeCharacterGroundedConditionInstanceData).GetAssemblyName(), "UnrealSharp.UCode", "StateTreeCharacterGroundedConditionInstanceData");
        IntPtr Character_NativeProperty = FPropertyExporter.CallGetNativePropertyFromName(NativeClassPtr, "Character");
        Character_Offset = FPropertyExporter.CallGetPropertyOffset(Character_NativeProperty);
        IntPtr bMustBeOnAir_NativeProperty = FPropertyExporter.CallGetNativePropertyFromName(NativeClassPtr, "bMustBeOnAir");
        bMustBeOnAir_Offset = FPropertyExporter.CallGetPropertyOffset(bMustBeOnAir_NativeProperty);
        NativeDataSize = UScriptStructExporter.CallGetNativeStructSize(NativeClassPtr);
    }
    
    
    [System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
    public FStateTreeCharacterGroundedConditionInstanceData(IntPtr InNativeStruct)
    {
        unsafe
        {
            Character = ObjectMarshaller<UnrealSharp.Engine.ACharacter>.FromNative(IntPtr.Add(InNativeStruct, Character_Offset), 0);
            MustBeOnAir = BoolMarshaller.FromNative(IntPtr.Add(InNativeStruct, bMustBeOnAir_Offset), 0);
        }
    }
    
    public static FStateTreeCharacterGroundedConditionInstanceData FromNative(IntPtr buffer) => new FStateTreeCharacterGroundedConditionInstanceData(buffer);
    
    public void ToNative(IntPtr buffer)
    {
        unsafe
        {
            ObjectMarshaller<UnrealSharp.Engine.ACharacter>.ToNative(IntPtr.Add(buffer, Character_Offset), 0, Character);
            BoolMarshaller.ToNative(IntPtr.Add(buffer, bMustBeOnAir_Offset), 0, MustBeOnAir);
        }
    }
}

public static class FStateTreeCharacterGroundedConditionInstanceDataMarshaller
{
    public static FStateTreeCharacterGroundedConditionInstanceData FromNative(IntPtr nativeBuffer, int arrayIndex)
    {
        return new FStateTreeCharacterGroundedConditionInstanceData(nativeBuffer + (arrayIndex * GetNativeDataSize()));
    }
    
    public static void ToNative(IntPtr nativeBuffer, int arrayIndex, FStateTreeCharacterGroundedConditionInstanceData obj)
    {
        obj.ToNative(nativeBuffer + (arrayIndex * GetNativeDataSize()));
    }
    
    public static int GetNativeDataSize()
    {
        return FStateTreeCharacterGroundedConditionInstanceData.NativeDataSize;
    }
}