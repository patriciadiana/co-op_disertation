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
            var player = LocalPlayer.Find();
            if (player != null && mazeGen.IsGenerated)
            {
                LocalPlayer.Teleport(player, mazeGen.EntrancePosition, Quaternion.identity);
                return;
            }

            await Task.Yield();
            if (this == null) return;
        }

        Debug.LogError("[MazePuzzleSetup] Timed out waiting for the local player.");
    }
}
