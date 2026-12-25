using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class MazeGenerator : MonoBehaviour
{
    [SerializeField] private MazeCell _mazeCellPrefab;
    [SerializeField] private int _mazeWidth;
    [SerializeField] private int _mazeDepth;
    [SerializeField] private float _cellSpacing = 2.0f;

    [Header("Building")]
    [SerializeField] private GameObject _roofPrefab;
    [SerializeField] private float _roofThickness = 0.2f;
    [SerializeField] private float _roofMargin = 0.2f;

    [Header("Torches")]
    [SerializeField] private GameObject _torchPrefab;
    [SerializeField, Range(0f, 1f)] private float _torchChance = 0.8f;
    [SerializeField] private float _torchWallOffset = 0.15f;
    [SerializeField] private float _torchHeight = 0.6f;

    public event System.Action OnMazeGenerated;

    private MazeCell[,] _mazeGrid;
    private System.Random _random;

    public bool IsGenerated { get; private set; }
    public Vector3 EntrancePosition { get; private set; }
    public MazeCell ExitCell { get; private set; }

    private void Start()
    {
        _random = new System.Random(SceneTransitions.Seed);
        _mazeGrid = new MazeCell[_mazeWidth, _mazeDepth];

        for (int x = 0; x < _mazeWidth; x++)
        {
            for (int z = 0; z < _mazeDepth; z++)
            {
                _mazeGrid[x, z] = Instantiate(_mazeCellPrefab, new Vector3(x * _cellSpacing, 1, z * _cellSpacing), Quaternion.identity);
            }
        }

        GenerateMaze(null, _mazeGrid[0,0]);
        CreateEntranceAndExit();
        CreateRoof();
        PlaceTorches();

        IsGenerated = true;
        OnMazeGenerated?.Invoke();
    }

    private void CreateRoof()
    {
        if (_roofPrefab == null) return;

        float wallTop = _mazeGrid[0, 0].GetWallTopY();
        Vector3 center = new Vector3(
            (_mazeWidth - 1) * _cellSpacing * 0.5f,
            wallTop + _roofThickness * 0.5f,
            (_mazeDepth - 1) * _cellSpacing * 0.5f);

        float w = _mazeWidth * _cellSpacing + _roofMargin;
        float d = _mazeDepth * _cellSpacing + _roofMargin;

        var roof = Instantiate(_roofPrefab, center, Quaternion.identity, transform);
        roof.transform.localScale = new Vector3(w, _roofThickness, d);
    }

    private void PlaceTorches()
    {
        if (_torchPrefab == null) return;

        var torchRandom = new System.Random(SceneTransitions.Seed ^ 0x2F6E2B1);

        for (int x = 0; x < _mazeWidth; x++)
            for (int z = 0; z < _mazeDepth; z++)
            {
                MazeCell cell = _mazeGrid[x, z];

                // Dead ends always get a torch; others with _torchChance.
                if (!cell.IsDeadEnd() && torchRandom.NextDouble() > _torchChance) continue;

                var walls = cell.GetActiveInteriorWalls(
                    x == 0,
                    x == _mazeWidth - 1,
                    z == 0,
                    z == _mazeDepth - 1);

                if (walls.Count == 0) continue;

                Transform wall = walls[torchRandom.Next(walls.Count)];

                Vector3 inward = cell.transform.position - wall.position;
                inward.y = 0f;
                if (inward.sqrMagnitude < 0.0001f) continue;
                inward.Normalize();

                Vector3 pos = wall.position + inward * _torchWallOffset;

                // Place at ~55% of the wall's actual vertical bounds (always below the roof).
                var r = wall.GetComponentInChildren<Renderer>();
                if (r != null)
                {
                    Bounds b = r.bounds;
                    pos.y = Mathf.Lerp(b.min.y, b.max.y, 0.55f);
                }
                else
                {
                    pos.y = cell.transform.position.y + _torchHeight;
                }

                Quaternion rot = Quaternion.LookRotation(inward, Vector3.up);
                Instantiate(_torchPrefab, pos, rot, cell.transform);
            }
    }

    private void CreateEntranceAndExit()
    {
        int entranceX = _random.Next(1, _mazeWidth - 1);
        MazeCell entranceCell = _mazeGrid[entranceX, 0];

        EntrancePosition = new Vector3(entranceX * _cellSpacing, 0.1f, 0f);

        int exitX = _random.Next(1, _mazeWidth - 1);
        ExitCell = _mazeGrid[exitX, _mazeDepth - 1];
        ExitCell.ClearFrontWall();
    }

    private void GenerateMaze(MazeCell previousCell, MazeCell currentCell)
    {
        currentCell.Visit();
        ClearWalls(previousCell, currentCell);

        MazeCell nextCell;
        do
        {
            nextCell = GetNextUnivisitedCell(currentCell);

            if (nextCell != null)
            {
                GenerateMaze(currentCell, nextCell);
            }
        } while (nextCell != null);
    }

    private MazeCell GetNextUnivisitedCell(MazeCell currentCell)
    {
        var unvisitedCells = GetUnvisitedCells(currentCell);

        return unvisitedCells.OrderBy(_ => _random.Next()).FirstOrDefault();
    }

    private IEnumerable<MazeCell> GetUnvisitedCells(MazeCell currentCell)
    {
        int x = Mathf.RoundToInt(currentCell.transform.position.x / _cellSpacing);
        int z = Mathf.RoundToInt(currentCell.transform.position.z / _cellSpacing);

        if (x + 1 < _mazeWidth)
        {
            var cellToRight = _mazeGrid[x + 1, z];
            if(cellToRight.IsVisited == false)
            {
                yield return cellToRight;
            }
        }

        if (x - 1 >= 0)
        {
            var cellToLeft = _mazeGrid[x - 1, z];
            if (cellToLeft.IsVisited == false)
            {
                yield return cellToLeft;
            }
        }

        if (z + 1 < _mazeDepth)
        {
            var cellToFront = _mazeGrid[x, z + 1];
            if (cellToFront.IsVisited == false)
            {
                yield return cellToFront;
            }
        }

        if (z - 1 >= 0)
        {
            var cellToBack = _mazeGrid[x, z - 1];
            if (cellToBack.IsVisited == false)
            {
                yield return cellToBack;
            }
        }
    }

    private void ClearWalls(MazeCell previousCell, MazeCell currentCell)
    {
        if (previousCell == null)
            return;

        if(previousCell.transform.position.x < currentCell.transform.position.x)
        {
            previousCell.ClearRightWall();
            currentCell.ClearLeftWall();
            return;
        }

        if (previousCell.transform.position.x > currentCell.transform.position.x)
        {
            previousCell.ClearLeftWall();
            currentCell.ClearRightWall();
            return;
        }

        if (previousCell.transform.position.z < currentCell.transform.position.z)
        {
            previousCell.ClearFrontWall();
            currentCell.ClearBackWall();
            return;
        }

        if (previousCell.transform.position.z > currentCell.transform.position.z)
        {
            previousCell.ClearBackWall();
            currentCell.ClearFrontWall();
            return;
        }
    }

    public MazeCell[,] GetGrid() => _mazeGrid;
}
