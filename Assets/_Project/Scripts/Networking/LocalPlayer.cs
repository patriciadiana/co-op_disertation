using Fusion;
using UnityEngine;

/// <summary>
/// Finds and moves the local player. Players persist across scene loads, so they are located by
/// their authority in the scene rather than through the runner's player table.
/// </summary>
public static class LocalPlayer
{
    public static NetworkObject Find()
    {
        foreach (var player in Object.FindObjectsByType<PlayerMovement>())
        {
            if (player.Object != null && player.Object.IsValid && player.Object.HasInputAuthority)
                return player.Object;
        }
        return null;
    }

    public static void Teleport(NetworkObject player, Vector3 position, Quaternion rotation)
    {
        var characterController = player.GetComponent<CharacterController>();
        if (characterController != null) characterController.enabled = false;

        var networkController = player.GetComponent<NetworkCharacterController>();
        if (networkController != null)
            networkController.Teleport(position, rotation);
        else
            player.transform.SetPositionAndRotation(position, rotation);

        if (characterController != null) characterController.enabled = true;
    }
}
