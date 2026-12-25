using System.Collections;
using Fusion;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ExitDoor : PlacedNetworkBehaviour, IInteractable
{
    private const int KeysRequired = 2;

    [SerializeField] private float returnToMainDelay = 3f;

    [Networked] private int KeysInserted { get; set; }
    [Networked, OnChangedRender(nameof(ApplyOpenState))] private bool IsOpen { get; set; }

    public override void Spawned()
    {
        base.Spawned();
        ApplyOpenState();
    }

    public string GetPrompt()
    {
        if (IsOpen) return null;

        return $"insert key ({KeysInserted}/{KeysRequired})";
    }

    public void Interact(GameObject interactor)
    {
        if (IsOpen) return;

        var inventory = interactor.GetComponentInParent<PlayerInventory>();
        if (inventory == null) return;

        if (!inventory.TryConsumeKey())
        {
            GameHud.Toast("You need a key");
            return;
        }

        RPC_InsertKey();
    }

    // Runs on the door's state authority, which keeps the count when both players insert keys.
    [Rpc(RpcSources.All, RpcTargets.StateAuthority)]
    private void RPC_InsertKey()
    {
        KeysInserted++;

        if (KeysInserted >= KeysRequired)
        {
            IsOpen = true;
            RPC_DoorUnlocked();
        }
        else
        {
            RPC_KeyInserted(KeysInserted);
        }
    }

    [Rpc(RpcSources.StateAuthority, RpcTargets.All)]
    private void RPC_KeyInserted(int count)
    {
        GameHud.Toast($"Key inserted ({count}/{KeysRequired})");
    }

    [Rpc(RpcSources.StateAuthority, RpcTargets.All)]
    private void RPC_DoorUnlocked()
    {
        GameHud.Toast("The door is unlocked! Returning to the main area...", returnToMainDelay);
        SceneTransitions.SetSpawnPoint("ReturnFromMaze");
        StartCoroutine(ReturnToMainScene());
    }

    private IEnumerator ReturnToMainScene()
    {
        yield return new WaitForSeconds(returnToMainDelay);

        if (Runner != null && Runner.IsSceneAuthority)
            Runner.LoadScene(SceneNames.Main, LoadSceneMode.Single);
    }

    // The object stays active (Fusion needs it); the door just stops being visible or solid.
    private void ApplyOpenState()
    {
        foreach (var renderer in GetComponentsInChildren<Renderer>())
            renderer.enabled = !IsOpen;

        foreach (var collider in GetComponentsInChildren<Collider>())
            collider.enabled = !IsOpen;
    }
}
