using System.Collections.Generic;
using UnityEngine;

public class CItemFactory : MonoBehaviour
{
	#region Inspector
	[Header("Base Prefab")]
	[SerializeField] private CItemUI _prefabs;

	[Header("Draw Cam")]
	[SerializeField] private Camera _drawCam;

	[Header("Battle UI Manager")]
	[SerializeField] private CBattleUIManager _battleUIManager;
    #endregion

    #region Field
	private static CItemFactory _instance;
	#endregion

	#region Property
	public static CItemFactory Instance => _instance;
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

    public CItemUI CreateItem(CItemDataSO itemDataSO)
	{
		CItem item = new(itemDataSO);
		return CreateItemBase(item);
	}

	private CItemUI CreateItemBase(CItem item)
	{
		CItemUI itemUI = Instantiate(_prefabs);
		itemUI.Initialize(_drawCam, _battleUIManager);
		itemUI.BindItem(item);

		return itemUI;
	}
}
