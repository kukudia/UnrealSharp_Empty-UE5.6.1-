using UnrealSharp.Attributes;
using UnrealSharp.Core.Attributes;
using UnrealSharp.Interop;
using UnrealSharp.Core.Marshallers;

namespace UnrealSharp.UCode;

/// <summary>
/// An enhanced Third Person Character with the following functionality:
/// - Platforming game character movement physics
/// - Press and Hold Jump
/// - Double Jump
/// - Wall Jump
/// - Dash
/// </summary>
[UClass(ClassFlags.Abstract), GeneratedType("PlatformingCharacter", "UnrealSharp.UCode.PlatformingCharacter")]
public partial class APlatformingCharacter : UnrealSharp.Engine.ACharacter
{
    static readonly IntPtr NativeClassPtr;
    static APlatformingCharacter()
    {
        NativeClassPtr = UCoreUObjectExporter.CallGetNativeClassFromName(typeof(APlatformingCharacter).GetAssemblyName(), "UnrealSharp.UCode", "PlatformingCharacter");
        IntPtr CameraBoom_NativeProperty = FPropertyExporter.CallGetNativePropertyFromName(NativeClassPtr, "CameraBoom");
        CameraBoom_Offset = FPropertyExporter.CallGetPropertyOffset(CameraBoom_NativeProperty);
        IntPtr FollowCamera_NativeProperty = FPropertyExporter.CallGetNativePropertyFromName(NativeClassPtr, "FollowCamera");
        FollowCamera_Offset = FPropertyExporter.CallGetPropertyOffset(FollowCamera_NativeProperty);
        IntPtr JumpAction_NativeProperty = FPropertyExporter.CallGetNativePropertyFromName(NativeClassPtr, "JumpAction");
        JumpAction_Offset = FPropertyExporter.CallGetPropertyOffset(JumpAction_NativeProperty);
        IntPtr MoveAction_NativeProperty = FPropertyExporter.CallGetNativePropertyFromName(NativeClassPtr, "MoveAction");
        MoveAction_Offset = FPropertyExporter.CallGetPropertyOffset(MoveAction_NativeProperty);
        IntPtr LookAction_NativeProperty = FPropertyExporter.CallGetNativePropertyFromName(NativeClassPtr, "LookAction");
        LookAction_Offset = FPropertyExporter.CallGetPropertyOffset(LookAction_NativeProperty);
        IntPtr MouseLookAction_NativeProperty = FPropertyExporter.CallGetNativePropertyFromName(NativeClassPtr, "MouseLookAction");
        MouseLookAction_Offset = FPropertyExporter.CallGetPropertyOffset(MouseLookAction_NativeProperty);
        IntPtr DashAction_NativeProperty = FPropertyExporter.CallGetNativePropertyFromName(NativeClassPtr, "DashAction");
        DashAction_Offset = FPropertyExporter.CallGetPropertyOffset(DashAction_NativeProperty);
        IntPtr WallJumpTraceDistance_NativeProperty = FPropertyExporter.CallGetNativePropertyFromName(NativeClassPtr, "WallJumpTraceDistance");
        WallJumpTraceDistance_Offset = FPropertyExporter.CallGetPropertyOffset(WallJumpTraceDistance_NativeProperty);
        IntPtr WallJumpTraceRadius_NativeProperty = FPropertyExporter.CallGetNativePropertyFromName(NativeClassPtr, "WallJumpTraceRadius");
        WallJumpTraceRadius_Offset = FPropertyExporter.CallGetPropertyOffset(WallJumpTraceRadius_NativeProperty);
        IntPtr WallJumpBounceImpulse_NativeProperty = FPropertyExporter.CallGetNativePropertyFromName(NativeClassPtr, "WallJumpBounceImpulse");
        WallJumpBounceImpulse_Offset = FPropertyExporter.CallGetPropertyOffset(WallJumpBounceImpulse_NativeProperty);
        IntPtr WallJumpVerticalImpulse_NativeProperty = FPropertyExporter.CallGetNativePropertyFromName(NativeClassPtr, "WallJumpVerticalImpulse");
        WallJumpVerticalImpulse_Offset = FPropertyExporter.CallGetPropertyOffset(WallJumpVerticalImpulse_NativeProperty);
        IntPtr DelayBetweenWallJumps_NativeProperty = FPropertyExporter.CallGetNativePropertyFromName(NativeClassPtr, "DelayBetweenWallJumps");
        DelayBetweenWallJumps_Offset = FPropertyExporter.CallGetPropertyOffset(DelayBetweenWallJumps_NativeProperty);
        IntPtr DashMontage_NativeProperty = FPropertyExporter.CallGetNativePropertyFromName(NativeClassPtr, "DashMontage");
        DashMontage_Offset = FPropertyExporter.CallGetPropertyOffset(DashMontage_NativeProperty);
        IntPtr MaxCoyoteTime_NativeProperty = FPropertyExporter.CallGetNativePropertyFromName(NativeClassPtr, "MaxCoyoteTime");
        MaxCoyoteTime_Offset = FPropertyExporter.CallGetPropertyOffset(MaxCoyoteTime_NativeProperty);
        DoMove_NativeFunction = UClassExporter.CallGetNativeFunctionFromClassAndName(NativeClassPtr, "DoMove");
        DoMove_ParamsSize = UFunctionExporter.CallGetNativeFunctionParamsSize(DoMove_NativeFunction);
        DoMove_Right_Offset = FPropertyExporter.CallGetPropertyOffsetFromName(DoMove_NativeFunction, "Right");
        DoMove_Forward_Offset = FPropertyExporter.CallGetPropertyOffsetFromName(DoMove_NativeFunction, "Forward");
        DoLook_NativeFunction = UClassExporter.CallGetNativeFunctionFromClassAndName(NativeClassPtr, "DoLook");
        DoLook_ParamsSize = UFunctionExporter.CallGetNativeFunctionParamsSize(DoLook_NativeFunction);
        DoLook_Yaw_Offset = FPropertyExporter.CallGetPropertyOffsetFromName(DoLook_NativeFunction, "Yaw");
        DoLook_Pitch_Offset = FPropertyExporter.CallGetPropertyOffsetFromName(DoLook_NativeFunction, "Pitch");
        DoDash_NativeFunction = UClassExporter.CallGetNativeFunctionFromClassAndName(NativeClassPtr, "DoDash");
        DoJumpStart_NativeFunction = UClassExporter.CallGetNativeFunctionFromClassAndName(NativeClassPtr, "DoJumpStart");
        DoJumpEnd_NativeFunction = UClassExporter.CallGetNativeFunctionFromClassAndName(NativeClassPtr, "DoJumpEnd");
        HasDoubleJumped_NativeFunction = UClassExporter.CallGetNativeFunctionFromClassAndName(NativeClassPtr, "HasDoubleJumped");
        HasDoubleJumped_ParamsSize = UFunctionExporter.CallGetNativeFunctionParamsSize(HasDoubleJumped_NativeFunction);
        HasDoubleJumped_ReturnValue_Offset = FPropertyExporter.CallGetPropertyOffsetFromName(HasDoubleJumped_NativeFunction, "ReturnValue");
        HasWallJumped_NativeFunction = UClassExporter.CallGetNativeFunctionFromClassAndName(NativeClassPtr, "HasWallJumped");
        HasWallJumped_ParamsSize = UFunctionExporter.CallGetNativeFunctionParamsSize(HasWallJumped_NativeFunction);
        HasWallJumped_ReturnValue_Offset = FPropertyExporter.CallGetPropertyOffsetFromName(HasWallJumped_NativeFunction, "ReturnValue");
        IntPtr SetJumpTrailState_NativeFunction = UClassExporter.CallGetNativeFunctionFromClassAndName(NativeClassPtr, "SetJumpTrailState");
        SetJumpTrailState_ParamsSize = UFunctionExporter.CallGetNativeFunctionParamsSize(SetJumpTrailState_NativeFunction);
        SetJumpTrailState_bEnabled_Offset = FPropertyExporter.CallGetPropertyOffsetFromName(SetJumpTrailState_NativeFunction, "bEnabled");
    }
    
    static int CameraBoom_Offset;
    
    /// <summary>
    /// Camera boom positioning the camera behind the character
    /// </summary>
    public UnrealSharp.Engine.USpringArmComponent CameraBoom
    {
        get
        {
            return ObjectMarshaller<UnrealSharp.Engine.USpringArmComponent>.FromNative(IntPtr.Add(NativeObject, CameraBoom_Offset), 0);
        }
    }
    
    
    static int FollowCamera_Offset;
    
    /// <summary>
    /// Follow camera
    /// </summary>
    public UnrealSharp.Engine.UCameraComponent FollowCamera
    {
        get
        {
            return ObjectMarshaller<UnrealSharp.Engine.UCameraComponent>.FromNative(IntPtr.Add(NativeObject, FollowCamera_Offset), 0);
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
    
    
    static int LookAction_Offset;
    
    /// <summary>
    /// Look Input Action
    /// </summary>
    protected UnrealSharp.EnhancedInput.UInputAction LookAction
    {
        get
        {
            return ObjectMarshaller<UnrealSharp.EnhancedInput.UInputAction>.FromNative(IntPtr.Add(NativeObject, LookAction_Offset), 0);
        }
    }
    
    
    static int MouseLookAction_Offset;
    
    /// <summary>
    /// Mouse Look Input Action
    /// </summary>
    protected UnrealSharp.EnhancedInput.UInputAction MouseLookAction
    {
        get
        {
            return ObjectMarshaller<UnrealSharp.EnhancedInput.UInputAction>.FromNative(IntPtr.Add(NativeObject, MouseLookAction_Offset), 0);
        }
    }
    
    
    static int DashAction_Offset;
    
    /// <summary>
    /// Dash Input Action
    /// </summary>
    protected UnrealSharp.EnhancedInput.UInputAction DashAction
    {
        get
        {
            return ObjectMarshaller<UnrealSharp.EnhancedInput.UInputAction>.FromNative(IntPtr.Add(NativeObject, DashAction_Offset), 0);
        }
    }
    
    
    static int WallJumpTraceDistance_Offset;
    
    /// <summary>
    /// Distance to trace ahead of the character to look for walls to jump from
    /// </summary>
    protected float WallJumpTraceDistance
    {
        get
        {
            return BlittableMarshaller<float>.FromNative(IntPtr.Add(NativeObject, WallJumpTraceDistance_Offset), 0);
        }
    }
    
    
    static int WallJumpTraceRadius_Offset;
    
    /// <summary>
    /// Radius of the wall jump sphere trace check
    /// </summary>
    protected float WallJumpTraceRadius
    {
        get
        {
            return BlittableMarshaller<float>.FromNative(IntPtr.Add(NativeObject, WallJumpTraceRadius_Offset), 0);
        }
    }
    
    
    static int WallJumpBounceImpulse_Offset;
    
    /// <summary>
    /// Impulse to apply away from the wall when wall jumping
    /// </summary>
    protected float WallJumpBounceImpulse
    {
        get
        {
            return BlittableMarshaller<float>.FromNative(IntPtr.Add(NativeObject, WallJumpBounceImpulse_Offset), 0);
        }
    }
    
    
    static int WallJumpVerticalImpulse_Offset;
    
    /// <summary>
    /// Vertical impulse to apply when wall jumping
    /// </summary>
    protected float WallJumpVerticalImpulse
    {
        get
        {
            return BlittableMarshaller<float>.FromNative(IntPtr.Add(NativeObject, WallJumpVerticalImpulse_Offset), 0);
        }
    }
    
    
    static int DelayBetweenWallJumps_Offset;
    
    /// <summary>
    /// Time to ignore jump inputs after a wall jump
    /// </summary>
    protected float DelayBetweenWallJumps
    {
        get
        {
            return BlittableMarshaller<float>.FromNative(IntPtr.Add(NativeObject, DelayBetweenWallJumps_Offset), 0);
        }
    }
    
    
    static int DashMontage_Offset;
    
    /// <summary>
    /// AnimMontage to use for the Dash action
    /// </summary>
    protected UnrealSharp.Engine.UAnimMontage DashMontage
    {
        get
        {
            return ObjectMarshaller<UnrealSharp.Engine.UAnimMontage>.FromNative(IntPtr.Add(NativeObject, DashMontage_Offset), 0);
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
    static int DoMove_Right_Offset;
    static int DoMove_Forward_Offset;
    
    /// <summary>
    /// Handles move inputs from either controls or UI interfaces
    /// </summary>
    [UFunction, GeneratedType("DoMove", "UnrealSharp.UCode.DoMove")]
    public void DoMove(float right, float forward)
    {
        unsafe
        {
            byte* paramsBufferAllocation = stackalloc byte[DoMove_ParamsSize];
            nint paramsBuffer = (nint) paramsBufferAllocation;
            BlittableMarshaller<float>.ToNative(IntPtr.Add(paramsBuffer, DoMove_Right_Offset), 0, right);
            BlittableMarshaller<float>.ToNative(IntPtr.Add(paramsBuffer, DoMove_Forward_Offset), 0, forward);
            
            UObjectExporter.CallInvokeNativeFunction(NativeObject, DoMove_NativeFunction, paramsBuffer, IntPtr.Zero);
            
        }
    }
    
    // DoLook
    static IntPtr DoLook_NativeFunction;
    static int DoLook_ParamsSize;
    static int DoLook_Yaw_Offset;
    static int DoLook_Pitch_Offset;
    
    /// <summary>
    /// Handles look inputs from either controls or UI interfaces
    /// </summary>
    [UFunction, GeneratedType("DoLook", "UnrealSharp.UCode.DoLook")]
    public void DoLook(float yaw, float pitch)
    {
        unsafe
        {
            byte* paramsBufferAllocation = stackalloc byte[DoLook_ParamsSize];
            nint paramsBuffer = (nint) paramsBufferAllocation;
            BlittableMarshaller<float>.ToNative(IntPtr.Add(paramsBuffer, DoLook_Yaw_Offset), 0, yaw);
            BlittableMarshaller<float>.ToNative(IntPtr.Add(paramsBuffer, DoLook_Pitch_Offset), 0, pitch);
            
            UObjectExporter.CallInvokeNativeFunction(NativeObject, DoLook_NativeFunction, paramsBuffer, IntPtr.Zero);
            
        }
    }
    
    // DoDash
    static IntPtr DoDash_NativeFunction;
    
    /// <summary>
    /// Handles dash inputs from either controls or UI interfaces
    /// </summary>
    [UFunction, GeneratedType("DoDash", "UnrealSharp.UCode.DoDash")]
    public void DoDash()
    {
        unsafe
        {
            UObjectExporter.CallInvokeNativeFunction(NativeObject, DoDash_NativeFunction, IntPtr.Zero, IntPtr.Zero);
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
    
    // SetJumpTrailState
    IntPtr SetJumpTrailState_InstanceFunction;
    static int SetJumpTrailState_ParamsSize;
    static int SetJumpTrailState_bEnabled_Offset;
    
    /// <summary>
    /// Passes control to Blueprint to enable or disable jump trails
    /// </summary>
    [UFunction(FunctionFlags.BlueprintEvent), GeneratedType("SetJumpTrailState", "UnrealSharp.UCode.SetJumpTrailState")]
    protected virtual void SetJumpTrailState(bool enabled)
    {
        if (SetJumpTrailState_InstanceFunction == IntPtr.Zero)
        {
            SetJumpTrailState_InstanceFunction = UClassExporter.CallGetNativeFunctionFromInstanceAndName(NativeObject, "SetJumpTrailState");
        }
        if (!UFunctionExporter.IsFunctionImplemented(SetJumpTrailState_InstanceFunction))
        {
            throw new System.NotImplementedException("Tried calling PlatformingCharacter.SetJumpTrailState which is not implemented in C# or Blueprint!");
        }
        unsafe
        {
            byte* paramsBufferAllocation = stackalloc byte[SetJumpTrailState_ParamsSize];
            nint paramsBuffer = (nint) paramsBufferAllocation;
            BoolMarshaller.ToNative(IntPtr.Add(paramsBuffer, SetJumpTrailState_bEnabled_Offset), 0, enabled);
            
            UObjectExporter.CallInvokeNativeFunction(NativeObject, SetJumpTrailState_InstanceFunction, paramsBuffer, IntPtr.Zero);
            
        }
    }
    
    // Hide implementation function from Intellisense
    [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
    protected virtual void SetJumpTrailState_Implementation(bool enabled)
    {
    }
    void Invoke_SetJumpTrailState(IntPtr buffer, IntPtr returnBuffer)
    {
        unsafe
        {
            bool enabled =  BoolMarshaller.FromNative(IntPtr.Add(buffer, SetJumpTrailState_bEnabled_Offset), 0);
            SetJumpTrailState_Implementation(enabled);
        }
    }
    
    
}