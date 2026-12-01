using Fusion;
using UnityEngine;

public class ExitDoor : NetworkBehaviour, IInteractable
{
    [Networked] private int KeysInserted { get; set; }
    [Networked] private bool IsOpen { get; set; }

    public string GetPrompt()
    {
        if (IsOpen) return "Door is Open";
        if (KeysInserted >= 2) return "Door is Unlocking...";

        return $"Press E to insert Key ({KeysInserted}/2)";
    }

    public void Interact(GameObject interactor)
    {
        if (IsOpen) return;

        // Send a request to the Host to insert a key
        NetworkObject playerNetObj = interactor.GetComponent<NetworkObject>();
        if (playerNetObj != null)
        {
            RPC_RequestInsertKey(playerNetObj);
        }
    }

    [Rpc(RpcSources.All, RpcTargets.StateAuthority)]
    private void RPC_RequestInsertKey(NetworkObject playerObj)
    {
        if (KeysInserted >= 2) return; // Door is already fully unlocked

        PlayerInventory inventory = playerObj.GetComponent<PlayerInventory>();

        if (inventory != null && inventory.UseKey())
        {
            KeysInserted++;
            Debug.Log($"Key inserted! {KeysInserted}/2");

            if (KeysInserted >= 2)
            {
                IsOpen = true;
                RPC_OpenDoor();
            }
        }
    }

    [Rpc(RpcSources.StateAuthority, RpcTargets.All)]
    private void RPC_OpenDoor()
    {
        Debug.Log("The exit door is now open!");
    }
}