using UnrealSharp.Attributes;
using UnrealSharp.Core.Attributes;
using UnrealSharp.Interop;
using UnrealSharp.Core.Marshallers;

namespace UnrealSharp.UCode;

/// <summary>
/// A player-controllable character side scrolling game
/// </summary>
[UClass(ClassFlags.Abstract), GeneratedType("SideScrollingCharacter", "UnrealSharp.UCode.SideScrollingCharacter")]
public partial class ASideScrollingCharacter : UnrealSharp.Engine.ACharacter
{
    static readonly IntPtr NativeClassPtr;
    static ASideScrollingCharacter()
    {
        NativeClassPtr = UCoreUObjectExporter.CallGetNativeClassFromName(typeof(ASideScrollingCharacter).GetAssemblyName(), "UnrealSharp.UCode", "SideScrollingCharacter");
        IntPtr Camera_NativeProperty = FPropertyExporter.CallGetNativePropertyFromName(NativeClassPtr, "Camera");
        Camera_Offset = FPropertyExporter.CallGetPropertyOffset(Camera_NativeProperty);
        IntPtr MoveAction_NativeProperty = FPropertyExporter.CallGetNativePropertyFromName(NativeClassPtr, "MoveAction");
        MoveAction_Offset = FPropertyExporter.CallGetPropertyOffset(MoveAction_NativeProperty);
        IntPtr JumpAction_NativeProperty = FPropertyExporter.CallGetNativePropertyFromName(NativeClassPtr, "JumpAction");
        JumpAction_Offset = FPropertyExporter.CallGetPropertyOffset(JumpAction_NativeProperty);
        IntPtr DropAction_NativeProperty = FPropertyExporter.CallGetNativePropertyFromName(NativeClassPtr, "DropAction");
        DropAction_Offset = FPropertyExporter.CallGetPropertyOffset(DropAction_NativeProperty);
        IntPtr InteractAction_NativeProperty = FPropertyExporter.CallGetNativePropertyFromName(NativeClassPtr, "InteractAction");
        InteractAction_Offset = FPropertyExporter.CallGetPropertyOffset(InteractAction_NativeProperty);
        IntPtr JumpPushImpulse_NativeProperty = FPropertyExporter.CallGetNativePropertyFromName(NativeClassPtr, "JumpPushImpulse");
        JumpPushImpulse_Offset = FPropertyExporter.CallGetPropertyOffset(JumpPushImpulse_NativeProperty);
        IntPtr InteractionRadius_NativeProperty = FPropertyExporter.CallGetNativePropertyFromName(NativeClassPtr, "InteractionRadius");
        InteractionRadius_Offset = FPropertyExporter.CallGetPropertyOffset(InteractionRadius_NativeProperty);
        IntPtr DelayBetweenWallJumps_NativeProperty = FPropertyExporter.CallGetNativePropertyFromName(NativeClassPtr, "DelayBetweenWallJumps");
        DelayBetweenWallJumps_Offset = FPropertyExporter.CallGetPropertyOffset(DelayBetweenWallJumps_NativeProperty);
        IntPtr WallJumpTraceDistance_NativeProperty = FPropertyExporter.CallGetNativePropertyFromName(NativeClassPtr, "WallJumpTraceDistance");
        WallJumpTraceDistance_Offset = FPropertyExporter.CallGetPropertyOffset(WallJumpTraceDistance_NativeProperty);
        IntPtr WallJumpHorizontalImpulse_NativeProperty = FPropertyExporter.CallGetNativePropertyFromName(NativeClassPtr, "WallJumpHorizontalImpulse");
        WallJumpHorizontalImpulse_Offset = FPropertyExporter.CallGetPropertyOffset(WallJumpHorizontalImpulse_NativeProperty);
        IntPtr WallJumpVerticalMultiplier_NativeProperty = FPropertyExporter.CallGetNativePropertyFromName(NativeClassPtr, "WallJumpVerticalMultiplier");
        WallJumpVerticalMultiplier_Offset = FPropertyExporter.CallGetPropertyOffset(WallJumpVerticalMultiplier_NativeProperty);
        IntPtr SoftCollisionObjectType_NativeProperty = FPropertyExporter.CallGetNativePropertyFromName(NativeClassPtr, "SoftCollisionObjectType");
        SoftCollisionObjectType_Offset = FPropertyExporter.CallGetPropertyOffset(SoftCollisionObjectType_NativeProperty);
        IntPtr SoftCollisionTraceDistance_NativeProperty = FPropertyExporter.CallGetNativePropertyFromName(NativeClassPtr, "SoftCollisionTraceDistance");
        SoftCollisionTraceDistance_Offset = FPropertyExporter.CallGetPropertyOffset(SoftCollisionTraceDistance_NativeProperty);
        IntPtr MaxCoyoteTime_NativeProperty = FPropertyExporter.CallGetNativePropertyFromName(NativeClassPtr, "MaxCoyoteTime");
        MaxCoyoteTime_Offset = FPropertyExporter.CallGetPropertyOffset(MaxCoyoteTime_NativeProperty);
        DoMove_NativeFunction = UClassExporter.CallGetNativeFunctionFromClassAndName(NativeClassPtr, "DoMove");
        DoMove_ParamsSize = UFunctionExporter.CallGetNativeFunctionParamsSize(DoMove_NativeFunction);
        DoMove_Forward_Offset = FPropertyExporter.CallGetPropertyOffsetFromName(DoMove_NativeFunction, "Forward");
        DoDrop_NativeFunction = UClassExporter.CallGetNativeFunctionFromClassAndName(NativeClassPtr, "DoDrop");
        DoDrop_ParamsSize = UFunctionExporter.CallGetNativeFunctionParamsSize(DoDrop_NativeFunction);
        DoDrop_Value_Offset = FPropertyExporter.CallGetPropertyOffsetFromName(DoDrop_NativeFunction, "Value");
        DoJumpStart_NativeFunction = UClassExporter.CallGetNativeFunctionFromClassAndName(NativeClassPtr, "DoJumpStart");
        DoJumpEnd_NativeFunction = UClassExporter.CallGetNativeFunctionFromClassAndName(NativeClassPtr, "DoJumpEnd");
        DoInteract_NativeFunction = UClassExporter.CallGetNativeFunctionFromClassAndName(NativeClassPtr, "DoInteract");
        HasDoubleJumped_NativeFunction = UClassExporter.CallGetNativeFunctionFromClassAndName(NativeClassPtr, "HasDoubleJumped");
        HasDoubleJumped_ParamsSize = UFunctionExporter.CallGetNativeFunctionParamsSize(HasDoubleJumped_NativeFunction);
        HasDoubleJumped_ReturnValue_Offset = FPropertyExporter.CallGetPropertyOffsetFromName(HasDoubleJumped_NativeFunction, "ReturnValue");
        HasWallJumped_NativeFunction = UClassExporter.CallGetNativeFunctionFromClassAndName(NativeClassPtr, "HasWallJumped");
        HasWallJumped_ParamsSize = UFunctionExporter.CallGetNativeFunctionParamsSize(HasWallJumped_NativeFunction);
        HasWallJumped_ReturnValue_Offset = FPropertyExporter.CallGetPropertyOffsetFromName(HasWallJumped_NativeFunction, "ReturnValue");
    }
    
    static int Camera_Offset;
    
    /// <summary>
    /// Player camera
    /// </summary>
    public UnrealSharp.Engine.UCameraComponent Camera
    {
        get
        {
            return ObjectMarshaller<UnrealSharp.Engine.UCameraComponent>.FromNative(IntPtr.Add(NativeObject, Camera_Offset), 0);
        }
    }
    
    
    static int MoveAction_Offset;
    
    /// <summary>
    /// Move Input Action
    /// </summary>
    protected UnrealSharp.EnhancedInput.UInputAction MoveAction
    {
        get
        {
            return ObjectMarshaller<UnrealSharp.EnhancedInput.UInputAction>.FromNative(IntPtr.Add(NativeObject, MoveAction_Offset), 0);
        }
    }
    
    
    static int JumpAction_Offset;
    
    /// <summary>
    /// Jump Input Action
    /// </summary>
    protected UnrealSharp.EnhancedInput.UInputAction JumpAction
    {
        get
        {
            return ObjectMarshaller<UnrealSharp.EnhancedInput.UInputAction>.FromNative(IntPtr.Add(NativeObject, JumpAction_Offset), 0);
        }
    }
    
    
    static int DropAction_Offset;
    
    /// <summary>
    /// Drop from Platform Action
    /// </summary>
    protected UnrealSharp.EnhancedInput.UInputAction DropAction
    {
        get
        {
            return ObjectMarshaller<UnrealSharp.EnhancedInput.UInputAction>.FromNative(IntPtr.Add(NativeObject, DropAction_Offset), 0);
        }
    }
    
    
    static int InteractAction_Offset;
    
    /// <summary>
    /// Interact Input Action
    /// </summary>
    protected UnrealSharp.EnhancedInput.UInputAction InteractAction
    {
        get
        {
            return ObjectMarshaller<UnrealSharp.EnhancedInput.UInputAction>.FromNative(IntPtr.Add(NativeObject, InteractAction_Offset), 0);
        }
    }
    
    
    static int JumpPushImpulse_Offset;
    
    /// <summary>
    /// Impulse to manually push physics objects while we're in midair
    /// </summary>
    protected float JumpPushImpulse
    {
        get
        {
            return BlittableMarshaller<float>.FromNative(IntPtr.Add(NativeObject, JumpPushImpulse_Offset), 0);
        }
    }
    
    
    static int InteractionRadius_Offset;
    
    /// <summary>
    /// Max distance that interactive objects can be triggered
    /// </summary>
    protected float InteractionRadius
    {
        get
        {
            return BlittableMarshaller<float>.FromNative(IntPtr.Add(NativeObject, InteractionRadius_Offset), 0);
        }
    }
    
    
    static int DelayBetweenWallJumps_Offset;
    
    /// <summary>
    /// Time to disable input after a wall jump to preserve momentum
    /// </summary>
    protected float DelayBetweenWallJumps
    {
        get
        {
            return BlittableMarshaller<float>.FromNative(IntPtr.Add(NativeObject, DelayBetweenWallJumps_Offset), 0);
        }
    }
    
    
    static int WallJumpTraceDistance_Offset;
    
    /// <summary>
    /// Distance to trace ahead of the character for wall jumps
    /// </summary>
    protected float WallJumpTraceDistance
    {
        get
        {
            return BlittableMarshaller<float>.FromNative(IntPtr.Add(NativeObject, WallJumpTraceDistance_Offset), 0);
        }
    }
    
    
    static int WallJumpHorizontalImpulse_Offset;
    
    /// <summary>
    /// Horizontal impulse to apply to the character during wall jumps
    /// </summary>
    protected float WallJumpHorizontalImpulse
    {
        get
        {
            return BlittableMarshaller<float>.FromNative(IntPtr.Add(NativeObject, WallJumpHorizontalImpulse_Offset), 0);
        }
    }
    
    
    static int WallJumpVerticalMultiplier_Offset;
    
    /// <summary>
    /// Multiplies the jump Z velocity for wall jumps.
    /// </summary>
    protected float WallJumpVerticalMultiplier
    {
        get
        {
            return BlittableMarshaller<float>.FromNative(IntPtr.Add(NativeObject, WallJumpVerticalMultiplier_Offset), 0);
        }
    }
    
    
    static int SoftCollisionObjectType_Offset;
    
    /// <summary>
    /// Collision object type to use for soft collision traces (dropping down floors)
    /// </summary>
    protected UnrealSharp.Engine.ECollisionChannel SoftCollisionObjectType
    {
        get
        {
            return EnumMarshaller<UnrealSharp.Engine.ECollisionChannel>.FromNative(IntPtr.Add(NativeObject, SoftCollisionObjectType_Offset), 0);
        }
    }
    
    
    static int SoftCollisionTraceDistance_Offset;
    
    /// <summary>
    /// Distance to trace down during soft collision checks
    /// </summary>
    protected float SoftCollisionTraceDistance
    {
        get
        {
            return BlittableMarshaller<float>.FromNative(IntPtr.Add(NativeObject, SoftCollisionTraceDistance_Offset), 0);
        }
    }
    
    
    static int MaxCoyoteTime_Offset;
    
    /// <summary>
    /// Max amount of time that can pass since we started falling when we allow a regular jump
    /// </summary>
    protected float MaxCoyoteTime
    {
        get
        {
            return BlittableMarshaller<float>.FromNative(IntPtr.Add(NativeObject, MaxCoyoteTime_Offset), 0);
        }
    }
    
    // DoMove
    static IntPtr DoMove_NativeFunction;
    static int DoMove_ParamsSize;
    static int DoMove_Forward_Offset;
    
    /// <summary>
    /// Handles move inputs from either controls or UI interfaces
    /// </summary>
    [UFunction, GeneratedType("DoMove", "UnrealSharp.UCode.DoMove")]
    public void DoMove(float forward)
    {
        unsafe
        {
            byte* paramsBufferAllocation = stackalloc byte[DoMove_ParamsSize];
            nint paramsBuffer = (nint) paramsBufferAllocation;
            BlittableMarshaller<float>.ToNative(IntPtr.Add(paramsBuffer, DoMove_Forward_Offset), 0, forward);
            
            UObjectExporter.CallInvokeNativeFunction(NativeObject, DoMove_NativeFunction, paramsBuffer, IntPtr.Zero);
            
        }
    }
    
    // DoDrop
    static IntPtr DoDrop_NativeFunction;
    static int DoDrop_ParamsSize;
    static int DoDrop_Value_Offset;
    
    /// <summary>
    /// Handles drop inputs from either controls or UI interfaces
    /// </summary>
    [UFunction, GeneratedType("DoDrop", "UnrealSharp.UCode.DoDrop")]
    public void DoDrop(float value)
    {
        unsafe
        {
            byte* paramsBufferAllocation = stackalloc byte[DoDrop_ParamsSize];
            nint paramsBuffer = (nint) paramsBufferAllocation;
            BlittableMarshaller<float>.ToNative(IntPtr.Add(paramsBuffer, DoDrop_Value_Offset), 0, value);
            
            UObjectExporter.CallInvokeNativeFunction(NativeObject, DoDrop_NativeFunction, paramsBuffer, IntPtr.Zero);
            
        }
    }
    
    // DoJumpStart
    static IntPtr DoJumpStart_NativeFunction;
    
    /// <summary>
    /// Handles jump pressed inputs from either controls or UI interfaces
    /// </summary>
    [UFunction, GeneratedType("DoJumpStart", "UnrealSharp.UCode.DoJumpStart")]
    public void DoJumpStart()
    {
        unsafe
        {
            UObjectExporter.CallInvokeNativeFunction(NativeObject, DoJumpStart_NativeFunction, IntPtr.Zero, IntPtr.Zero);
        }
    }
    
    // DoJumpEnd
    static IntPtr DoJumpEnd_NativeFunction;
    
    /// <summary>
    /// Handles jump pressed inputs from either controls or UI interfaces
    /// </summary>
    [UFunction, GeneratedType("DoJumpEnd", "UnrealSharp.UCode.DoJumpEnd")]
    public void DoJumpEnd()
    {
        unsafe
        {
            UObjectExporter.CallInvokeNativeFunction(NativeObject, DoJumpEnd_NativeFunction, IntPtr.Zero, IntPtr.Zero);
        }
    }
    
    // DoInteract
    static IntPtr DoInteract_NativeFunction;
    
    /// <summary>
    /// Handles interact inputs from either controls or UI interfaces
    /// </summary>
    [UFunction, GeneratedType("DoInteract", "UnrealSharp.UCode.DoInteract")]
    public void DoInteract()
    {
        unsafe
        {
            UObjectExporter.CallInvokeNativeFunction(NativeObject, DoInteract_NativeFunction, IntPtr.Zero, IntPtr.Zero);
        }
    }
    
    // HasDoubleJumped
    static IntPtr HasDoubleJumped_NativeFunction;
    static int HasDoubleJumped_ParamsSize;
    static int HasDoubleJumped_ReturnValue_Offset;
    
    /// <summary>
    /// Returns true if the character has just double jumped
    /// </summary>
    [UFunction, GeneratedType("HasDoubleJumped", "UnrealSharp.UCode.HasDoubleJumped")]
    public bool HasDoubleJumped()
    {
        unsafe
        {
            byte* paramsBufferAllocation = stackalloc byte[HasDoubleJumped_ParamsSize];
            nint paramsBuffer = (nint) paramsBufferAllocation;
            
            UObjectExporter.CallInvokeNativeFunctionOutParms(NativeObject, HasDoubleJumped_NativeFunction, paramsBuffer, paramsBuffer + HasDoubleJumped_ReturnValue_Offset);
            
            bool returnValue;
            returnValue = BoolMarshaller.FromNative(IntPtr.Add(paramsBuffer, HasDoubleJumped_ReturnValue_Offset), 0);
            
            return returnValue;
        }
    }
    
    // HasWallJumped
    static IntPtr HasWallJumped_NativeFunction;
    static int HasWallJumped_ParamsSize;
    static int HasWallJumped_ReturnValue_Offset;
    
    /// <summary>
    /// Returns true if the character has just wall jumped
    /// </summary>
    [UFunction, GeneratedType("HasWallJumped", "UnrealSharp.UCode.HasWallJumped")]
    public bool HasWallJumped()
    {
        unsafe
        {
            byte* paramsBufferAllocation = stackalloc byte[HasWallJumped_ParamsSize];
            nint paramsBuffer = (nint) paramsBufferAllocation;
            
            UObjectExporter.CallInvokeNativeFunctionOutParms(NativeObject, HasWallJumped_NativeFunction, paramsBuffer, paramsBuffer + HasWallJumped_ReturnValue_Offset);
            
            bool returnValue;
            returnValue = BoolMarshaller.FromNative(IntPtr.Add(paramsBuffer, HasWallJumped_ReturnValue_Offset), 0);
            
            return returnValue;
        }
    }
    
    
}