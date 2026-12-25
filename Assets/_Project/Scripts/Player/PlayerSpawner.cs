using Fusion;
using UnityEngine;

public class PlayerSpawner : MonoBehaviour
{
    [SerializeField] private NetworkPrefabRef PlayerPrefab;
    [SerializeField] private Transform spawnPosition;
    [SerializeField] private Transform returnFromBoatPosition;
    [SerializeField] private Transform returnFromMazePosition;

    private void Update()
    {
        var runner = PersistentBootstrap.ActiveRunner;

        if (runner == null || !runner.IsRunning || runner.LocalPlayer == PlayerRef.None) return;

        enabled = false;

        Transform target = spawnPosition;
        switch (SceneTransitions.SpawnPointId)
        {
            case "ReturnFromBoat":
                if (returnFromBoatPosition != null) target = returnFromBoatPosition;
                break;
            case "ReturnFromMaze":
                if (returnFromMazePosition != null) target = returnFromMazePosition;
                break;
        }

        Vector3 pos = target.position;
        Quaternion rot = target.rotation;

        SceneTransitions.ClearSpawnPoint();

        var existing = LocalPlayer.Find();
        if (existing != null)
        {
            LocalPlayer.Teleport(existing, pos, rot);
            return;
        }

        var local = runner.LocalPlayer;
        Debug.Log($"<color=cyan>[Spawner]</color> Spawning player {local}");

        var obj = runner.Spawn(PlayerPrefab, pos, rot, local);
        runner.SetPlayerObject(local, obj);
    }
}