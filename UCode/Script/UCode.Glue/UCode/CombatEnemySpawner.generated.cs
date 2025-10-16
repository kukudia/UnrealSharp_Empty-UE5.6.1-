using UnrealSharp.Attributes;
using UnrealSharp.Core.Attributes;
using UnrealSharp.Interop;
using UnrealSharp.Core.Marshallers;

namespace UnrealSharp.UCode;

/// <summary>
/// A basic Actor in charge of spawning Enemy Characters and monitoring their deaths.
/// Enemies will be spawned one by one, and the spawner will wait until the enemy dies before spawning a new one.
/// The spawner can be remotely activated through the ICombatActivatable interface
/// When the last spawned enemy dies, the spawner can also activate other ICombatActivatables
/// </summary>
[UClass(ClassFlags.Abstract), GeneratedType("CombatEnemySpawner", "UnrealSharp.UCode.CombatEnemySpawner")]
public partial class ACombatEnemySpawner : UnrealSharp.Engine.AActor, UnrealSharp.UCode.ICombatActivatable
{
    static readonly IntPtr NativeClassPtr;
    static ACombatEnemySpawner()
    {
        NativeClassPtr = UCoreUObjectExporter.CallGetNativeClassFromName(typeof(ACombatEnemySpawner).GetAssemblyName(), "UnrealSharp.UCode", "CombatEnemySpawner");
        IntPtr SpawnCapsule_NativeProperty = FPropertyExporter.CallGetNativePropertyFromName(NativeClassPtr, "SpawnCapsule");
        SpawnCapsule_Offset = FPropertyExporter.CallGetPropertyOffset(SpawnCapsule_NativeProperty);
        IntPtr SpawnDirection_NativeProperty = FPropertyExporter.CallGetNativePropertyFromName(NativeClassPtr, "SpawnDirection");
        SpawnDirection_Offset = FPropertyExporter.CallGetPropertyOffset(SpawnDirection_NativeProperty);
        IntPtr EnemyClass_NativeProperty = FPropertyExporter.CallGetNativePropertyFromName(NativeClassPtr, "EnemyClass");
        EnemyClass_Offset = FPropertyExporter.CallGetPropertyOffset(EnemyClass_NativeProperty);
        IntPtr bShouldSpawnEnemiesImmediately_NativeProperty = FPropertyExporter.CallGetNativePropertyFromName(NativeClassPtr, "bShouldSpawnEnemiesImmediately");
        bShouldSpawnEnemiesImmediately_Offset = FPropertyExporter.CallGetPropertyOffset(bShouldSpawnEnemiesImmediately_NativeProperty);
        IntPtr InitialSpawnDelay_NativeProperty = FPropertyExporter.CallGetNativePropertyFromName(NativeClassPtr, "InitialSpawnDelay");
        InitialSpawnDelay_Offset = FPropertyExporter.CallGetPropertyOffset(InitialSpawnDelay_NativeProperty);
        IntPtr SpawnCount_NativeProperty = FPropertyExporter.CallGetNativePropertyFromName(NativeClassPtr, "SpawnCount");
        SpawnCount_Offset = FPropertyExporter.CallGetPropertyOffset(SpawnCount_NativeProperty);
        IntPtr RespawnDelay_NativeProperty = FPropertyExporter.CallGetNativePropertyFromName(NativeClassPtr, "RespawnDelay");
        RespawnDelay_Offset = FPropertyExporter.CallGetPropertyOffset(RespawnDelay_NativeProperty);
        IntPtr ActivationDelay_NativeProperty = FPropertyExporter.CallGetNativePropertyFromName(NativeClassPtr, "ActivationDelay");
        ActivationDelay_Offset = FPropertyExporter.CallGetPropertyOffset(ActivationDelay_NativeProperty);
        ActorsToActivateWhenDepleted_NativeProperty = FPropertyExporter.CallGetNativePropertyFromName(NativeClassPtr, "ActorsToActivateWhenDepleted");
        ActorsToActivateWhenDepleted_Offset = FPropertyExporter.CallGetPropertyOffset(ActorsToActivateWhenDepleted_NativeProperty);
        OnEnemyDied_NativeFunction = UClassExporter.CallGetNativeFunctionFromClassAndName(NativeClassPtr, "OnEnemyDied");
        ToggleInteraction_NativeFunction = UClassExporter.CallGetNativeFunctionFromClassAndName(NativeClassPtr, "ToggleInteraction");
        ToggleInteraction_ParamsSize = UFunctionExporter.CallGetNativeFunctionParamsSize(ToggleInteraction_NativeFunction);
        ToggleInteraction_ActivationInstigator_Offset = FPropertyExporter.CallGetPropertyOffsetFromName(ToggleInteraction_NativeFunction, "ActivationInstigator");
        ActivateInteraction_NativeFunction = UClassExporter.CallGetNativeFunctionFromClassAndName(NativeClassPtr, "ActivateInteraction");
        ActivateInteraction_ParamsSize = UFunctionExporter.CallGetNativeFunctionParamsSize(ActivateInteraction_NativeFunction);
        ActivateInteraction_ActivationInstigator_Offset = FPropertyExporter.CallGetPropertyOffsetFromName(ActivateInteraction_NativeFunction, "ActivationInstigator");
        DeactivateInteraction_NativeFunction = UClassExporter.CallGetNativeFunctionFromClassAndName(NativeClassPtr, "DeactivateInteraction");
        DeactivateInteraction_ParamsSize = UFunctionExporter.CallGetNativeFunctionParamsSize(DeactivateInteraction_NativeFunction);
        DeactivateInteraction_ActivationInstigator_Offset = FPropertyExporter.CallGetPropertyOffsetFromName(DeactivateInteraction_NativeFunction, "ActivationInstigator");
    }
    
    static int SpawnCapsule_Offset;
    
    public UnrealSharp.Engine.UCapsuleComponent SpawnCapsule
    {
        get
        {
            return ObjectMarshaller<UnrealSharp.Engine.UCapsuleComponent>.FromNative(IntPtr.Add(NativeObject, SpawnCapsule_Offset), 0);
        }
    }
    
    
    static int SpawnDirection_Offset;
    
    public UnrealSharp.Engine.UArrowComponent SpawnDirection
    {
        get
        {
            return ObjectMarshaller<UnrealSharp.Engine.UArrowComponent>.FromNative(IntPtr.Add(NativeObject, SpawnDirection_Offset), 0);
        }
    }
    
    
    static int EnemyClass_Offset;
    
    /// <summary>
    /// Type of enemy to spawn
    /// </summary>
    protected TSubclassOf<UnrealSharp.UCode.ACombatEnemy> EnemyClass
    {
        get
        {
            return SubclassOfMarshaller<UnrealSharp.UCode.ACombatEnemy>.FromNative(IntPtr.Add(NativeObject, EnemyClass_Offset), 0);
        }
    }
    
    
    static int bShouldSpawnEnemiesImmediately_Offset;
    
    /// <summary>
    /// If true, the first enemy will be spawned as soon as the game starts
    /// </summary>
    protected bool ShouldSpawnEnemiesImmediately
    {
        get
        {
            return BoolMarshaller.FromNative(IntPtr.Add(NativeObject, bShouldSpawnEnemiesImmediately_Offset), 0);
        }
    }
    
    
    static int InitialSpawnDelay_Offset;
    
    /// <summary>
    /// Time to wait before spawning the first enemy on game start
    /// </summary>
    protected float InitialSpawnDelay
    {
        get
        {
            return BlittableMarshaller<float>.FromNative(IntPtr.Add(NativeObject, InitialSpawnDelay_Offset), 0);
        }
    }
    
    
    static int SpawnCount_Offset;
    
    /// <summary>
    /// Number of enemies to spawn
    /// </summary>
    protected int SpawnCount
    {
        get
        {
            return BlittableMarshaller<int>.FromNative(IntPtr.Add(NativeObject, SpawnCount_Offset), 0);
        }
    }
    
    
    static int RespawnDelay_Offset;
    
    /// <summary>
    /// Time to wait before spawning the next enemy after the current one dies
    /// </summary>
    protected float RespawnDelay
    {
        get
        {
            return BlittableMarshaller<float>.FromNative(IntPtr.Add(NativeObject, RespawnDelay_Offset), 0);
        }
    }
    
    
    static int ActivationDelay_Offset;
    
    /// <summary>
    /// Time to wait after this spawner is depleted before activating the actor list
    /// </summary>
    protected float ActivationDelay
    {
        get
        {
            return BlittableMarshaller<float>.FromNative(IntPtr.Add(NativeObject, ActivationDelay_Offset), 0);
        }
    }
    
    
    static int ActorsToActivateWhenDepleted_Offset;
    static IntPtr ActorsToActivateWhenDepleted_NativeProperty;
    ArrayReadOnlyMarshaller<UnrealSharp.Engine.AActor> ActorsToActivateWhenDepleted_Marshaller = null;
    
    /// <summary>
    /// List of actors to activate after the last enemy dies
    /// </summary>
    protected System.Collections.Generic.IReadOnlyList<UnrealSharp.Engine.AActor> ActorsToActivateWhenDepleted
    {
        get
        {
            ActorsToActivateWhenDepleted_Marshaller ??= new ArrayReadOnlyMarshaller<UnrealSharp.Engine.AActor>(ActorsToActivateWhenDepleted_NativeProperty, ObjectMarshaller<UnrealSharp.Engine.AActor>.ToNative, ObjectMarshaller<UnrealSharp.Engine.AActor>.FromNative);
            return ActorsToActivateWhenDepleted_Marshaller.FromNative(IntPtr.Add(NativeObject, ActorsToActivateWhenDepleted_Offset), 0);
        }
    }
    
    // OnEnemyDied
    static IntPtr OnEnemyDied_NativeFunction;
    
    /// <summary>
    /// Called when the spawned enemy has died
    /// </summary>
    [UFunction, GeneratedType("OnEnemyDied", "UnrealSharp.UCode.OnEnemyDied")]
    protected void OnEnemyDied()
    {
        unsafe
        {
            UObjectExporter.CallInvokeNativeFunction(NativeObject, OnEnemyDied_NativeFunction, IntPtr.Zero, IntPtr.Zero);
        }
    }
    
    // ToggleInteraction
    static IntPtr ToggleInteraction_NativeFunction;
    static int ToggleInteraction_ParamsSize;
    static int ToggleInteraction_ActivationInstigator_Offset;
    
    /// <summary>
    /// Toggles the Spawner
    /// </summary>
    [UFunction, GeneratedType("ToggleInteraction", "UnrealSharp.UCode.ToggleInteraction")]
    public void ToggleInteraction(UnrealSharp.Engine.AActor activationInstigator)
    {
        unsafe
        {
            byte* paramsBufferAllocation = stackalloc byte[ToggleInteraction_ParamsSize];
            nint paramsBuffer = (nint) paramsBufferAllocation;
            ObjectMarshaller<UnrealSharp.Engine.AActor>.ToNative(IntPtr.Add(paramsBuffer, ToggleInteraction_ActivationInstigator_Offset), 0, activationInstigator);
            
            UObjectExporter.CallInvokeNativeFunction(NativeObject, ToggleInteraction_NativeFunction, paramsBuffer, IntPtr.Zero);
            
        }
    }
    
    // ActivateInteraction
    static IntPtr ActivateInteraction_NativeFunction;
    static int ActivateInteraction_ParamsSize;
    static int ActivateInteraction_ActivationInstigator_Offset;
    
    /// <summary>
    /// Activates the Spawner
    /// </summary>
    [UFunction, GeneratedType("ActivateInteraction", "UnrealSharp.UCode.ActivateInteraction")]
    public void ActivateInteraction(UnrealSharp.Engine.AActor activationInstigator)
    {
        unsafe
        {
            byte* paramsBufferAllocation = stackalloc byte[ActivateInteraction_ParamsSize];
            nint paramsBuffer = (nint) paramsBufferAllocation;
            ObjectMarshaller<UnrealSharp.Engine.AActor>.ToNative(IntPtr.Add(paramsBuffer, ActivateInteraction_ActivationInstigator_Offset), 0, activationInstigator);
            
            UObjectExporter.CallInvokeNativeFunction(NativeObject, ActivateInteraction_NativeFunction, paramsBuffer, IntPtr.Zero);
            
        }
    }
    
    // DeactivateInteraction
    static IntPtr DeactivateInteraction_NativeFunction;
    static int DeactivateInteraction_ParamsSize;
    static int DeactivateInteraction_ActivationInstigator_Offset;
    
    /// <summary>
    /// Deactivates the Spawner
    /// </summary>
    [UFunction, GeneratedType("DeactivateInteraction", "UnrealSharp.UCode.DeactivateInteraction")]
    public void DeactivateInteraction(UnrealSharp.Engine.AActor activationInstigator)
    {
        unsafe
        {
            byte* paramsBufferAllocation = stackalloc byte[DeactivateInteraction_ParamsSize];
            nint paramsBuffer = (nint) paramsBufferAllocation;
            ObjectMarshaller<UnrealSharp.Engine.AActor>.ToNative(IntPtr.Add(paramsBuffer, DeactivateInteraction_ActivationInstigator_Offset), 0, activationInstigator);
            
            UObjectExporter.CallInvokeNativeFunction(NativeObject, DeactivateInteraction_NativeFunction, paramsBuffer, IntPtr.Zero);
            
        }
    }
    
    
}