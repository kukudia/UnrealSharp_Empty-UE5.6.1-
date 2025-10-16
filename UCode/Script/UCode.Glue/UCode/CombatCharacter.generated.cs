using UnrealSharp.Attributes;
using UnrealSharp.Core.Attributes;
using UnrealSharp.Interop;
using UnrealSharp.Core.Marshallers;

namespace UnrealSharp.UCode;

/// <summary>
/// An enhanced Third Person Character with melee combat capabilities:
/// - Combo attack string
/// - Press and hold charged attack
/// - Damage dealing and reaction
/// - Death
/// - Respawning
/// </summary>
[UClass(ClassFlags.Abstract), GeneratedType("CombatCharacter", "UnrealSharp.UCode.CombatCharacter")]
public partial class ACombatCharacter : UnrealSharp.Engine.ACharacter, UnrealSharp.UCode.ICombatAttacker, UnrealSharp.UCode.ICombatDamageable
{
    static readonly IntPtr NativeClassPtr;
    static ACombatCharacter()
    {
        NativeClassPtr = UCoreUObjectExporter.CallGetNativeClassFromName(typeof(ACombatCharacter).GetAssemblyName(), "UnrealSharp.UCode", "CombatCharacter");
        IntPtr CameraBoom_NativeProperty = FPropertyExporter.CallGetNativePropertyFromName(NativeClassPtr, "CameraBoom");
        CameraBoom_Offset = FPropertyExporter.CallGetPropertyOffset(CameraBoom_NativeProperty);
        IntPtr FollowCamera_NativeProperty = FPropertyExporter.CallGetNativePropertyFromName(NativeClassPtr, "FollowCamera");
        FollowCamera_Offset = FPropertyExporter.CallGetPropertyOffset(FollowCamera_NativeProperty);
        IntPtr LifeBar_NativeProperty = FPropertyExporter.CallGetNativePropertyFromName(NativeClassPtr, "LifeBar");
        LifeBar_Offset = FPropertyExporter.CallGetPropertyOffset(LifeBar_NativeProperty);
        IntPtr JumpAction_NativeProperty = FPropertyExporter.CallGetNativePropertyFromName(NativeClassPtr, "JumpAction");
        JumpAction_Offset = FPropertyExporter.CallGetPropertyOffset(JumpAction_NativeProperty);
        IntPtr MoveAction_NativeProperty = FPropertyExporter.CallGetNativePropertyFromName(NativeClassPtr, "MoveAction");
        MoveAction_Offset = FPropertyExporter.CallGetPropertyOffset(MoveAction_NativeProperty);
        IntPtr LookAction_NativeProperty = FPropertyExporter.CallGetNativePropertyFromName(NativeClassPtr, "LookAction");
        LookAction_Offset = FPropertyExporter.CallGetPropertyOffset(LookAction_NativeProperty);
        IntPtr MouseLookAction_NativeProperty = FPropertyExporter.CallGetNativePropertyFromName(NativeClassPtr, "MouseLookAction");
        MouseLookAction_Offset = FPropertyExporter.CallGetPropertyOffset(MouseLookAction_NativeProperty);
        IntPtr ComboAttackAction_NativeProperty = FPropertyExporter.CallGetNativePropertyFromName(NativeClassPtr, "ComboAttackAction");
        ComboAttackAction_Offset = FPropertyExporter.CallGetPropertyOffset(ComboAttackAction_NativeProperty);
        IntPtr ChargedAttackAction_NativeProperty = FPropertyExporter.CallGetNativePropertyFromName(NativeClassPtr, "ChargedAttackAction");
        ChargedAttackAction_Offset = FPropertyExporter.CallGetPropertyOffset(ChargedAttackAction_NativeProperty);
        IntPtr MaxHP_NativeProperty = FPropertyExporter.CallGetNativePropertyFromName(NativeClassPtr, "MaxHP");
        MaxHP_Offset = FPropertyExporter.CallGetPropertyOffset(MaxHP_NativeProperty);
        IntPtr CurrentHP_NativeProperty = FPropertyExporter.CallGetNativePropertyFromName(NativeClassPtr, "CurrentHP");
        CurrentHP_Offset = FPropertyExporter.CallGetPropertyOffset(CurrentHP_NativeProperty);
        IntPtr LifeBarColor_NativeProperty = FPropertyExporter.CallGetNativePropertyFromName(NativeClassPtr, "LifeBarColor");
        LifeBarColor_Offset = FPropertyExporter.CallGetPropertyOffset(LifeBarColor_NativeProperty);
        IntPtr PelvisBoneName_NativeProperty = FPropertyExporter.CallGetNativePropertyFromName(NativeClassPtr, "PelvisBoneName");
        PelvisBoneName_Offset = FPropertyExporter.CallGetPropertyOffset(PelvisBoneName_NativeProperty);
        IntPtr LifeBarWidget_NativeProperty = FPropertyExporter.CallGetNativePropertyFromName(NativeClassPtr, "LifeBarWidget");
        LifeBarWidget_Offset = FPropertyExporter.CallGetPropertyOffset(LifeBarWidget_NativeProperty);
        IntPtr AttackInputCacheTimeTolerance_NativeProperty = FPropertyExporter.CallGetNativePropertyFromName(NativeClassPtr, "AttackInputCacheTimeTolerance");
        AttackInputCacheTimeTolerance_Offset = FPropertyExporter.CallGetPropertyOffset(AttackInputCacheTimeTolerance_NativeProperty);
        IntPtr MeleeTraceDistance_NativeProperty = FPropertyExporter.CallGetNativePropertyFromName(NativeClassPtr, "MeleeTraceDistance");
        MeleeTraceDistance_Offset = FPropertyExporter.CallGetPropertyOffset(MeleeTraceDistance_NativeProperty);
        IntPtr MeleeTraceRadius_NativeProperty = FPropertyExporter.CallGetNativePropertyFromName(NativeClassPtr, "MeleeTraceRadius");
        MeleeTraceRadius_Offset = FPropertyExporter.CallGetPropertyOffset(MeleeTraceRadius_NativeProperty);
        IntPtr MeleeDamage_NativeProperty = FPropertyExporter.CallGetNativePropertyFromName(NativeClassPtr, "MeleeDamage");
        MeleeDamage_Offset = FPropertyExporter.CallGetPropertyOffset(MeleeDamage_NativeProperty);
        IntPtr MeleeKnockbackImpulse_NativeProperty = FPropertyExporter.CallGetNativePropertyFromName(NativeClassPtr, "MeleeKnockbackImpulse");
        MeleeKnockbackImpulse_Offset = FPropertyExporter.CallGetPropertyOffset(MeleeKnockbackImpulse_NativeProperty);
        IntPtr MeleeLaunchImpulse_NativeProperty = FPropertyExporter.CallGetNativePropertyFromName(NativeClassPtr, "MeleeLaunchImpulse");
        MeleeLaunchImpulse_Offset = FPropertyExporter.CallGetPropertyOffset(MeleeLaunchImpulse_NativeProperty);
        IntPtr ComboAttackMontage_NativeProperty = FPropertyExporter.CallGetNativePropertyFromName(NativeClassPtr, "ComboAttackMontage");
        ComboAttackMontage_Offset = FPropertyExporter.CallGetPropertyOffset(ComboAttackMontage_NativeProperty);
        ComboSectionNames_NativeProperty = FPropertyExporter.CallGetNativePropertyFromName(NativeClassPtr, "ComboSectionNames");
        ComboSectionNames_Offset = FPropertyExporter.CallGetPropertyOffset(ComboSectionNames_NativeProperty);
        IntPtr ComboInputCacheTimeTolerance_NativeProperty = FPropertyExporter.CallGetNativePropertyFromName(NativeClassPtr, "ComboInputCacheTimeTolerance");
        ComboInputCacheTimeTolerance_Offset = FPropertyExporter.CallGetPropertyOffset(ComboInputCacheTimeTolerance_NativeProperty);
        IntPtr ChargedAttackMontage_NativeProperty = FPropertyExporter.CallGetNativePropertyFromName(NativeClassPtr, "ChargedAttackMontage");
        ChargedAttackMontage_Offset = FPropertyExporter.CallGetPropertyOffset(ChargedAttackMontage_NativeProperty);
        IntPtr ChargeLoopSection_NativeProperty = FPropertyExporter.CallGetNativePropertyFromName(NativeClassPtr, "ChargeLoopSection");
        ChargeLoopSection_Offset = FPropertyExporter.CallGetPropertyOffset(ChargeLoopSection_NativeProperty);
        IntPtr ChargeAttackSection_NativeProperty = FPropertyExporter.CallGetNativePropertyFromName(NativeClassPtr, "ChargeAttackSection");
        ChargeAttackSection_Offset = FPropertyExporter.CallGetPropertyOffset(ChargeAttackSection_NativeProperty);
        IntPtr DeathCameraDistance_NativeProperty = FPropertyExporter.CallGetNativePropertyFromName(NativeClassPtr, "DeathCameraDistance");
        DeathCameraDistance_Offset = FPropertyExporter.CallGetPropertyOffset(DeathCameraDistance_NativeProperty);
        IntPtr DefaultCameraDistance_NativeProperty = FPropertyExporter.CallGetNativePropertyFromName(NativeClassPtr, "DefaultCameraDistance");
        DefaultCameraDistance_Offset = FPropertyExporter.CallGetPropertyOffset(DefaultCameraDistance_NativeProperty);
        IntPtr RespawnTime_NativeProperty = FPropertyExporter.CallGetNativePropertyFromName(NativeClassPtr, "RespawnTime");
        RespawnTime_Offset = FPropertyExporter.CallGetPropertyOffset(RespawnTime_NativeProperty);
        DoMove_NativeFunction = UClassExporter.CallGetNativeFunctionFromClassAndName(NativeClassPtr, "DoMove");
        DoMove_ParamsSize = UFunctionExporter.CallGetNativeFunctionParamsSize(DoMove_NativeFunction);
        DoMove_Right_Offset = FPropertyExporter.CallGetPropertyOffsetFromName(DoMove_NativeFunction, "Right");
        DoMove_Forward_Offset = FPropertyExporter.CallGetPropertyOffsetFromName(DoMove_NativeFunction, "Forward");
        DoLook_NativeFunction = UClassExporter.CallGetNativeFunctionFromClassAndName(NativeClassPtr, "DoLook");
        DoLook_ParamsSize = UFunctionExporter.CallGetNativeFunctionParamsSize(DoLook_NativeFunction);
        DoLook_Yaw_Offset = FPropertyExporter.CallGetPropertyOffsetFromName(DoLook_NativeFunction, "Yaw");
        DoLook_Pitch_Offset = FPropertyExporter.CallGetPropertyOffsetFromName(DoLook_NativeFunction, "Pitch");
        DoComboAttackStart_NativeFunction = UClassExporter.CallGetNativeFunctionFromClassAndName(NativeClassPtr, "DoComboAttackStart");
        DoComboAttackEnd_NativeFunction = UClassExporter.CallGetNativeFunctionFromClassAndName(NativeClassPtr, "DoComboAttackEnd");
        DoChargedAttackStart_NativeFunction = UClassExporter.CallGetNativeFunctionFromClassAndName(NativeClassPtr, "DoChargedAttackStart");
        DoChargedAttackEnd_NativeFunction = UClassExporter.CallGetNativeFunctionFromClassAndName(NativeClassPtr, "DoChargedAttackEnd");
        DoAttackTrace_NativeFunction = UClassExporter.CallGetNativeFunctionFromClassAndName(NativeClassPtr, "DoAttackTrace");
        DoAttackTrace_ParamsSize = UFunctionExporter.CallGetNativeFunctionParamsSize(DoAttackTrace_NativeFunction);
        DoAttackTrace_DamageSourceBone_Offset = FPropertyExporter.CallGetPropertyOffsetFromName(DoAttackTrace_NativeFunction, "DamageSourceBone");
        CheckCombo_NativeFunction = UClassExporter.CallGetNativeFunctionFromClassAndName(NativeClassPtr, "CheckCombo");
        CheckChargedAttack_NativeFunction = UClassExporter.CallGetNativeFunctionFromClassAndName(NativeClassPtr, "CheckChargedAttack");
        ApplyDamage_NativeFunction = UClassExporter.CallGetNativeFunctionFromClassAndName(NativeClassPtr, "ApplyDamage");
        ApplyDamage_ParamsSize = UFunctionExporter.CallGetNativeFunctionParamsSize(ApplyDamage_NativeFunction);
        ApplyDamage_Damage_Offset = FPropertyExporter.CallGetPropertyOffsetFromName(ApplyDamage_NativeFunction, "Damage");
        ApplyDamage_DamageCauser_Offset = FPropertyExporter.CallGetPropertyOffsetFromName(ApplyDamage_NativeFunction, "DamageCauser");
        ApplyDamage_DamageLocation_Offset = FPropertyExporter.CallGetPropertyOffsetFromName(ApplyDamage_NativeFunction, "DamageLocation");
        ApplyDamage_DamageImpulse_Offset = FPropertyExporter.CallGetPropertyOffsetFromName(ApplyDamage_NativeFunction, "DamageImpulse");
        HandleDeath_NativeFunction = UClassExporter.CallGetNativeFunctionFromClassAndName(NativeClassPtr, "HandleDeath");
        ApplyHealing_NativeFunction = UClassExporter.CallGetNativeFunctionFromClassAndName(NativeClassPtr, "ApplyHealing");
        ApplyHealing_ParamsSize = UFunctionExporter.CallGetNativeFunctionParamsSize(ApplyHealing_NativeFunction);
        ApplyHealing_Healing_Offset = FPropertyExporter.CallGetPropertyOffsetFromName(ApplyHealing_NativeFunction, "Healing");
        ApplyHealing_Healer_Offset = FPropertyExporter.CallGetPropertyOffsetFromName(ApplyHealing_NativeFunction, "Healer");
        IntPtr DealtDamage_NativeFunction = UClassExporter.CallGetNativeFunctionFromClassAndName(NativeClassPtr, "DealtDamage");
        DealtDamage_ParamsSize = UFunctionExporter.CallGetNativeFunctionParamsSize(DealtDamage_NativeFunction);
        DealtDamage_Damage_Offset = FPropertyExporter.CallGetPropertyOffsetFromName(DealtDamage_NativeFunction, "Damage");
        DealtDamage_ImpactPoint_Offset = FPropertyExporter.CallGetPropertyOffsetFromName(DealtDamage_NativeFunction, "ImpactPoint");
        IntPtr ReceivedDamage_NativeFunction = UClassExporter.CallGetNativeFunctionFromClassAndName(NativeClassPtr, "ReceivedDamage");
        ReceivedDamage_ParamsSize = UFunctionExporter.CallGetNativeFunctionParamsSize(ReceivedDamage_NativeFunction);
        ReceivedDamage_Damage_Offset = FPropertyExporter.CallGetPropertyOffsetFromName(ReceivedDamage_NativeFunction, "Damage");
        ReceivedDamage_ImpactPoint_Offset = FPropertyExporter.CallGetPropertyOffsetFromName(ReceivedDamage_NativeFunction, "ImpactPoint");
        ReceivedDamage_DamageDirection_Offset = FPropertyExporter.CallGetPropertyOffsetFromName(ReceivedDamage_NativeFunction, "DamageDirection");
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
    
    
    static int LifeBar_Offset;
    
    /// <summary>
    /// Life bar widget component
    /// </summary>
    public UnrealSharp.UMG.UWidgetComponent LifeBar
    {
        get
        {
            return ObjectMarshaller<UnrealSharp.UMG.UWidgetComponent>.FromNative(IntPtr.Add(NativeObject, LifeBar_Offset), 0);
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
    
    
    static int ComboAttackAction_Offset;
    
    /// <summary>
    /// Combo Attack Input Action
    /// </summary>
    protected UnrealSharp.EnhancedInput.UInputAction ComboAttackAction
    {
        get
        {
            return ObjectMarshaller<UnrealSharp.EnhancedInput.UInputAction>.FromNative(IntPtr.Add(NativeObject, ComboAttackAction_Offset), 0);
        }
    }
    
    
    static int ChargedAttackAction_Offset;
    
    /// <summary>
    /// Charged Attack Input Action
    /// </summary>
    protected UnrealSharp.EnhancedInput.UInputAction ChargedAttackAction
    {
        get
        {
            return ObjectMarshaller<UnrealSharp.EnhancedInput.UInputAction>.FromNative(IntPtr.Add(NativeObject, ChargedAttackAction_Offset), 0);
        }
    }
    
    
    static int MaxHP_Offset;
    
    /// <summary>
    /// Max amount of HP the character will have on respawn
    /// </summary>
    protected float MaxHP
    {
        get
        {
            return BlittableMarshaller<float>.FromNative(IntPtr.Add(NativeObject, MaxHP_Offset), 0);
        }
    }
    
    
    static int CurrentHP_Offset;
    
    /// <summary>
    /// Current amount of HP the character has
    /// </summary>
    protected float CurrentHP
    {
        get
        {
            return BlittableMarshaller<float>.FromNative(IntPtr.Add(NativeObject, CurrentHP_Offset), 0);
        }
    }
    
    
    static int LifeBarColor_Offset;
    
    /// <summary>
    /// Life bar widget fill color
    /// </summary>
    protected UnrealSharp.CoreUObject.FLinearColor LifeBarColor
    {
        get
        {
            return StructMarshaller<UnrealSharp.CoreUObject.FLinearColor>.FromNative(IntPtr.Add(NativeObject, LifeBarColor_Offset), 0);
        }
    }
    
    
    static int PelvisBoneName_Offset;
    
    /// <summary>
    /// Name of the pelvis bone, for damage ragdoll physics
    /// </summary>
    protected FName PelvisBoneName
    {
        get
        {
            return BlittableMarshaller<FName>.FromNative(IntPtr.Add(NativeObject, PelvisBoneName_Offset), 0);
        }
    }
    
    
    static int LifeBarWidget_Offset;
    
    /// <summary>
    /// Pointer to the life bar widget
    /// </summary>
    protected UnrealSharp.UCode.UCombatLifeBar LifeBarWidget
    {
        get
        {
            return ObjectMarshaller<UnrealSharp.UCode.UCombatLifeBar>.FromNative(IntPtr.Add(NativeObject, LifeBarWidget_Offset), 0);
        }
    }
    
    
    static int AttackInputCacheTimeTolerance_Offset;
    
    /// <summary>
    /// Max amount of time that may elapse for a non-combo attack input to not be considered stale
    /// </summary>
    protected float AttackInputCacheTimeTolerance
    {
        get
        {
            return BlittableMarshaller<float>.FromNative(IntPtr.Add(NativeObject, AttackInputCacheTimeTolerance_Offset), 0);
        }
    }
    
    
    static int MeleeTraceDistance_Offset;
    
    /// <summary>
    /// Distance ahead of the character that melee attack sphere collision traces will extend
    /// </summary>
    protected float MeleeTraceDistance
    {
        get
        {
            return BlittableMarshaller<float>.FromNative(IntPtr.Add(NativeObject, MeleeTraceDistance_Offset), 0);
        }
    }
    
    
    static int MeleeTraceRadius_Offset;
    
    /// <summary>
    /// Radius of the sphere trace for melee attacks
    /// </summary>
    protected float MeleeTraceRadius
    {
        get
        {
            return BlittableMarshaller<float>.FromNative(IntPtr.Add(NativeObject, MeleeTraceRadius_Offset), 0);
        }
    }
    
    
    static int MeleeDamage_Offset;
    
    /// <summary>
    /// Amount of damage a melee attack will deal
    /// </summary>
    protected float MeleeDamage
    {
        get
        {
            return BlittableMarshaller<float>.FromNative(IntPtr.Add(NativeObject, MeleeDamage_Offset), 0);
        }
    }
    
    
    static int MeleeKnockbackImpulse_Offset;
    
    /// <summary>
    /// Amount of knockback impulse a melee attack will apply
    /// </summary>
    protected float MeleeKnockbackImpulse
    {
        get
        {
            return BlittableMarshaller<float>.FromNative(IntPtr.Add(NativeObject, MeleeKnockbackImpulse_Offset), 0);
        }
    }
    
    
    static int MeleeLaunchImpulse_Offset;
    
    /// <summary>
    /// Amount of upwards impulse a melee attack will apply
    /// </summary>
    protected float MeleeLaunchImpulse
    {
        get
        {
            return BlittableMarshaller<float>.FromNative(IntPtr.Add(NativeObject, MeleeLaunchImpulse_Offset), 0);
        }
    }
    
    
    static int ComboAttackMontage_Offset;
    
    /// <summary>
    /// AnimMontage that will play for combo attacks
    /// </summary>
    protected UnrealSharp.Engine.UAnimMontage ComboAttackMontage
    {
        get
        {
            return ObjectMarshaller<UnrealSharp.Engine.UAnimMontage>.FromNative(IntPtr.Add(NativeObject, ComboAttackMontage_Offset), 0);
        }
    }
    
    
    static int ComboSectionNames_Offset;
    static IntPtr ComboSectionNames_NativeProperty;
    ArrayMarshaller<FName> ComboSectionNames_Marshaller = null;
    
    /// <summary>
    /// Names of the AnimMontage sections that correspond to each stage of the combo attack
    /// </summary>
    protected System.Collections.Generic.IList<FName> ComboSectionNames
    {
        get
        {
            ComboSectionNames_Marshaller ??= new ArrayMarshaller<FName>(ComboSectionNames_NativeProperty, BlittableMarshaller<FName>.ToNative, BlittableMarshaller<FName>.FromNative);
            return ComboSectionNames_Marshaller.FromNative(IntPtr.Add(NativeObject, ComboSectionNames_Offset), 0);
        }
    }
    
    
    static int ComboInputCacheTimeTolerance_Offset;
    
    /// <summary>
    /// Max amount of time that may elapse for a combo attack input to not be considered stale
    /// </summary>
    protected float ComboInputCacheTimeTolerance
    {
        get
        {
            return BlittableMarshaller<float>.FromNative(IntPtr.Add(NativeObject, ComboInputCacheTimeTolerance_Offset), 0);
        }
    }
    
    
    static int ChargedAttackMontage_Offset;
    
    /// <summary>
    /// AnimMontage that will play for charged attacks
    /// </summary>
    protected UnrealSharp.Engine.UAnimMontage ChargedAttackMontage
    {
        get
        {
            return ObjectMarshaller<UnrealSharp.Engine.UAnimMontage>.FromNative(IntPtr.Add(NativeObject, ChargedAttackMontage_Offset), 0);
        }
    }
    
    
    static int ChargeLoopSection_Offset;
    
    /// <summary>
    /// Name of the AnimMontage section that corresponds to the charge loop
    /// </summary>
    protected FName ChargeLoopSection
    {
        get
        {
            return BlittableMarshaller<FName>.FromNative(IntPtr.Add(NativeObject, ChargeLoopSection_Offset), 0);
        }
    }
    
    
    static int ChargeAttackSection_Offset;
    
    /// <summary>
    /// Name of the AnimMontage section that corresponds to the attack
    /// </summary>
    protected FName ChargeAttackSection
    {
        get
        {
            return BlittableMarshaller<FName>.FromNative(IntPtr.Add(NativeObject, ChargeAttackSection_Offset), 0);
        }
    }
    
    
    static int DeathCameraDistance_Offset;
    
    /// <summary>
    /// Camera boom length while the character is dead
    /// </summary>
    protected float DeathCameraDistance
    {
        get
        {
            return BlittableMarshaller<float>.FromNative(IntPtr.Add(NativeObject, DeathCameraDistance_Offset), 0);
        }
    }
    
    
    static int DefaultCameraDistance_Offset;
    
    /// <summary>
    /// Camera boom length when the character respawns
    /// </summary>
    protected float DefaultCameraDistance
    {
        get
        {
            return BlittableMarshaller<float>.FromNative(IntPtr.Add(NativeObject, DefaultCameraDistance_Offset), 0);
        }
    }
    
    
    static int RespawnTime_Offset;
    
    /// <summary>
    /// Time to wait before respawning the character
    /// </summary>
    protected float RespawnTime
    {
        get
        {
            return BlittableMarshaller<float>.FromNative(IntPtr.Add(NativeObject, RespawnTime_Offset), 0);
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
    
    // DoComboAttackStart
    static IntPtr DoComboAttackStart_NativeFunction;
    
    /// <summary>
    /// Handles combo attack pressed from either controls or UI interfaces
    /// </summary>
    [UFunction, GeneratedType("DoComboAttackStart", "UnrealSharp.UCode.DoComboAttackStart")]
    public void DoComboAttackStart()
    {
        unsafe
        {
            UObjectExporter.CallInvokeNativeFunction(NativeObject, DoComboAttackStart_NativeFunction, IntPtr.Zero, IntPtr.Zero);
        }
    }
    
    // DoComboAttackEnd
    static IntPtr DoComboAttackEnd_NativeFunction;
    
    /// <summary>
    /// Handles combo attack released from either controls or UI interfaces
    /// </summary>
    [UFunction, GeneratedType("DoComboAttackEnd", "UnrealSharp.UCode.DoComboAttackEnd")]
    public void DoComboAttackEnd()
    {
        unsafe
        {
            UObjectExporter.CallInvokeNativeFunction(NativeObject, DoComboAttackEnd_NativeFunction, IntPtr.Zero, IntPtr.Zero);
        }
    }
    
    // DoChargedAttackStart
    static IntPtr DoChargedAttackStart_NativeFunction;
    
    /// <summary>
    /// Handles charged attack pressed from either controls or UI interfaces
    /// </summary>
    [UFunction, GeneratedType("DoChargedAttackStart", "UnrealSharp.UCode.DoChargedAttackStart")]
    public void DoChargedAttackStart()
    {
        unsafe
        {
            UObjectExporter.CallInvokeNativeFunction(NativeObject, DoChargedAttackStart_NativeFunction, IntPtr.Zero, IntPtr.Zero);
        }
    }
    
    // DoChargedAttackEnd
    static IntPtr DoChargedAttackEnd_NativeFunction;
    
    /// <summary>
    /// Handles charged attack released from either controls or UI interfaces
    /// </summary>
    [UFunction, GeneratedType("DoChargedAttackEnd", "UnrealSharp.UCode.DoChargedAttackEnd")]
    public void DoChargedAttackEnd()
    {
        unsafe
        {
            UObjectExporter.CallInvokeNativeFunction(NativeObject, DoChargedAttackEnd_NativeFunction, IntPtr.Zero, IntPtr.Zero);
        }
    }
    
    // DoAttackTrace
    static IntPtr DoAttackTrace_NativeFunction;
    static int DoAttackTrace_ParamsSize;
    static int DoAttackTrace_DamageSourceBone_Offset;
    
    /// <summary>
    /// Performs an attack's collision check. Usually called from a montage's AnimNotify
    /// </summary>
    [UFunction, GeneratedType("DoAttackTrace", "UnrealSharp.UCode.DoAttackTrace")]
    public void DoAttackTrace(FName damageSourceBone)
    {
        unsafe
        {
            byte* paramsBufferAllocation = stackalloc byte[DoAttackTrace_ParamsSize];
            nint paramsBuffer = (nint) paramsBufferAllocation;
            BlittableMarshaller<FName>.ToNative(IntPtr.Add(paramsBuffer, DoAttackTrace_DamageSourceBone_Offset), 0, damageSourceBone);
            
            UObjectExporter.CallInvokeNativeFunction(NativeObject, DoAttackTrace_NativeFunction, paramsBuffer, IntPtr.Zero);
            
        }
    }
    
    // CheckCombo
    static IntPtr CheckCombo_NativeFunction;
    
    /// <summary>
    /// Performs a combo attack's check to continue the string. Usually called from a montage's AnimNotify
    /// </summary>
    [UFunction, GeneratedType("CheckCombo", "UnrealSharp.UCode.CheckCombo")]
    public void CheckCombo()
    {
        unsafe
        {
            UObjectExporter.CallInvokeNativeFunction(NativeObject, CheckCombo_NativeFunction, IntPtr.Zero, IntPtr.Zero);
        }
    }
    
    // CheckChargedAttack
    static IntPtr CheckChargedAttack_NativeFunction;
    
    /// <summary>
    /// Performs a charged attack's check to loop the charge animation. Usually called from a montage's AnimNotify
    /// </summary>
    [UFunction, GeneratedType("CheckChargedAttack", "UnrealSharp.UCode.CheckChargedAttack")]
    public void CheckChargedAttack()
    {
        unsafe
        {
            UObjectExporter.CallInvokeNativeFunction(NativeObject, CheckChargedAttack_NativeFunction, IntPtr.Zero, IntPtr.Zero);
        }
    }
    
    // ApplyDamage
    static IntPtr ApplyDamage_NativeFunction;
    static int ApplyDamage_ParamsSize;
    static int ApplyDamage_Damage_Offset;
    static int ApplyDamage_DamageCauser_Offset;
    static int ApplyDamage_DamageLocation_Offset;
    static int ApplyDamage_DamageImpulse_Offset;
    
    /// <summary>
    /// Handles damage and knockback events
    /// </summary>
    [UFunction, GeneratedType("ApplyDamage", "UnrealSharp.UCode.ApplyDamage")]
    public void ApplyDamage(float damage, UnrealSharp.Engine.AActor damageCauser, UnrealSharp.CoreUObject.FVector damageLocation, UnrealSharp.CoreUObject.FVector damageImpulse)
    {
        unsafe
        {
            byte* paramsBufferAllocation = stackalloc byte[ApplyDamage_ParamsSize];
            nint paramsBuffer = (nint) paramsBufferAllocation;
            BlittableMarshaller<float>.ToNative(IntPtr.Add(paramsBuffer, ApplyDamage_Damage_Offset), 0, damage);
            ObjectMarshaller<UnrealSharp.Engine.AActor>.ToNative(IntPtr.Add(paramsBuffer, ApplyDamage_DamageCauser_Offset), 0, damageCauser);
            BlittableMarshaller<UnrealSharp.CoreUObject.FVector>.ToNative(IntPtr.Add(paramsBuffer, ApplyDamage_DamageLocation_Offset), 0, damageLocation);
            BlittableMarshaller<UnrealSharp.CoreUObject.FVector>.ToNative(IntPtr.Add(paramsBuffer, ApplyDamage_DamageImpulse_Offset), 0, damageImpulse);
            
            UObjectExporter.CallInvokeNativeFunctionOutParms(NativeObject, ApplyDamage_NativeFunction, paramsBuffer, IntPtr.Zero);
            
            
        }
    }
    
    // HandleDeath
    static IntPtr HandleDeath_NativeFunction;
    
    /// <summary>
    /// Handles death events
    /// </summary>
    [UFunction, GeneratedType("HandleDeath", "UnrealSharp.UCode.HandleDeath")]
    public void HandleDeath()
    {
        unsafe
        {
            UObjectExporter.CallInvokeNativeFunction(NativeObject, HandleDeath_NativeFunction, IntPtr.Zero, IntPtr.Zero);
        }
    }
    
    // ApplyHealing
    static IntPtr ApplyHealing_NativeFunction;
    static int ApplyHealing_ParamsSize;
    static int ApplyHealing_Healing_Offset;
    static int ApplyHealing_Healer_Offset;
    
    /// <summary>
    /// Handles healing events
    /// </summary>
    [UFunction, GeneratedType("ApplyHealing", "UnrealSharp.UCode.ApplyHealing")]
    public void ApplyHealing(float healing, UnrealSharp.Engine.AActor healer)
    {
        unsafe
        {
            byte* paramsBufferAllocation = stackalloc byte[ApplyHealing_ParamsSize];
            nint paramsBuffer = (nint) paramsBufferAllocation;
            BlittableMarshaller<float>.ToNative(IntPtr.Add(paramsBuffer, ApplyHealing_Healing_Offset), 0, healing);
            ObjectMarshaller<UnrealSharp.Engine.AActor>.ToNative(IntPtr.Add(paramsBuffer, ApplyHealing_Healer_Offset), 0, healer);
            
            UObjectExporter.CallInvokeNativeFunction(NativeObject, ApplyHealing_NativeFunction, paramsBuffer, IntPtr.Zero);
            
        }
    }
    
    // DealtDamage
    IntPtr DealtDamage_InstanceFunction;
    static int DealtDamage_ParamsSize;
    static int DealtDamage_Damage_Offset;
    static int DealtDamage_ImpactPoint_Offset;
    
    /// <summary>
    /// Blueprint handler to play damage dealt effects
    /// </summary>
    [UFunction(FunctionFlags.BlueprintEvent), GeneratedType("DealtDamage", "UnrealSharp.UCode.DealtDamage")]
    protected virtual void DealtDamage(float damage, UnrealSharp.CoreUObject.FVector impactPoint)
    {
        if (DealtDamage_InstanceFunction == IntPtr.Zero)
        {
            DealtDamage_InstanceFunction = UClassExporter.CallGetNativeFunctionFromInstanceAndName(NativeObject, "DealtDamage");
        }
        if (!UFunctionExporter.IsFunctionImplemented(DealtDamage_InstanceFunction))
        {
            throw new System.NotImplementedException("Tried calling CombatCharacter.DealtDamage which is not implemented in C# or Blueprint!");
        }
        unsafe
        {
            byte* paramsBufferAllocation = stackalloc byte[DealtDamage_ParamsSize];
            nint paramsBuffer = (nint) paramsBufferAllocation;
            BlittableMarshaller<float>.ToNative(IntPtr.Add(paramsBuffer, DealtDamage_Damage_Offset), 0, damage);
            BlittableMarshaller<UnrealSharp.CoreUObject.FVector>.ToNative(IntPtr.Add(paramsBuffer, DealtDamage_ImpactPoint_Offset), 0, impactPoint);
            
            UObjectExporter.CallInvokeNativeFunctionOutParms(NativeObject, DealtDamage_InstanceFunction, paramsBuffer, IntPtr.Zero);
            
            
        }
    }
    
    // Hide implementation function from Intellisense
    [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
    protected virtual void DealtDamage_Implementation(float damage, UnrealSharp.CoreUObject.FVector impactPoint)
    {
    }
    void Invoke_DealtDamage(IntPtr buffer, IntPtr returnBuffer)
    {
        unsafe
        {
            float damage =  BlittableMarshaller<float>.FromNative(IntPtr.Add(buffer, DealtDamage_Damage_Offset), 0);
            UnrealSharp.CoreUObject.FVector impactPoint =  BlittableMarshaller<UnrealSharp.CoreUObject.FVector>.FromNative(IntPtr.Add(buffer, DealtDamage_ImpactPoint_Offset), 0);
            DealtDamage_Implementation(damage, impactPoint);
        }
    }
    
    // ReceivedDamage
    IntPtr ReceivedDamage_InstanceFunction;
    static int ReceivedDamage_ParamsSize;
    static int ReceivedDamage_Damage_Offset;
    static int ReceivedDamage_ImpactPoint_Offset;
    static int ReceivedDamage_DamageDirection_Offset;
    
    /// <summary>
    /// Blueprint handler to play damage received effects
    /// </summary>
    [UFunction(FunctionFlags.BlueprintEvent), GeneratedType("ReceivedDamage", "UnrealSharp.UCode.ReceivedDamage")]
    protected virtual void ReceivedDamage(float damage, UnrealSharp.CoreUObject.FVector impactPoint, UnrealSharp.CoreUObject.FVector damageDirection)
    {
        if (ReceivedDamage_InstanceFunction == IntPtr.Zero)
        {
            ReceivedDamage_InstanceFunction = UClassExporter.CallGetNativeFunctionFromInstanceAndName(NativeObject, "ReceivedDamage");
        }
        if (!UFunctionExporter.IsFunctionImplemented(ReceivedDamage_InstanceFunction))
        {
            throw new System.NotImplementedException("Tried calling CombatCharacter.ReceivedDamage which is not implemented in C# or Blueprint!");
        }
        unsafe
        {
            byte* paramsBufferAllocation = stackalloc byte[ReceivedDamage_ParamsSize];
            nint paramsBuffer = (nint) paramsBufferAllocation;
            BlittableMarshaller<float>.ToNative(IntPtr.Add(paramsBuffer, ReceivedDamage_Damage_Offset), 0, damage);
            BlittableMarshaller<UnrealSharp.CoreUObject.FVector>.ToNative(IntPtr.Add(paramsBuffer, ReceivedDamage_ImpactPoint_Offset), 0, impactPoint);
            BlittableMarshaller<UnrealSharp.CoreUObject.FVector>.ToNative(IntPtr.Add(paramsBuffer, ReceivedDamage_DamageDirection_Offset), 0, damageDirection);
            
            UObjectExporter.CallInvokeNativeFunctionOutParms(NativeObject, ReceivedDamage_InstanceFunction, paramsBuffer, IntPtr.Zero);
            
            
        }
    }
    
    // Hide implementation function from Intellisense
    [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
    protected virtual void ReceivedDamage_Implementation(float damage, UnrealSharp.CoreUObject.FVector impactPoint, UnrealSharp.CoreUObject.FVector damageDirection)
    {
    }
    void Invoke_ReceivedDamage(IntPtr buffer, IntPtr returnBuffer)
    {
        unsafe
        {
            float damage =  BlittableMarshaller<float>.FromNative(IntPtr.Add(buffer, ReceivedDamage_Damage_Offset), 0);
            UnrealSharp.CoreUObject.FVector impactPoint =  BlittableMarshaller<UnrealSharp.CoreUObject.FVector>.FromNative(IntPtr.Add(buffer, ReceivedDamage_ImpactPoint_Offset), 0);
            UnrealSharp.CoreUObject.FVector damageDirection =  BlittableMarshaller<UnrealSharp.CoreUObject.FVector>.FromNative(IntPtr.Add(buffer, ReceivedDamage_DamageDirection_Offset), 0);
            ReceivedDamage_Implementation(damage, impactPoint, damageDirection);
        }
    }
    
    
}