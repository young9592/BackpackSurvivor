using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class CItemUI : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerMoveHandler, IBeginDragHandler, IEndDragHandler, IDragHandler
{
    #region Inspector
    [Header("Item Image")]
    [SerializeField] private Image _itemImage;

    [Header("Draw Connect")]
    [SerializeField] private RectTransform _drawRectTr;
    [SerializeField] private Camera _drawCam;
    #endregion

    #region Field
    private CItem _item;
    private RectTransform _rectTr;
    private Vector2 _prevItemPos;
    private Vector2 _imageOffset;
    private bool _isPressed = false;
    #endregion

    #region Property
    public Vector2Int ItemGridSize => _item.ItemDataSO.GridSize;
    public string ItemId => _item.ItemDataSO.Id;
    public Vector2Int ItemPos => _item.ItemPos;
    public CItem Item => _item;
    #endregion

    private void Awake()
    {
        if (_itemImage == null)
        {
            CPrint.NullMessage(this);
            enabled = false;
            return;
        }

        _rectTr = GetComponent<RectTransform>();
    }

    public void Initialize(Camera drawCam)
    {
        _drawCam = drawCam;
    }

    public void BindItem(CItem item)
    {
        _item = item;

        if (_item == null)
        {
            CPrint.NullMessage(this);
            return;
        }

        _itemImage.sprite = _item.ItemDataSO.ItemSprite;
    }

    public void DrawItem(CContainer container)
    {
        if (container == null)
        {
            CPrint.NullMessage(this);
            return;
        }

        SetDrawContainer(container);

        Vector2 oneByOneSize = container.OneByOneSize;
        Vector2 spaceSize = container.SpaceSize;

        _rectTr.sizeDelta = new Vector2(oneByOneSize.x * ItemGridSize.x + spaceSize.x * (ItemGridSize.x - 1), oneByOneSize.y * ItemGridSize.y + spaceSize.y * (ItemGridSize.y - 1));
        _rectTr.anchoredPosition = container.GetItemPos(ItemPos);

        _imageOffset = new Vector2(-_rectTr.rect.width * 0.5f, _rectTr.rect.height * 0.5f);
    }
    public void SetDrawContainer(CContainer container)
    {
        gameObject.transform.SetParent(container.transform, false);
        _drawRectTr = container.GetComponent<RectTransform>();
    }

    // Item Infomation
    public void OnPointerEnter(PointerEventData eventData)
    {

    }

    public void OnPointerExit(PointerEventData eventData)
    {

    }
    public void OnPointerMove(PointerEventData eventData)
    {

    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        //1. 이동 전 좌표 저장 [ 실패시 복귀 ]
        _prevItemPos = _rectTr.localPosition;

        //2. 드래그 시 아이템 가려짐 방지
        Canvas canvas;

        if (!gameObject.TryGetComponent<Canvas>(out canvas))
        {
            canvas = gameObject.AddComponent<Canvas>();
        }

        canvas.overrideSorting = true;
        canvas.sortingOrder = 100;

        //3. 드래그 중임을 체크
        _isPressed = true;
    }



    public void OnDrag(PointerEventData eventData)
    {
        if (!_isPressed)
        {
            return;
        }

        RectTransformUtility.ScreenPointToLocalPointInRectangle(_drawRectTr, eventData.position, _drawCam, out Vector2 uiLocalPoint);
        _rectTr.localPosition = uiLocalPoint + _imageOffset;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        bool moveComplite = false;

        if (eventData.pointerCurrentRaycast.isValid)
        {
            List<RaycastResult> _raycastAll = new List<RaycastResult>();

            EventSystem.current.RaycastAll(eventData, _raycastAll);

            foreach (RaycastResult hitObject in _raycastAll)
            {
                bool isContainer = hitObject.gameObject.TryGetComponent<CContainer>(out CContainer hitContainer);

                if (isContainer)
                {
                    CPrint.Find(hitContainer.ContainerId);

                    /*
                    RectTransformUtility.ScreenPointToLocalPointInRectangle(hitContainer.PanelTr, eventData.position, _drawCam, out Vector2 localPoint);

                    CPrint.Log($"{localPoint + new Vector2(_imageOffset.x, _imageOffset.y)}");
                   */
                    Vector2Int movePointInt = hitContainer.GetItemPosInt(hitContainer.PanelTr.InverseTransformPoint(_rectTr.TransformPoint(_rectTr.rect.center)));

                    movePointInt = new Vector2Int(movePointInt.x - (ItemGridSize.x - 1), movePointInt.y - (ItemGridSize.y - 1));

                    // 동일한 컨테이너: TryMove
                    if (_item.ContainerId == hitContainer.ContainerId)
                    {
                        moveComplite = hitContainer.TryMoveItem(this, movePointInt);
                    }
                    // 다른 컨테이너ㅣ TryTransfer
                    else
                    {
                        moveComplite = hitContainer.TryTransferItem(this, movePointInt);
                    }

                    if (moveComplite)
                    {
                        CPrint.Log($"Move: {movePointInt}");
                        _rectTr.localPosition = hitContainer.GetItemPos(movePointInt);
                    }

                    break;
                }
            }
        }

        if (!moveComplite)
        {
            CPrint.NotFind("Move Panel");
            _rectTr.localPosition = _prevItemPos;
        }

        if (gameObject.TryGetComponent<Canvas>(out Canvas canvas))
        {
            DestroyImmediate(canvas);
        }

        _isPressed = false;
    }

}
