using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CTile : MonoBehaviour
{
    #region Inspector
    [Header("Tile")]
    [SerializeField] private Vector2Int _tilePos;

    [Header("Trigger Target")]
    [SerializeField] private string _targetLayer = "Player";

    [Header("Option")]
    [SerializeField] private float _oneTileSize = 10f;
    #endregion

    #region Field
    private Transform _tr;
    private bool _once = false;
    #endregion

    #region Property
    public Vector2Int TilePos => _tilePos;
    #endregion

    #region Event
    public event Action<CTile> TileMapTrigger;
    #endregion

    private void Awake()
    {
        _tr = gameObject.transform;
    }

    private void OnTriggerStay(Collider other)
    {
        if (_once)
        {
            return;
        }

        if (_tilePos == Vector2Int.zero)
        {
            return;
        }

        if (other.gameObject.layer == LayerMask.NameToLayer(_targetLayer))
        {
            _once = true;
            CPrint.Find($"{gameObject.name} Trigger");
            TileMapTrigger?.Invoke(this);
        }
    }

    public void MoveTile(Vector2Int tilePos)
    {
        _tilePos -= tilePos;

        if (_tilePos.x >= 2)
        {
            _tilePos = new Vector2Int(-1, _tilePos.y);
            _tr.localPosition += new Vector3(-_oneTileSize * 3, 0, 0);

        }

        if (_tilePos.x <= -2)
        {
            _tilePos = new Vector2Int(1, _tilePos.y);
            _tr.localPosition += new Vector3(_oneTileSize * 3, 0, 0);
        }

        if (_tilePos.y >= 2)
        {
            _tilePos = new Vector2Int(_tilePos.x, -1);
            _tr.localPosition += new Vector3(0, 0, -_oneTileSize * 3);
        }

        if (_tilePos.y <= -2)
        {
            _tilePos = new Vector2Int(_tilePos.x, 1);
            _tr.localPosition += new Vector3(0, 0, _oneTileSize * 3);
        }
    }

    public void ReloadTrigger()
    {
        _once = false;
    }
}
