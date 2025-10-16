using UnrealSharp.Attributes;
using UnrealSharp.Core.Attributes;
using UnrealSharp.Interop;
using UnrealSharp.Core.Marshallers;

namespace UnrealSharp.UCode;

/// <summary>
/// An AI-controlled character with combat capabilities.
/// Its bundled AI Controller runs logic through StateTree
/// </summary>
[UClass(ClassFlags.Abstract), GeneratedType("CombatEnemy", "UnrealSharp.UCode.CombatEnemy")]
public partial class ACombatEnemy : UnrealSharp.Engine.ACharacter, UnrealSharp.UCode.ICombatAttacker, UnrealSharp.UCode.ICombatDamageable
{
    static readonly IntPtr NativeClassPtr;
    static ACombatEnemy()
    {
        NativeClassPtr = UCoreUObjectExporter.CallGetNativeClassFromName(typeof(ACombatEnemy).GetAssemblyName(), "UnrealSharp.UCode", "CombatEnemy");
        IntPtr LifeBar_NativeProperty = FPropertyExporter.CallGetNativePropertyFromName(NativeClassPtr, "LifeBar");
        LifeBar_Offset = FPropertyExporter.CallGetPropertyOffset(LifeBar_NativeProperty);
        IntPtr MaxHP_NativeProperty = FPropertyExporter.CallGetNativePropertyFromName(NativeClassPtr, "MaxHP");
        MaxHP_Offset = FPropertyExporter.CallGetPropertyOffset(MaxHP_NativeProperty);
        IntPtr CurrentHP_NativeProperty = FPropertyExporter.CallGetNativePropertyFromName(NativeClassPtr, "CurrentHP");
        CurrentHP_Offset = FPropertyExporter.CallGetPropertyOffset(CurrentHP_NativeProperty);
        IntPtr PelvisBoneName_NativeProperty = FPropertyExporter.CallGetNativePropertyFromName(NativeClassPtr, "PelvisBoneName");
        PelvisBoneName_Offset = FPropertyExporter.CallGetPropertyOffset(PelvisBoneName_NativeProperty);
        IntPtr LifeBarWidget_NativeProperty = FPropertyExporter.CallGetNativePropertyFromName(NativeClassPtr, "LifeBarWidget");
        LifeBarWidget_Offset = FPropertyExporter.CallGetPropertyOffset(LifeBarWidget_NativeProperty);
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
        IntPtr ChargedAttackMontage_NativeProperty = FPropertyExporter.CallGetNativePropertyFromName(NativeClassPtr, "ChargedAttackMontage");
        ChargedAttackMontage_Offset = FPropertyExporter.CallGetPropertyOffset(ChargedAttackMontage_NativeProperty);
        IntPtr ChargeLoopSection_NativeProperty = FPropertyExporter.CallGetNativePropertyFromName(NativeClassPtr, "ChargeLoopSection");
        ChargeLoopSection_Offset = FPropertyExporter.CallGetPropertyOffset(ChargeLoopSection_NativeProperty);
        IntPtr ChargeAttackSection_NativeProperty = FPropertyExporter.CallGetNativePropertyFromName(NativeClassPtr, "ChargeAttackSection");
        ChargeAttackSection_Offset = FPropertyExporter.CallGetPropertyOffset(ChargeAttackSection_NativeProperty);
        IntPtr MinChargeLoops_NativeProperty = FPropertyExporter.CallGetNativePropertyFromName(NativeClassPtr, "MinChargeLoops");
        MinChargeLoops_Offset = FPropertyExporter.CallGetPropertyOffset(MinChargeLoops_NativeProperty);
        IntPtr MaxChargeLoops_NativeProperty = FPropertyExporter.CallGetNativePropertyFromName(NativeClassPtr, "MaxChargeLoops");
        MaxChargeLoops_Offset = FPropertyExporter.CallGetPropertyOffset(MaxChargeLoops_NativeProperty);
        IntPtr DeathRemovalTime_NativeProperty = FPropertyExporter.CallGetNativePropertyFromName(NativeClassPtr, "DeathRemovalTime");
        DeathRemovalTime_Offset = FPropertyExporter.CallGetPropertyOffset(DeathRemovalTime_NativeProperty);
        OnEnemyDied_NativeProperty = FPropertyExporter.CallGetNativePropertyFromName(NativeClassPtr, "OnEnemyDied");
        OnEnemyDied_Offset = FPropertyExporter.CallGetPropertyOffset(OnEnemyDied_NativeProperty);
        CheckCombo_NativeFunction = UClassExporter.CallGetNativeFunctionFromClassAndName(NativeClassPtr, "CheckCombo");
        CheckChargedAttack_NativeFunction = UClassExporter.CallGetNativeFunctionFromClassAndName(NativeClassPtr, "CheckChargedAttack");
        DoAttackTrace_NativeFunction = UClassExporter.CallGetNativeFunctionFromClassAndName(NativeClassPtr, "DoAttackTrace");
        DoAttackTrace_ParamsSize = UFunctionExporter.CallGetNativeFunctionParamsSize(DoAttackTrace_NativeFunction);
        DoAttackTrace_DamageSourceBone_Offset = FPropertyExporter.CallGetPropertyOffsetFromName(DoAttackTrace_NativeFunction, "DamageSourceBone");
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
        IntPtr ReceivedDamage_NativeFunction = UClassExporter.CallGetNativeFunctionFromClassAndName(NativeClassPtr, "ReceivedDamage");
        ReceivedDamage_ParamsSize = UFunctionExporter.CallGetNativeFunctionParamsSize(ReceivedDamage_NativeFunction);
        ReceivedDamage_Damage_Offset = FPropertyExporter.CallGetPropertyOffsetFromName(ReceivedDamage_NativeFunction, "Damage");
        ReceivedDamage_ImpactPoint_Offset = FPropertyExporter.CallGetPropertyOffsetFromName(ReceivedDamage_NativeFunction, "ImpactPoint");
        ReceivedDamage_DamageDirection_Offset = FPropertyExporter.CallGetPropertyOffsetFromName(ReceivedDamage_NativeFunction, "DamageDirection");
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
    public float CurrentHP
    {
        get
        {
            return BlittableMarshaller<float>.FromNative(IntPtr.Add(NativeObject, CurrentHP_Offset), 0);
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
    
    
    static int MinChargeLoops_Offset;
    
    /// <summary>
    /// Minimum number of charge animation loops that will be played by the AI
    /// </summary>
    protected int MinChargeLoops
    {
        get
        {
            return BlittableMarshaller<int>.FromNative(IntPtr.Add(NativeObject, MinChargeLoops_Offset), 0);
        }
    }
    
    
    static int MaxChargeLoops_Offset;
    
    /// <summary>
    /// Maximum number of charge animation loops that will be played by the AI
    /// </summary>
    protected int MaxChargeLoops
    {
        get
        {
            return BlittableMarshaller<int>.FromNative(IntPtr.Add(NativeObject, MaxChargeLoops_Offset), 0);
        }
    }
    
    
    static int DeathRemovalTime_Offset;
    
    /// <summary>
    /// Time to wait before removing this character from the level after it dies
    /// </summary>
    protected float DeathRemovalTime
    {
        get
        {
            return BlittableMarshaller<float>.FromNative(IntPtr.Add(NativeObject, DeathRemovalTime_Offset), 0);
        }
    }
    
    
    static int OnEnemyDied_Offset;
    static IntPtr OnEnemyDied_NativeProperty;
    private TMulticastDelegate<UnrealSharp.UCode.OnEnemyDied> OnEnemyDied_BackingField;
    
    /// <summary>
    /// Enemy died delegate. Allows external subscribers to respond to enemy death
    /// </summary>
    public TMulticastDelegate<UnrealSharp.UCode.OnEnemyDied> OnEnemyDied
    {
        get
        {
            if (OnEnemyDied_BackingField == null)
            {
                OnEnemyDied_BackingField = MulticastDelegateMarshaller<UnrealSharp.UCode.OnEnemyDied>.FromNative(IntPtr.Add(NativeObject, OnEnemyDied_Offset), OnEnemyDied_NativeProperty, 0);
            }
            return OnEnemyDied_BackingField;
        }
        set
        {
            if (value == OnEnemyDied_BackingField)
            {
                return;
            }
            OnEnemyDied_BackingField = value;
            MulticastDelegateMarshaller<UnrealSharp.UCode.OnEnemyDied>.ToNative(IntPtr.Add(NativeObject, OnEnemyDied_Offset), 0, value);
        }
    }
    
    // CheckCombo
    static IntPtr CheckCombo_NativeFunction;
    
    /// <summary>
    /// Performs a combo attack's check to continue the string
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
    /// Performs a charged attack's check to loop the charge animation
    /// </summary>
    [UFunction, GeneratedType("CheckChargedAttack", "UnrealSharp.UCode.CheckChargedAttack")]
    public void CheckChargedAttack()
    {
        unsafe
        {
            UObjectExporter.CallInvokeNativeFunction(NativeObject, CheckChargedAttack_NativeFunction, IntPtr.Zero, IntPtr.Zero);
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
            throw new System.NotImplementedException("Tried calling CombatEnemy.ReceivedDamage which is not implemented in C# or Blueprint!");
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