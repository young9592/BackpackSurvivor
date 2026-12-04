using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class CItemUI : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerEnterHandler, IPointerExitHandler
{
	#region Inspector
	[Header("Item Image")]
	[SerializeField] private Image _itemImage;

	[Header("Bind Item")]
	[SerializeField] private CItem _item;
    #endregion

    private void Awake()
    {
		if (_itemImage == null)
		{
			CPrint.NullMessage(this);
			enabled = false;
			return;
		}
    }

    public void BindItem(CItem item)
	{
		_item = item;

		if (_item == null)
		{
			CPrint.NullMessage(this);
		}

		_itemImage.sprite = _item.ItemDataSO.ItemSprite;
	}

    public void OnPointerDown(PointerEventData eventData)
    {
        throw new System.NotImplementedException();
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        throw new System.NotImplementedException();
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        throw new System.NotImplementedException();
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        throw new System.NotImplementedException();
    }
}
