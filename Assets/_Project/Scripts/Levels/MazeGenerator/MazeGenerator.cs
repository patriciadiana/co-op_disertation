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

    public event System.Action OnMazeGenerated;

    private MazeCell[,] _mazeGrid;
    private System.Random _random;

    public bool IsGenerated { get; private set; }
    public Vector3 EntrancePosition { get; private set; }
    public MazeCell ExitCell { get; private set; }

    private void Start()
    {
        // Every peer builds the maze locally, so all of them must use the same seed to get the same layout.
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

        IsGenerated = true;
        OnMazeGenerated?.Invoke();
    }

    private void CreateEntranceAndExit()
    {
        int entranceX = _random.Next(1, _mazeWidth - 1);
        MazeCell entranceCell = _mazeGrid[entranceX, 0];
        entranceCell.ClearBackWall();

        EntrancePosition = new Vector3(entranceX * _cellSpacing, 0.1f, -1f * _cellSpacing);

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
