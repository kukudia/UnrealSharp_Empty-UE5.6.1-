using UnrealSharp.Attributes;
using UnrealSharp.Core.Attributes;
using UnrealSharp.Interop;
using UnrealSharp.Core.Marshallers;

namespace UnrealSharp.UCode;

/// <summary>
/// Simple side scrolling camera with smooth scrolling and horizontal bounds
/// </summary>
[UClass, GeneratedType("SideScrollingCameraManager", "UnrealSharp.UCode.SideScrollingCameraManager")]
public partial class ASideScrollingCameraManager : UnrealSharp.Engine.APlayerCameraManager
{
    static readonly IntPtr NativeClassPtr;
    static ASideScrollingCameraManager()
    {
        NativeClassPtr = UCoreUObjectExporter.CallGetNativeClassFromName(typeof(ASideScrollingCameraManager).GetAssemblyName(), "UnrealSharp.UCode", "SideScrollingCameraManager");
        IntPtr CurrentZoom_NativeProperty = FPropertyExporter.CallGetNativePropertyFromName(NativeClassPtr, "CurrentZoom");
        CurrentZoom_Offset = FPropertyExporter.CallGetPropertyOffset(CurrentZoom_NativeProperty);
        IntPtr CameraZOffset_NativeProperty = FPropertyExporter.CallGetNativePropertyFromName(NativeClassPtr, "CameraZOffset");
        CameraZOffset_Offset = FPropertyExporter.CallGetPropertyOffset(CameraZOffset_NativeProperty);
        IntPtr CameraXMinBounds_NativeProperty = FPropertyExporter.CallGetNativePropertyFromName(NativeClassPtr, "CameraXMinBounds");
        CameraXMinBounds_Offset = FPropertyExporter.CallGetPropertyOffset(CameraXMinBounds_NativeProperty);
        IntPtr CameraXMaxBounds_NativeProperty = FPropertyExporter.CallGetNativePropertyFromName(NativeClassPtr, "CameraXMaxBounds");
        CameraXMaxBounds_Offset = FPropertyExporter.CallGetPropertyOffset(CameraXMaxBounds_NativeProperty);
    }
    
    static int CurrentZoom_Offset;
    
    /// <summary>
    /// How close we want to stay to the view target
    /// </summary>
    public float CurrentZoom
    {
        get
        {
            return BlittableMarshaller<float>.FromNative(IntPtr.Add(NativeObject, CurrentZoom_Offset), 0);
        }
    }
    
    
    static int CameraZOffset_Offset;
    
    /// <summary>
    /// How far above the target do we want the camera to focus
    /// </summary>
    public float CameraZOffset
    {
        get
        {
            return BlittableMarshaller<float>.FromNative(IntPtr.Add(NativeObject, CameraZOffset_Offset), 0);
        }
    }
    
    
    static int CameraXMinBounds_Offset;
    
    /// <summary>
    /// Minimum camera scrolling bounds in world space
    /// </summary>
    public float CameraXMinBounds
    {
        get
        {
            return BlittableMarshaller<float>.FromNative(IntPtr.Add(NativeObject, CameraXMinBounds_Offset), 0);
        }
    }
    
    
    static int CameraXMaxBounds_Offset;
    
    /// <summary>
    /// Maximum camera scrolling bounds in world space
    /// </summary>
    public float CameraXMaxBounds
    {
        get
        {
            return BlittableMarshaller<float>.FromNative(IntPtr.Add(NativeObject, CameraXMaxBounds_Offset), 0);
        }
    }
    
    
}