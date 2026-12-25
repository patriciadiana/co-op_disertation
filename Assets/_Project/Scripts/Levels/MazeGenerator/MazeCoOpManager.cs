using UnityEngine;
using System.Collections.Generic;
using Fusion;

public class MazeCoOpManager : MonoBehaviour
{
    [Header("Prefabs to Spawn")]
    [SerializeField] private GameObject _key1Prefab;
    [SerializeField] private GameObject _key2Prefab;
    [SerializeField] private GameObject _exitDoorPrefab;

    private MazeGenerator _mazeGen;

    private void Start()
    {
        _mazeGen = FindAnyObjectByType<MazeGenerator>();
        if (_mazeGen == null) return;

        // The generator may already have finished if its Start ran first.
        if (_mazeGen.IsGenerated)
            SetupCoOpPuzzle();
        else
            _mazeGen.OnMazeGenerated += SetupCoOpPuzzle;
    }

    private void OnDestroy()
    {
        if (_mazeGen != null)
            _mazeGen.OnMazeGenerated -= SetupCoOpPuzzle;
    }

    private void SetupCoOpPuzzle()
    {
        var runner = PersistentBootstrap.ActiveRunner;
        if (runner != null && !runner.IsSceneAuthority) return;

        List<MazeCell> deadEnds = FindAllDeadEnds();

        if (deadEnds.Count < 2)
        {
            Debug.LogWarning("Not enough dead ends to spawn 2 keys! Try increasing maze size.");
            return;
        }

        MazeCell key1Cell = deadEnds[Random.Range(0, deadEnds.Count)];

        MazeCell key2Cell = deadEnds[0];
        float maxDistance = 0f;

        foreach (var cell in deadEnds)
        {
            if (cell == key1Cell) continue;

            float dist = Vector3.Distance(key1Cell.transform.position, cell.transform.position);
            if (dist > maxDistance)
            {
                maxDistance = dist;
                key2Cell = cell;
            }
        }

        Vector3 keyOffset = new Vector3(0, -1f, 0);
        SpawnNetworkObject(_key1Prefab, key1Cell.transform.position + keyOffset, Quaternion.identity, runner);
        SpawnNetworkObject(_key2Prefab, key2Cell.transform.position + keyOffset, Quaternion.identity, runner);

        MazeCell exitCell = _mazeGen.ExitCell;

        Vector3 doorOffset = new Vector3(0, 0.5f, 0.9f);
        Quaternion doorRotation = Quaternion.Euler(0f, 0f, 0f);

        SpawnNetworkObject(_exitDoorPrefab, exitCell.transform.position + doorOffset, doorRotation, runner);

        Debug.Log("Co-op objectives (2 Keys, 1 Door) spawned successfully!");
    }

    private List<MazeCell> FindAllDeadEnds()
    {
        List<MazeCell> deadEnds = new List<MazeCell>();

        MazeCell[] allCells = FindObjectsByType<MazeCell>(FindObjectsInactive.Exclude);

        foreach (var cell in allCells)
        {
            if (cell.IsDeadEnd())
            {
                deadEnds.Add(cell);
            }
        }
        return deadEnds;
    }

    private void SpawnNetworkObject(GameObject prefab, Vector3 position, Quaternion rotation, NetworkRunner runner)
    {
        if (prefab == null) return;

        var networkPrefab = prefab.GetComponent<NetworkObject>();
        if (networkPrefab != null && runner != null)
        {
            PlacedNetworkBehaviour.SpawnAt(runner, networkPrefab, position, rotation);
        }
        else
        {
            Instantiate(prefab, position, rotation);
        }
    }
}