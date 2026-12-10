using UnityEngine;

public class CItem
{
    #region Inspector
    [Header("ItemDataSO")]
    [SerializeField] private CItemDataSO _itemDataSO;

    [Header("ItemState")]
    [SerializeField] private int _mergeLevel = 1;
    [SerializeField] private string _containerId;
    [SerializeField] private Vector2Int _itemPos;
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
    public Vector2Int ItemPos => _itemPos;
    public string ContainerId => _containerId;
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

    // 아이템 위치 지정
    public void SetItemPos(Vector2Int itemPos)
    {
        _itemPos = itemPos;
    }

    public void ClearPos()
    {
        _itemPos = new Vector2Int(-1, -1);
    }

    public void SetContainerId(string containerId)
    {
        _containerId = containerId;
    }

    public void ClearContainerId()
    {
        _containerId = "None";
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
