using UnrealSharp.Attributes;
using UnrealSharp.Core.Attributes;
using UnrealSharp.Interop;
using UnrealSharp.Core.Marshallers;

namespace UnrealSharp.UCode;


[GeneratedType("OnEnemyDied__DelegateSignature", "UnrealSharp.UCode.OnEnemyDied__DelegateSignature"), UMultiDelegate]
public delegate void OnEnemyDied();

public partial class UOnEnemyDied : MulticastDelegate<OnEnemyDied>
{
    // FOnEnemyDied
    static IntPtr FOnEnemyDied_NativeFunction;
    
    protected void Invoker()
    {
        unsafe
        {
            ProcessDelegate(IntPtr.Zero);
        }
    }
    static public void InitializeUnrealDelegate(IntPtr nativeDelegateProperty)
    {
        FOnEnemyDied_NativeFunction = FMulticastDelegatePropertyExporter.CallGetSignatureFunction(nativeDelegateProperty);
    }
}