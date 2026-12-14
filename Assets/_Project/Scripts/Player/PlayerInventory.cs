using Fusion;
using UnityEngine;

public class PlayerInventory : NetworkBehaviour
{
    public static PlayerInventory Local { get; private set; }

    [Networked] public NetworkBool HasKey { get; private set; }

    public override void Spawned()
    {
        if (HasInputAuthority) Local = this;
    }

    public override void Despawned(NetworkRunner runner, bool hasState)
    {
        if (Local == this) Local = null;
    }

    // In Shared mode only the owning peer may change its own state; other peers go through this RPC.
    // It runs on the owner, so the message is shown only to the player who got the key.
    [Rpc(RpcSources.All, RpcTargets.StateAuthority)]
    public void RPC_GiveKey()
    {
        HasKey = true;
        GameHud.Toast("You picked up a key");
    }

    // Called by the owning player, so the key is spent locally before the door is told about it.
    public bool TryConsumeKey()
    {
        if (!HasStateAuthority || !HasKey) return false;

        HasKey = false;
        return true;
    }
}