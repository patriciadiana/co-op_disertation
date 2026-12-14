using Fusion;
using UnityEngine;
using System.Threading.Tasks;

// Runs on every peer: each peer places its own player at the maze entrance.
public class MazePuzzleSetup : MonoBehaviour
{
    private const int MaxWaitFrames = 600;

    private async void Start()
    {
        var mazeGen = FindAnyObjectByType<MazeGenerator>();
        if (mazeGen == null)
        {
            Debug.LogError("[MazePuzzleSetup] No MazeGenerator in the scene.");
            return;
        }

        for (int frame = 0; frame < MaxWaitFrames; frame++)
        {
            var player = FindLocalPlayer();
            if (player != null && mazeGen.IsGenerated)
            {
                MoveToEntrance(player, mazeGen.EntrancePosition);
                return;
            }

            await Task.Yield();
            if (this == null) return;
        }

        Debug.LogError("[MazePuzzleSetup] Timed out waiting for the local player.");
    }

    // Players are kept across scene loads, so the local one is found by its authority rather than by the runner's player table.
    private static NetworkObject FindLocalPlayer()
    {
        foreach (var player in FindObjectsByType<PlayerMovement>())
        {
            if (player.Object != null && player.Object.IsValid && player.Object.HasInputAuthority)
                return player.Object;
        }
        return null;
    }

    private static void MoveToEntrance(NetworkObject player, Vector3 entrance)
    {
        var characterController = player.GetComponent<CharacterController>();
        if (characterController != null) characterController.enabled = false;

        var networkController = player.GetComponent<NetworkCharacterController>();
        if (networkController != null)
            networkController.Teleport(entrance, Quaternion.identity);
        else
            player.transform.SetPositionAndRotation(entrance, Quaternion.identity);

        if (characterController != null) characterController.enabled = true;

        var look = player.GetComponent<PlayerLook>();
        if (look != null) look.SetFirstPerson(true);
    }
}
