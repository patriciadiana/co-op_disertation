using Fusion;
using UnityEngine;

public class PlayerSpawner : MonoBehaviour
{
    [SerializeField] private NetworkPrefabRef PlayerPrefab;
    [SerializeField] private Transform spawnPosition;

    private void Update()
    {
        var runner = PersistentBootstrap.ActiveRunner;

        if (runner == null || !runner.IsRunning || runner.LocalPlayer == PlayerRef.None) return;

        enabled = false;

        // Players persist across some scene loads (e.g. maze -> main), so reuse the existing one.
        var existing = LocalPlayer.Find();
        if (existing != null)
        {
            LocalPlayer.Teleport(existing, spawnPosition.position, Quaternion.identity);
            return;
        }

        var local = runner.LocalPlayer;
        Debug.Log($"<color=cyan>[Spawner]</color> Spawning player {local}");

        var obj = runner.Spawn(PlayerPrefab, spawnPosition.position, Quaternion.identity, local);
        runner.SetPlayerObject(local, obj);
    }
}