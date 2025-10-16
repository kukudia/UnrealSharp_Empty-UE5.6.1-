using UnrealSharp.Attributes;
using UnrealSharp.Core.Attributes;
using UnrealSharp.Interop;
using UnrealSharp.Core.Marshallers;

namespace UnrealSharp.UCode;

/// <summary>
/// Simple Side Scrolling Game Mode
/// Spawns and manages the game UI
/// Counts pickups collected by the player
/// </summary>
[UClass(ClassFlags.Abstract), GeneratedType("SideScrollingGameMode", "UnrealSharp.UCode.SideScrollingGameMode")]
public partial class ASideScrollingGameMode : UnrealSharp.Engine.AGameModeBase
{
    static readonly IntPtr NativeClassPtr;
    static ASideScrollingGameMode()
    {
        NativeClassPtr = UCoreUObjectExporter.CallGetNativeClassFromName(typeof(ASideScrollingGameMode).GetAssemblyName(), "UnrealSharp.UCode", "SideScrollingGameMode");
        IntPtr UserInterfaceClass_NativeProperty = FPropertyExporter.CallGetNativePropertyFromName(NativeClassPtr, "UserInterfaceClass");
        UserInterfaceClass_Offset = FPropertyExporter.CallGetPropertyOffset(UserInterfaceClass_NativeProperty);
        IntPtr UserInterface_NativeProperty = FPropertyExporter.CallGetNativePropertyFromName(NativeClassPtr, "UserInterface");
        UserInterface_Offset = FPropertyExporter.CallGetPropertyOffset(UserInterface_NativeProperty);
        IntPtr PickupsCollected_NativeProperty = FPropertyExporter.CallGetNativePropertyFromName(NativeClassPtr, "PickupsCollected");
        PickupsCollected_Offset = FPropertyExporter.CallGetPropertyOffset(PickupsCollected_NativeProperty);
    }
    
    static int UserInterfaceClass_Offset;
    
    /// <summary>
    /// Class of UI widget to spawn when the game starts
    /// </summary>
    protected TSubclassOf<UnrealSharp.UCode.USideScrollingUI> UserInterfaceClass
    {
        get
        {
            return SubclassOfMarshaller<UnrealSharp.UCode.USideScrollingUI>.FromNative(IntPtr.Add(NativeObject, UserInterfaceClass_Offset), 0);
        }
    }
    
    
    static int UserInterface_Offset;
    
    /// <summary>
    /// User interface widget for the game
    /// </summary>
    protected UnrealSharp.UCode.USideScrollingUI UserInterface
    {
        get
        {
            return ObjectMarshaller<UnrealSharp.UCode.USideScrollingUI>.FromNative(IntPtr.Add(NativeObject, UserInterface_Offset), 0);
        }
    }
    
    
    static int PickupsCollected_Offset;
    
    /// <summary>
    /// Number of pickups collected by the player
    /// </summary>
    protected int PickupsCollected
    {
        get
        {
            return BlittableMarshaller<int>.FromNative(IntPtr.Add(NativeObject, PickupsCollected_Offset), 0);
        }
    }
    
    
}