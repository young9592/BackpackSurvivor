using System.Collections.Generic;
using UnityEngine;

public class CItemFireController : MonoBehaviour
{
    #region Field
    private List<CItem> _activeItem = new();
    private Transform _playerTr;
    private static CItemFireController _instance;
    #endregion

    #region Property
    public static CItemFireController Instance => _instance;
    #endregion

    private void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
            return;
        }

        _instance = this;
    }
    private void OnDestroy()
    {
        if (_instance == this)
        {
            _instance = null;
        }
    }

    private void Update()
    {
        FireItems();
    }
    private void FireItems()
    {
        for (int i = 0; i < _activeItem.Count; i++)
        {
            if (_activeItem[i] == null)
            {
                continue;
            }

            _activeItem[i].TryUseItem(transform);
        }
    }

    public void Register(CItem item)
    {
        _activeItem.Add(item);
    }

    public void UnRegister(CItem item)
    {
        _activeItem.Remove(item);
    }
}
