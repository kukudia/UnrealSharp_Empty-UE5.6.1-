using UnrealSharp.Attributes;
using UnrealSharp.Core.Attributes;
using UnrealSharp.Interop;
using UnrealSharp.Core.Marshallers;

namespace UnrealSharp.UCode;

/// <summary>
/// Basic PlayerController class for a third person game
/// Manages input mappings
/// </summary>
[UClass(ClassFlags.Abstract), GeneratedType("UCodePlayerController", "UnrealSharp.UCode.UCodePlayerController")]
public partial class AUCodePlayerController : UnrealSharp.Engine.APlayerController
{
    static readonly IntPtr NativeClassPtr;
    static AUCodePlayerController()
    {
        NativeClassPtr = UCoreUObjectExporter.CallGetNativeClassFromName(typeof(AUCodePlayerController).GetAssemblyName(), "UnrealSharp.UCode", "UCodePlayerController");
        DefaultMappingContexts_NativeProperty = FPropertyExporter.CallGetNativePropertyFromName(NativeClassPtr, "DefaultMappingContexts");
        DefaultMappingContexts_Offset = FPropertyExporter.CallGetPropertyOffset(DefaultMappingContexts_NativeProperty);
        MobileExcludedMappingContexts_NativeProperty = FPropertyExporter.CallGetNativePropertyFromName(NativeClassPtr, "MobileExcludedMappingContexts");
        MobileExcludedMappingContexts_Offset = FPropertyExporter.CallGetPropertyOffset(MobileExcludedMappingContexts_NativeProperty);
        IntPtr MobileControlsWidgetClass_NativeProperty = FPropertyExporter.CallGetNativePropertyFromName(NativeClassPtr, "MobileControlsWidgetClass");
        MobileControlsWidgetClass_Offset = FPropertyExporter.CallGetPropertyOffset(MobileControlsWidgetClass_NativeProperty);
    }
    
    static int DefaultMappingContexts_Offset;
    static IntPtr DefaultMappingContexts_NativeProperty;
    ArrayMarshaller<UnrealSharp.EnhancedInput.UInputMappingContext> DefaultMappingContexts_Marshaller = null;
    
    /// <summary>
    /// Input Mapping Contexts
    /// </summary>
    protected System.Collections.Generic.IList<UnrealSharp.EnhancedInput.UInputMappingContext> DefaultMappingContexts
    {
        get
        {
            DefaultMappingContexts_Marshaller ??= new ArrayMarshaller<UnrealSharp.EnhancedInput.UInputMappingContext>(DefaultMappingContexts_NativeProperty, ObjectMarshaller<UnrealSharp.EnhancedInput.UInputMappingContext>.ToNative, ObjectMarshaller<UnrealSharp.EnhancedInput.UInputMappingContext>.FromNative);
            return DefaultMappingContexts_Marshaller.FromNative(IntPtr.Add(NativeObject, DefaultMappingContexts_Offset), 0);
        }
    }
    
    
    static int MobileExcludedMappingContexts_Offset;
    static IntPtr MobileExcludedMappingContexts_NativeProperty;
    ArrayMarshaller<UnrealSharp.EnhancedInput.UInputMappingContext> MobileExcludedMappingContexts_Marshaller = null;
    
    /// <summary>
    /// Input Mapping Contexts
    /// </summary>
    protected System.Collections.Generic.IList<UnrealSharp.EnhancedInput.UInputMappingContext> MobileExcludedMappingContexts
    {
        get
        {
            MobileExcludedMappingContexts_Marshaller ??= new ArrayMarshaller<UnrealSharp.EnhancedInput.UInputMappingContext>(MobileExcludedMappingContexts_NativeProperty, ObjectMarshaller<UnrealSharp.EnhancedInput.UInputMappingContext>.ToNative, ObjectMarshaller<UnrealSharp.EnhancedInput.UInputMappingContext>.FromNative);
            return MobileExcludedMappingContexts_Marshaller.FromNative(IntPtr.Add(NativeObject, MobileExcludedMappingContexts_Offset), 0);
        }
    }
    
    
    static int MobileControlsWidgetClass_Offset;
    
    /// <summary>
    /// Mobile controls widget to spawn
    /// </summary>
    protected TSubclassOf<UnrealSharp.UMG.UUserWidget> MobileControlsWidgetClass
    {
        get
        {
            return SubclassOfMarshaller<UnrealSharp.UMG.UUserWidget>.FromNative(IntPtr.Add(NativeObject, MobileControlsWidgetClass_Offset), 0);
        }
    }
    
    
}