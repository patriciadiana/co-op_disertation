using Fusion;
using UnityEngine;

public class KeyPickup : PlacedNetworkBehaviour, IInteractable
{
    private bool _claimed;
    public string GetPrompt()
    {
        return "pick up Key";
    }

    public void Interact(GameObject interactor)
    {
        var inventory = interactor.GetComponentInParent<PlayerInventory>();
        if (inventory == null || inventory.HasKey) return;

        RPC_RequestPickup(inventory.Object);
    }

    // Runs on the key's state authority, which arbitrates when several players grab it at once.
    [Rpc(RpcSources.All, RpcTargets.StateAuthority)]
    private void RPC_RequestPickup(NetworkObject playerObj)
    {
        if (_claimed) return;

        var inventory = playerObj.GetComponent<PlayerInventory>();
        if (inventory == null || inventory.HasKey) return;

        _claimed = true;
        inventory.RPC_GiveKey();
        Runner.Despawn(Object);
    }
}