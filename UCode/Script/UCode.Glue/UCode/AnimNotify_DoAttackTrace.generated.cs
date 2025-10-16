using UnrealSharp.Attributes;
using UnrealSharp.Core.Attributes;
using UnrealSharp.Interop;
using UnrealSharp.Core.Marshallers;

namespace UnrealSharp.UCode;

/// <summary>
/// AnimNotify to tell the actor to perform an attack trace check to look for targets to damage.
/// </summary>
[UClass, GeneratedType("AnimNotify_DoAttackTrace", "UnrealSharp.UCode.AnimNotify_DoAttackTrace")]
public partial class UAnimNotify_DoAttackTrace : UnrealSharp.Engine.UAnimNotify
{
    static readonly IntPtr NativeClassPtr;
    static UAnimNotify_DoAttackTrace()
    {
        NativeClassPtr = UCoreUObjectExporter.CallGetNativeClassFromName(typeof(UAnimNotify_DoAttackTrace).GetAssemblyName(), "UnrealSharp.UCode", "AnimNotify_DoAttackTrace");
        IntPtr AttackBoneName_NativeProperty = FPropertyExporter.CallGetNativePropertyFromName(NativeClassPtr, "AttackBoneName");
        AttackBoneName_Offset = FPropertyExporter.CallGetPropertyOffset(AttackBoneName_NativeProperty);
    }
    
    static int AttackBoneName_Offset;
    
    /// <summary>
    /// Source bone for the attack trace
    /// </summary>
    protected FName AttackBoneName
    {
        get
        {
            return BlittableMarshaller<FName>.FromNative(IntPtr.Add(NativeObject, AttackBoneName_Offset), 0);
        }
    }
    
    
}