using Fusion;
using UnityEngine;

/// <summary>
/// Base for objects spawned at a runtime position (keys, door). Fusion does not replicate the position given to
/// Spawn, so it is stored in networked state and applied on every peer when the object appears.
/// </summary>
public abstract class PlacedNetworkBehaviour : NetworkBehaviour
{
    [Networked] private Vector3 SpawnPosition { get; set; }
    [Networked] private Quaternion SpawnRotation { get; set; }

    public static NetworkObject SpawnAt(NetworkRunner runner, NetworkObject prefab, Vector3 position, Quaternion rotation)
    {
        return runner.Spawn(prefab, position, rotation, null, (_, spawned) =>
        {
            var placed = spawned.GetComponent<PlacedNetworkBehaviour>();
            placed.SpawnPosition = position;
            placed.SpawnRotation = rotation;
        });
    }

    public override void Spawned()
    {
        transform.SetPositionAndRotation(SpawnPosition, SpawnRotation);
    }
}
