using System.Collections.Generic;
using UnityEngine;


public class CFieldTileManager : MonoBehaviour
{
    #region Inspector
    [Header("Tiles")]
    [SerializeField] private List<CTile> _tiles;

    [Header("Player")]
    [SerializeField] private Transform _playerTr;

    #endregion

    #region Field
    private Vector2Int _moveTile = Vector2Int.zero;
    private float _oneTileSize;
    #endregion

    private void Awake()
    {
        if (_tiles == null || _tiles.Count != 9)
        {
            CPrint.NullMessage(this);
            enabled = false;
            return;
        }

        _oneTileSize = _tiles[0].GetComponent<MeshRenderer>().bounds.size.x;
    }

    private void Update()
    {
        if (_playerTr == null)
        {
            return;
        }

        CurrentChunk();
    }

    public void Initialize(Transform playerTr)
    {
        _playerTr = playerTr;
        CPrint.Ready(this);
    }

    private void CurrentChunk()
    {
        Vector3 playerPos = _playerTr.position;

        int posX = Mathf.FloorToInt((playerPos.x + _oneTileSize / 2) / _oneTileSize);
        int posZ = Mathf.FloorToInt((playerPos.z + _oneTileSize / 2) / _oneTileSize);

        Vector2Int movePos = new(posX, posZ);

        if (movePos != _moveTile)
        {
            RebuildMap(movePos - _moveTile);
        }
    }

    private void RebuildMap(Vector2Int movePos)
    {
        _moveTile += movePos;

        for (int i = 0; i < _tiles.Count; i++)
        {
            _tiles[i].MoveTile(movePos);
        }
    }
}
