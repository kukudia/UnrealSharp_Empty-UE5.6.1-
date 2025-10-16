using UnrealSharp.Attributes;
using UnrealSharp.Core.Attributes;
using UnrealSharp.Interop;
using UnrealSharp.Core.Marshallers;

namespace UnrealSharp.UCode;

/// <summary>
/// Simple Player Controller for a third person platforming game
/// Manages input mappings
/// Respawns the player character at the Player Start when it's destroyed
/// </summary>
[UClass(ClassFlags.Abstract), GeneratedType("PlatformingPlayerController", "UnrealSharp.UCode.PlatformingPlayerController")]
public partial class APlatformingPlayerController : UnrealSharp.Engine.APlayerController
{
    static readonly IntPtr NativeClassPtr;
    static APlatformingPlayerController()
    {
        NativeClassPtr = UCoreUObjectExporter.CallGetNativeClassFromName(typeof(APlatformingPlayerController).GetAssemblyName(), "UnrealSharp.UCode", "PlatformingPlayerController");
        DefaultMappingContexts_NativeProperty = FPropertyExporter.CallGetNativePropertyFromName(NativeClassPtr, "DefaultMappingContexts");
        DefaultMappingContexts_Offset = FPropertyExporter.CallGetPropertyOffset(DefaultMappingContexts_NativeProperty);
        MobileExcludedMappingContexts_NativeProperty = FPropertyExporter.CallGetNativePropertyFromName(NativeClassPtr, "MobileExcludedMappingContexts");
        MobileExcludedMappingContexts_Offset = FPropertyExporter.CallGetPropertyOffset(MobileExcludedMappingContexts_NativeProperty);
        IntPtr MobileControlsWidgetClass_NativeProperty = FPropertyExporter.CallGetNativePropertyFromName(NativeClassPtr, "MobileControlsWidgetClass");
        MobileControlsWidgetClass_Offset = FPropertyExporter.CallGetPropertyOffset(MobileControlsWidgetClass_NativeProperty);
        IntPtr CharacterClass_NativeProperty = FPropertyExporter.CallGetNativePropertyFromName(NativeClassPtr, "CharacterClass");
        CharacterClass_Offset = FPropertyExporter.CallGetPropertyOffset(CharacterClass_NativeProperty);
        OnPawnDestroyed_NativeFunction = UClassExporter.CallGetNativeFunctionFromClassAndName(NativeClassPtr, "OnPawnDestroyed");
        OnPawnDestroyed_ParamsSize = UFunctionExporter.CallGetNativeFunctionParamsSize(OnPawnDestroyed_NativeFunction);
        OnPawnDestroyed_DestroyedActor_Offset = FPropertyExporter.CallGetPropertyOffsetFromName(OnPawnDestroyed_NativeFunction, "DestroyedActor");
    }
    
    static int DefaultMappingContexts_Offset;
    static IntPtr DefaultMappingContexts_NativeProperty;
    ArrayMarshaller<UnrealSharp.EnhancedInput.UInputMappingContext> DefaultMappingContexts_Marshaller = null;
    
    /// <summary>
    /// Input mapping context for this player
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
    
    
    static int CharacterClass_Offset;
    
    /// <summary>
    /// Character class to respawn when the possessed pawn is destroyed
    /// </summary>
    protected TSubclassOf<UnrealSharp.UCode.APlatformingCharacter> CharacterClass
    {
        get
        {
            return SubclassOfMarshaller<UnrealSharp.UCode.APlatformingCharacter>.FromNative(IntPtr.Add(NativeObject, CharacterClass_Offset), 0);
        }
    }
    
    // OnPawnDestroyed
    static IntPtr OnPawnDestroyed_NativeFunction;
    static int OnPawnDestroyed_ParamsSize;
    static int OnPawnDestroyed_DestroyedActor_Offset;
    
    /// <summary>
    /// Called if the possessed pawn is destroyed
    /// </summary>
    [UFunction, GeneratedType("OnPawnDestroyed", "UnrealSharp.UCode.OnPawnDestroyed")]
    protected void OnPawnDestroyed(UnrealSharp.Engine.AActor destroyedActor)
    {
        unsafe
        {
            byte* paramsBufferAllocation = stackalloc byte[OnPawnDestroyed_ParamsSize];
            nint paramsBuffer = (nint) paramsBufferAllocation;
            ObjectMarshaller<UnrealSharp.Engine.AActor>.ToNative(IntPtr.Add(paramsBuffer, OnPawnDestroyed_DestroyedActor_Offset), 0, destroyedActor);
            
            UObjectExporter.CallInvokeNativeFunction(NativeObject, OnPawnDestroyed_NativeFunction, paramsBuffer, IntPtr.Zero);
            
        }
    }
    
    
}