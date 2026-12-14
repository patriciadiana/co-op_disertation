using Fusion;
using UnityEngine;
using System.Threading.Tasks;

// Runs on every peer: each peer places its own player at the maze entrance.
public class MazePuzzleScene : MonoBehaviour
{
    private const int MaxWaitFrames = 300;

    private async void Start()
    {
        var runner = PersistentBootstrap.ActiveRunner;
        if (runner == null || !runner.IsRunning) return;

        var mazeGen = FindAnyObjectByType<MazeGenerator>();
        if (mazeGen == null) return;

        NetworkObject player = null;
        for (int frame = 0; frame < MaxWaitFrames; frame++)
        {
            if (!mazeGen.IsGenerated || !runner.TryGetPlayerObject(runner.LocalPlayer, out player) || player == null)
            {
                await Task.Yield();
                if (this == null) return;
                continue;
            }

            MoveToEntrance(player, mazeGen.EntrancePosition);
            return;
        }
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
