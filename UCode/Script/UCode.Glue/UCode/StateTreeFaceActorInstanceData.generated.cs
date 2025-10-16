using UnrealSharp.Attributes;
using UnrealSharp.Core.Attributes;
using UnrealSharp.Interop;
using UnrealSharp.Core.Marshallers;

namespace UnrealSharp.UCode;

/// <summary>
/// Instance data struct for the Face Towards Actor StateTree task
/// </summary>
[UStruct, GeneratedType("StateTreeFaceActorInstanceData", "UnrealSharp.UCode.StateTreeFaceActorInstanceData")]
public partial struct FStateTreeFaceActorInstanceData : MarshalledStruct<FStateTreeFaceActorInstanceData>
{
    // Controller
    
    static int Controller_Offset;
    /// <summary>
    /// AI Controller that will determine the focused actor
    /// </summary>
    public UnrealSharp.AIModule.AAIController Controller;
    
    // ActorToFaceTowards
    
    static int ActorToFaceTowards_Offset;
    /// <summary>
    /// Actor that will be faced towards
    /// </summary>
    public UnrealSharp.Engine.AActor ActorToFaceTowards;
    
    
    static readonly IntPtr NativeClassPtr;
    public static IntPtr GetNativeClassPtr() => NativeClassPtr;
    public static readonly int NativeDataSize;
    public static int GetNativeDataSize() => NativeDataSize;
    static FStateTreeFaceActorInstanceData()
    {
        NativeClassPtr = UCoreUObjectExporter.CallGetNativeStructFromName(typeof(FStateTreeFaceActorInstanceData).GetAssemblyName(), "UnrealSharp.UCode", "StateTreeFaceActorInstanceData");
        IntPtr Controller_NativeProperty = FPropertyExporter.CallGetNativePropertyFromName(NativeClassPtr, "Controller");
        Controller_Offset = FPropertyExporter.CallGetPropertyOffset(Controller_NativeProperty);
        IntPtr ActorToFaceTowards_NativeProperty = FPropertyExporter.CallGetNativePropertyFromName(NativeClassPtr, "ActorToFaceTowards");
        ActorToFaceTowards_Offset = FPropertyExporter.CallGetPropertyOffset(ActorToFaceTowards_NativeProperty);
        NativeDataSize = UScriptStructExporter.CallGetNativeStructSize(NativeClassPtr);
    }
    
    
    [System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
    public FStateTreeFaceActorInstanceData(IntPtr InNativeStruct)
    {
        unsafe
        {
            Controller = ObjectMarshaller<UnrealSharp.AIModule.AAIController>.FromNative(IntPtr.Add(InNativeStruct, Controller_Offset), 0);
            ActorToFaceTowards = ObjectMarshaller<UnrealSharp.Engine.AActor>.FromNative(IntPtr.Add(InNativeStruct, ActorToFaceTowards_Offset), 0);
        }
    }
    
    public static FStateTreeFaceActorInstanceData FromNative(IntPtr buffer) => new FStateTreeFaceActorInstanceData(buffer);
    
    public void ToNative(IntPtr buffer)
    {
        unsafe
        {
            ObjectMarshaller<UnrealSharp.AIModule.AAIController>.ToNative(IntPtr.Add(buffer, Controller_Offset), 0, Controller);
            ObjectMarshaller<UnrealSharp.Engine.AActor>.ToNative(IntPtr.Add(buffer, ActorToFaceTowards_Offset), 0, ActorToFaceTowards);
        }
    }
}

public static class FStateTreeFaceActorInstanceDataMarshaller
{
    public static FStateTreeFaceActorInstanceData FromNative(IntPtr nativeBuffer, int arrayIndex)
    {
        return new FStateTreeFaceActorInstanceData(nativeBuffer + (arrayIndex * GetNativeDataSize()));
    }
    
    public static void ToNative(IntPtr nativeBuffer, int arrayIndex, FStateTreeFaceActorInstanceData obj)
    {
        obj.ToNative(nativeBuffer + (arrayIndex * GetNativeDataSize()));
    }
    
    public static int GetNativeDataSize()
    {
        return FStateTreeFaceActorInstanceData.NativeDataSize;
    }
}