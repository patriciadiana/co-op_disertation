using Fusion;
using UnityEngine;
using System.Threading.Tasks;

public class MazePuzzleScene : MonoBehaviour
{
    private async void Start()
    {
        var runner = PersistentBootstrap.ActiveRunner;
        if (runner == null || !runner.IsRunning) return;
        if (!runner.IsSceneAuthority) return;

        MazeGenerator mazeGen = FindAnyObjectByType<MazeGenerator>();

        while (mazeGen == null || mazeGen.EntrancePosition == Vector3.zero)
        {
            await Task.Yield();
            if (mazeGen == null)
            {
                mazeGen = FindAnyObjectByType<MazeGenerator>();
            }
        }

        Vector3 targetSpawnPos = mazeGen.EntrancePosition;
        Quaternion targetSpawnRot = Quaternion.identity;

        NetworkObject playerObj = null;
        int attempts = 0;

        while (playerObj == null && attempts < 100)
        {
            var allNetworkObjects = FindObjectsByType<NetworkObject>();
            foreach (var netObj in allNetworkObjects)
            {
                if (netObj.HasInputAuthority)
                {
                    playerObj = netObj;
                    break;
                }
            }

            if (playerObj == null)
            {
                await Task.Yield();
                attempts++;
            }
        }

        if (playerObj == null) return;

        var rb = playerObj.GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }

        var cc = playerObj.GetComponent<CharacterController>();
        if (cc != null) cc.enabled = false;

        var ncc = playerObj.GetComponent<NetworkCharacterController>();
        var netTransform = playerObj.GetComponent<NetworkTransform>();

        if (ncc != null)
        {
            ncc.Teleport(targetSpawnPos, targetSpawnRot);
        }
        else if (netTransform != null)
        {
            netTransform.Teleport(targetSpawnPos, targetSpawnRot);
        }
        else
        {
            playerObj.transform.position = targetSpawnPos;
            playerObj.transform.rotation = targetSpawnRot;
        }

        if (cc != null) cc.enabled = true;

        var playerLook = playerObj.GetComponent<PlayerLook>();
        if (playerLook != null)
        {
            playerLook.SetFirstPerson(true);
        }
    }
}