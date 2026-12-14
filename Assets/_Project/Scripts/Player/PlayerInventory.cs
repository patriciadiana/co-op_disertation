using Fusion;
using UnityEngine;

public class PlayerInventory : NetworkBehaviour
{
    [Networked] public NetworkBool HasKey { get; private set; }

    // In Shared mode only the owning peer may change its own state; other peers go through this RPC.
    [Rpc(RpcSources.All, RpcTargets.StateAuthority)]
    public void RPC_GiveKey()
    {
        HasKey = true;
    }

    // Called by the owning player, so the key is spent locally before the door is told about it.
    public bool TryConsumeKey()
    {
        if (!HasStateAuthority || !HasKey) return false;

        HasKey = false;
        return true;
    }
}