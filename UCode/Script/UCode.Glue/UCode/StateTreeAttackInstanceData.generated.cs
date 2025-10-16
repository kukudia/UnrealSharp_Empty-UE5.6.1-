using UnrealSharp.Attributes;
using UnrealSharp.Core.Attributes;
using UnrealSharp.Interop;
using UnrealSharp.Core.Marshallers;

namespace UnrealSharp.UCode;

/// <summary>
/// Instance data struct for the Combat StateTree tasks
/// </summary>
[UStruct, GeneratedType("StateTreeAttackInstanceData", "UnrealSharp.UCode.StateTreeAttackInstanceData")]
public partial struct FStateTreeAttackInstanceData : MarshalledStruct<FStateTreeAttackInstanceData>
{
    // Character
    
    static int Character_Offset;
    /// <summary>
    /// Character that will perform the attack
    /// </summary>
    public UnrealSharp.UCode.ACombatEnemy Character;
    
    
    static readonly IntPtr NativeClassPtr;
    public static IntPtr GetNativeClassPtr() => NativeClassPtr;
    public static readonly int NativeDataSize;
    public static int GetNativeDataSize() => NativeDataSize;
    static FStateTreeAttackInstanceData()
    {
        NativeClassPtr = UCoreUObjectExporter.CallGetNativeStructFromName(typeof(FStateTreeAttackInstanceData).GetAssemblyName(), "UnrealSharp.UCode", "StateTreeAttackInstanceData");
        IntPtr Character_NativeProperty = FPropertyExporter.CallGetNativePropertyFromName(NativeClassPtr, "Character");
        Character_Offset = FPropertyExporter.CallGetPropertyOffset(Character_NativeProperty);
        NativeDataSize = UScriptStructExporter.CallGetNativeStructSize(NativeClassPtr);
    }
    
    
    [System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
    public FStateTreeAttackInstanceData(IntPtr InNativeStruct)
    {
        unsafe
        {
            Character = ObjectMarshaller<UnrealSharp.UCode.ACombatEnemy>.FromNative(IntPtr.Add(InNativeStruct, Character_Offset), 0);
        }
    }
    
    public static FStateTreeAttackInstanceData FromNative(IntPtr buffer) => new FStateTreeAttackInstanceData(buffer);
    
    public void ToNative(IntPtr buffer)
    {
        unsafe
        {
            ObjectMarshaller<UnrealSharp.UCode.ACombatEnemy>.ToNative(IntPtr.Add(buffer, Character_Offset), 0, Character);
        }
    }
}

public static class FStateTreeAttackInstanceDataMarshaller
{
    public static FStateTreeAttackInstanceData FromNative(IntPtr nativeBuffer, int arrayIndex)
    {
        return new FStateTreeAttackInstanceData(nativeBuffer + (arrayIndex * GetNativeDataSize()));
    }
    
    public static void ToNative(IntPtr nativeBuffer, int arrayIndex, FStateTreeAttackInstanceData obj)
    {
        obj.ToNative(nativeBuffer + (arrayIndex * GetNativeDataSize()));
    }
    
    public static int GetNativeDataSize()
    {
        return FStateTreeAttackInstanceData.NativeDataSize;
    }
}