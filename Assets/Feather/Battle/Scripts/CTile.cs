using System;
using UnityEngine;

public class CTile : MonoBehaviour
{
    #region Inspector
    [Header("Tile")]
    [SerializeField] private Vector2Int _tilePos;
    #endregion

    #region Field
    private Transform _tr;
    private float _oneTileMove;
    #endregion

    #region Property
    public Vector2Int TilePos => _tilePos;
    #endregion

    private void Awake()
    {
        _tr = gameObject.transform;

        MeshFilter meshFilter = GetComponent<MeshFilter>();

        _oneTileMove = meshFilter.mesh.bounds.size.x;
    }

    public void Initialize(float oneTileSize)
    {
        _oneTileMove = oneTileSize;
    }

    public void MoveTile(Vector2Int tilePos)
    {
        _tilePos -= tilePos;

        if (_tilePos.x >= 2)
        {
            _tilePos = new Vector2Int(_tilePos.x - 3, _tilePos.y);
            _tr.localPosition += new Vector3(-_oneTileMove * 3, 0, 0);

        }
        if (_tilePos.x <= -2)
        {
            _tilePos = new Vector2Int(_tilePos.x + 3, _tilePos.y);
            _tr.localPosition += new Vector3(_oneTileMove * 3, 0, 0);
        }

        if (_tilePos.y >= 2)
        {
            _tilePos = new Vector2Int(_tilePos.x, _tilePos.y - 3);
            _tr.localPosition += new Vector3(0, 0, -_oneTileMove * 3);
        }
        if (_tilePos.y <= -2)
        {
            _tilePos = new Vector2Int(_tilePos.x, _tilePos.y + 3);
            _tr.localPosition += new Vector3(0, 0, _oneTileMove * 3);
        }
    }
}
