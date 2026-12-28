using System.Threading.Tasks;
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
    private int _currentProjectileCount = 0;
    private float _currentProjectileSpeed = 0f;
    private float _nextTime = 0;
    #endregion

    #region Property
    public CItemDataSO ItemDataSO => _itemDataSO;
    public int MergeLevel => _mergeLevel;
    public int CurrentDamage => _currentDamage;
    public float CurrentDelay => _currentDelay;
    public int CurrentProjectileCount => _currentProjectileCount;
    public float CurrentProjectileSpeed => _currentProjectileSpeed;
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
        _currentDamage = Mathf.CeilToInt(_itemDataSO.BaseDamage * Mathf.Pow(_itemDataSO.DamageMultiplier, _mergeLevel - 1));
        _currentDelay = _itemDataSO.BaseDelay * Mathf.Pow(_itemDataSO.DelayMultiplier, _mergeLevel - 1);
        _currentProjectileCount = Mathf.CeilToInt(_itemDataSO.BaseProjectileCount * Mathf.Pow(_itemDataSO.BaseProjectileCount, _mergeLevel - 1));
        _currentProjectileSpeed = Mathf.CeilToInt(_itemDataSO.BaseProjectileSpeed * Mathf.Pow(_itemDataSO.BaseProjectileSpeed, _mergeLevel - 1));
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
    public async Task TryUseItem(Transform ownerTr)
    {
        if (_containerId != "container_main")
        {
            return;
        }

        if (_nextTime > Time.time)
        {
            return;
        }

        if (_itemDataSO.FireStrategy == null)
        {
            return;
        }


        FireContext fireContext = new(EEffectOwner.Player, ownerTr, _currentDamage, _currentProjectileCount, _currentProjectileSpeed);

        if (await _itemDataSO.FireStrategy.Fire(fireContext))
        {
            _nextTime = Time.time + _currentDelay;
        }

    }
}
