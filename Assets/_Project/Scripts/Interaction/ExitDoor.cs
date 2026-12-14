using Fusion;
using UnityEngine;

public class ExitDoor : PlacedNetworkBehaviour, IInteractable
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

        var inventory = interactor.GetComponentInParent<PlayerInventory>();
        if (inventory == null || !inventory.TryConsumeKey()) return;

        RPC_InsertKey();
    }

    [Rpc(RpcSources.All, RpcTargets.StateAuthority)]
    private void RPC_InsertKey()
    {
        KeysInserted++;
        Debug.Log($"Key inserted! {KeysInserted}/2");

        if (KeysInserted >= 2)
        {
            IsOpen = true;
            RPC_OpenDoor();
        }
    }

    [Rpc(RpcSources.StateAuthority, RpcTargets.All)]
    private void RPC_OpenDoor()
    {
        Debug.Log("The exit door is now open!");
    }
}