using UnrealSharp.Attributes;
using UnrealSharp.Core.Attributes;
using UnrealSharp.Interop;
using UnrealSharp.Core.Marshallers;

namespace UnrealSharp.UCode;

/// <summary>
/// Instance data struct for the Face Towards Location StateTree task
/// </summary>
[UStruct, GeneratedType("StateTreeFaceLocationInstanceData", "UnrealSharp.UCode.StateTreeFaceLocationInstanceData")]
public partial struct FStateTreeFaceLocationInstanceData : MarshalledStruct<FStateTreeFaceLocationInstanceData>
{
    // Controller
    
    static int Controller_Offset;
    /// <summary>
    /// AI Controller that will determine the focused location
    /// </summary>
    public UnrealSharp.AIModule.AAIController Controller;
    
    // FaceLocation
    
    static int FaceLocation_Offset;
    /// <summary>
    /// Location that will be faced towards
    /// </summary>
    public UnrealSharp.CoreUObject.FVector FaceLocation;
    
    
    static readonly IntPtr NativeClassPtr;
    public static IntPtr GetNativeClassPtr() => NativeClassPtr;
    public static readonly int NativeDataSize;
    public static int GetNativeDataSize() => NativeDataSize;
    static FStateTreeFaceLocationInstanceData()
    {
        NativeClassPtr = UCoreUObjectExporter.CallGetNativeStructFromName(typeof(FStateTreeFaceLocationInstanceData).GetAssemblyName(), "UnrealSharp.UCode", "StateTreeFaceLocationInstanceData");
        IntPtr Controller_NativeProperty = FPropertyExporter.CallGetNativePropertyFromName(NativeClassPtr, "Controller");
        Controller_Offset = FPropertyExporter.CallGetPropertyOffset(Controller_NativeProperty);
        IntPtr FaceLocation_NativeProperty = FPropertyExporter.CallGetNativePropertyFromName(NativeClassPtr, "FaceLocation");
        FaceLocation_Offset = FPropertyExporter.CallGetPropertyOffset(FaceLocation_NativeProperty);
        NativeDataSize = UScriptStructExporter.CallGetNativeStructSize(NativeClassPtr);
    }
    
    
    [System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
    public FStateTreeFaceLocationInstanceData(IntPtr InNativeStruct)
    {
        unsafe
        {
            Controller = ObjectMarshaller<UnrealSharp.AIModule.AAIController>.FromNative(IntPtr.Add(InNativeStruct, Controller_Offset), 0);
            FaceLocation = BlittableMarshaller<UnrealSharp.CoreUObject.FVector>.FromNative(IntPtr.Add(InNativeStruct, FaceLocation_Offset), 0);
        }
    }
    
    public static FStateTreeFaceLocationInstanceData FromNative(IntPtr buffer) => new FStateTreeFaceLocationInstanceData(buffer);
    
    public void ToNative(IntPtr buffer)
    {
        unsafe
        {
            ObjectMarshaller<UnrealSharp.AIModule.AAIController>.ToNative(IntPtr.Add(buffer, Controller_Offset), 0, Controller);
            BlittableMarshaller<UnrealSharp.CoreUObject.FVector>.ToNative(IntPtr.Add(buffer, FaceLocation_Offset), 0, FaceLocation);
        }
    }
}

public static class FStateTreeFaceLocationInstanceDataMarshaller
{
    public static FStateTreeFaceLocationInstanceData FromNative(IntPtr nativeBuffer, int arrayIndex)
    {
        return new FStateTreeFaceLocationInstanceData(nativeBuffer + (arrayIndex * GetNativeDataSize()));
    }
    
    public static void ToNative(IntPtr nativeBuffer, int arrayIndex, FStateTreeFaceLocationInstanceData obj)
    {
        obj.ToNative(nativeBuffer + (arrayIndex * GetNativeDataSize()));
    }
    
    public static int GetNativeDataSize()
    {
        return FStateTreeFaceLocationInstanceData.NativeDataSize;
    }
}