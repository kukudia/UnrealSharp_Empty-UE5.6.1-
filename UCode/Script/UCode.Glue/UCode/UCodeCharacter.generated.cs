using UnrealSharp.Attributes;
using UnrealSharp.Core.Attributes;
using UnrealSharp.Interop;
using UnrealSharp.Core.Marshallers;

namespace UnrealSharp.UCode;

/// <summary>
/// A simple player-controllable third person character
/// Implements a controllable orbiting camera
/// </summary>
[UClass(ClassFlags.Abstract), GeneratedType("UCodeCharacter", "UnrealSharp.UCode.UCodeCharacter")]
public partial class AUCodeCharacter : UnrealSharp.Engine.ACharacter
{
    static readonly IntPtr NativeClassPtr;
    static AUCodeCharacter()
    {
        NativeClassPtr = UCoreUObjectExporter.CallGetNativeClassFromName(typeof(AUCodeCharacter).GetAssemblyName(), "UnrealSharp.UCode", "UCodeCharacter");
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
        DoMove_NativeFunction = UClassExporter.CallGetNativeFunctionFromClassAndName(NativeClassPtr, "DoMove");
        DoMove_ParamsSize = UFunctionExporter.CallGetNativeFunctionParamsSize(DoMove_NativeFunction);
        DoMove_Right_Offset = FPropertyExporter.CallGetPropertyOffsetFromName(DoMove_NativeFunction, "Right");
        DoMove_Forward_Offset = FPropertyExporter.CallGetPropertyOffsetFromName(DoMove_NativeFunction, "Forward");
        DoLook_NativeFunction = UClassExporter.CallGetNativeFunctionFromClassAndName(NativeClassPtr, "DoLook");
        DoLook_ParamsSize = UFunctionExporter.CallGetNativeFunctionParamsSize(DoLook_NativeFunction);
        DoLook_Yaw_Offset = FPropertyExporter.CallGetPropertyOffsetFromName(DoLook_NativeFunction, "Yaw");
        DoLook_Pitch_Offset = FPropertyExporter.CallGetPropertyOffsetFromName(DoLook_NativeFunction, "Pitch");
        DoJumpStart_NativeFunction = UClassExporter.CallGetNativeFunctionFromClassAndName(NativeClassPtr, "DoJumpStart");
        DoJumpEnd_NativeFunction = UClassExporter.CallGetNativeFunctionFromClassAndName(NativeClassPtr, "DoJumpEnd");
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
    
    
}