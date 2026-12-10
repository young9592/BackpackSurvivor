using System.Collections.Generic;
using UnityEngine;


public class CFieldTileManager : MonoBehaviour
{
    #region Inspector
    [Header("Tiles")]
    [SerializeField] private List<CTile> _tiles;
    #endregion

    #region Field
    private Vector2Int _moveTile = Vector2Int.zero;
    #endregion

    private void Awake()
    {
        if (_tiles == null || _tiles.Count != 9)
        {
            CPrint.NullMessage(this);
            enabled = false;
            return;
        }

        for (int i = 0; i < _tiles.Count; i++)
        {
            _tiles[i].TileMapTrigger += ReBuildMap;
        }
    }

    private void OnDestroy()
    {
        for (int i = 0; i < _tiles.Count; i++)
        {
            _tiles[i].TileMapTrigger -= ReBuildMap;
        }
    }

    private void ReBuildMap(CTile tile)
    {
        Vector2Int movePos = tile.TilePos;

        _moveTile += movePos;

        for (int i = 0; i < _tiles.Count; i++)
        {
            _tiles[i].MoveTile(movePos);
        }

        tile.ReloadTrigger();
    }
}
