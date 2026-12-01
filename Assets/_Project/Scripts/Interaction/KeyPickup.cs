using Fusion;
using UnityEngine;

public class KeyPickup : NetworkBehaviour, IInteractable
{
    public string GetPrompt()
    {
        return "pick up Key";
    }

    public void Interact(GameObject interactor)
    {
        NetworkObject playerNetObj = interactor.GetComponent<NetworkObject>();
        if (playerNetObj != null)
        {
            RPC_RequestPickup(playerNetObj);
        }
    }

    [Rpc(RpcSources.All, RpcTargets.StateAuthority)]
    private void RPC_RequestPickup(NetworkObject playerObj)
    {
        PlayerInventory inventory = playerObj.GetComponent<PlayerInventory>();

        if (inventory != null && !inventory.HasKey)
        {
            inventory.PickUpKey();

            Runner.Despawn(Object);
        }
    }
}