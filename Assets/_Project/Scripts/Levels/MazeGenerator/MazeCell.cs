using System.Collections.Generic;
using UnityEngine;

public class MazeCell : MonoBehaviour
{
    [SerializeField] private GameObject _leftWall;
    [SerializeField] private GameObject _rightWall;
    [SerializeField] private GameObject _frontWall;
    [SerializeField] private GameObject _backWall;
    [SerializeField] private GameObject _unvisitedBlock;

    public bool IsVisited { get; private set; }

    public void Visit()
    {
        IsVisited = true;
        _unvisitedBlock.SetActive(false);
    }

    public void ClearLeftWall()
    {
        _leftWall.SetActive(false);
    }
    public void ClearRightWall()
    {
        _rightWall.SetActive(false);
    }
    public void ClearFrontWall()
    {
        _frontWall.SetActive(false);
    }
    public void ClearBackWall()
    {
        _backWall.SetActive(false);
    }

    public void CloseBackWall()
    {
        _backWall.SetActive(true);
    }

    public bool IsDeadEnd()
    {
        int activeWalls = 0;
        if (_leftWall.activeSelf) activeWalls++;
        if (_rightWall.activeSelf) activeWalls++;
        if (_frontWall.activeSelf) activeWalls++;
        if (_backWall.activeSelf) activeWalls++;

        return activeWalls == 3;
    }

    public List<Transform> GetActiveWalls()
    {
        var walls = new List<Transform>(4);
        if (_leftWall != null && _leftWall.activeSelf) walls.Add(_leftWall.transform);
        if (_rightWall != null && _rightWall.activeSelf) walls.Add(_rightWall.transform);
        if (_frontWall != null && _frontWall.activeSelf) walls.Add(_frontWall.transform);
        if (_backWall != null && _backWall.activeSelf) walls.Add(_backWall.transform);
        return walls;
    }

    public List<Transform> GetActiveInteriorWalls(
    bool isLeftBoundary, bool isRightBoundary,
    bool isBackBoundary, bool isFrontBoundary)
    {
        var walls = new List<Transform>(4);

        if (!isLeftBoundary && _leftWall != null && _leftWall.activeSelf) walls.Add(_leftWall.transform);
        if (!isRightBoundary && _rightWall != null && _rightWall.activeSelf) walls.Add(_rightWall.transform);
        if (!isBackBoundary && _backWall != null && _backWall.activeSelf) walls.Add(_backWall.transform);
        if (!isFrontBoundary && _frontWall != null && _frontWall.activeSelf) walls.Add(_frontWall.transform);

        return walls;
    }

    public float GetWallTopY()
    {
        float top = float.MinValue;
        foreach (var w in new[] { _leftWall, _rightWall, _frontWall, _backWall })
        {
            if (w == null) continue;
            var r = w.GetComponentInChildren<Renderer>();
            if (r != null) top = Mathf.Max(top, r.bounds.max.y);
        }
        return top == float.MinValue ? transform.position.y + 2f : top;
    }
}
