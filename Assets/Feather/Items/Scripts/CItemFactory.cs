using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CItemFactory : MonoBehaviour
{
	#region Inspector
	[Header("ItemDataSO List")]
	[SerializeField] private List<CItemDataSO> _datas;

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
		}

		_instance = this;
    }

    public CItemUI CreateItem(int index)
	{
		CItem item = new CItem(_datas[index]);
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
