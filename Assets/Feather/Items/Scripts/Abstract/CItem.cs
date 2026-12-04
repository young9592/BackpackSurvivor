using UnityEngine;

public class CItem
{
    #region Inspector
    private CItemDataSO _itemDataSO;
    private int _mergeLevel = 1;
    private Vector2Int _gridPos;
    #endregion

    #region Field
    private int _currentDamage = 0;
    private float _currentDelay = 0f;
    private int _nextTime = 0;
    #endregion

    #region Property
    public CItemDataSO ItemDataSO => _itemDataSO;
    public int MergeLevel => _mergeLevel;
    public int CurrentDamage => _currentDamage;
    public float CurrentDelay => _currentDelay;
    public Vector2Int GridPos => _gridPos;
    #endregion

    public CItem(CItemDataSO itemDataSO)
    {
        _itemDataSO = itemDataSO;
        SetCurrentState();
    }
    public void SetCurrentState()
    {
        _currentDamage = Mathf.CeilToInt(_itemDataSO.BaseDamage * Mathf.Pow(1.8f, _mergeLevel - 1));
        _currentDelay = Mathf.CeilToInt(_itemDataSO.BaseDelay * Mathf.Pow(0.8f, _mergeLevel - 1));
    }
    // 1~3성 아이템
    public void LevelUp()
    {
        _mergeLevel++;
        SetCurrentState();
    }

    // 인벤토리에 아이템을 놓았을 때 놓을수 있는지 검사후 배치
    public bool TrySetGridPos(Vector2Int gridPos)
    {
        return false;
    }

    // 쿨타임이 돌았을 때 아이템 사용하기
    public bool TryUseItem()
    {
        if (_nextTime < Time.time)
        {
            return false;
        }

        return false;
    }
}
