using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class CItemUI : MonoBehaviour, IPointerClickHandler, IPointerEnterHandler, IPointerExitHandler, IPointerMoveHandler, IEndDragHandler
{
    #region Inspector
    [Header("BattleUI")]
    [SerializeField] private CBattleUIManager _battleUI;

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
    private static CItemUI _handleItem = null;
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
    private void Update()
    {
        MoveItemUI();
    }

    public void Initialize(Camera drawCam, CBattleUIManager battleUIManager)
    {
        _drawCam = drawCam;
        _battleUI = battleUIManager;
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
        HideImage();
    }

    public void DrawItem(CContainer container)
    {
        if (container == null)
        {
            CPrint.NullMessage(this);
            return;
        }

        ViewImage();
        SetDrawContainer(container);

        Vector2 oneByOneSize = container.OneByOneSize;
        Vector2 spaceSize = container.SpaceSize;

        _rectTr.sizeDelta = new Vector2(oneByOneSize.x * ItemGridSize.x + spaceSize.x * (ItemGridSize.x - 1), oneByOneSize.y * ItemGridSize.y + spaceSize.y * (ItemGridSize.y - 1));
        _rectTr.anchoredPosition = container.GetItemPos(ItemPos);
    }

    public void ViewImage()
    {
        _itemImage.enabled = true;
    }

    public void HideImage()
    {
        _itemImage.enabled = false;
    }

    public void SetDrawContainer(CContainer container)
    {
        gameObject.transform.SetParent(container.transform, false);
        _drawRectTr = container.GetComponent<RectTransform>();
    }

    private void MoveItemUI()
    {
        if (_handleItem == null)
        {
            return;
        }

        RectTransformUtility.ScreenPointToWorldPointInRectangle(_drawRectTr, Input.mousePosition, _drawCam, out Vector3 mousePosition);
        _handleItem._rectTr.position = mousePosition;
    }

    private void AddItemCanvas(GameObject target)
    {
        Canvas canvas;

        if (!target.TryGetComponent<Canvas>(out canvas))
        {
            canvas = target.AddComponent<Canvas>();
        }

        canvas.overrideSorting = true;
        canvas.sortingOrder = 100;

        if (!target.TryGetComponent<GraphicRaycaster>(out _))
        {
            target.AddComponent<GraphicRaycaster>();
        }
    }

    private void RemoveItemCanvas()
    {

        if (gameObject.TryGetComponent<GraphicRaycaster>(out GraphicRaycaster rayCaster))
        {
            DestroyImmediate(rayCaster);
        }

        if (gameObject.TryGetComponent<Canvas>(out Canvas canvas))
        {
            DestroyImmediate(canvas);
        }
    }

    public void DestroyItem()
    {
        CContainer container = CContainer.Containers[Item.ContainerId];
        container.ClearItem(_handleItem);
        _handleItem = null;
        _battleUI.ToggleItemDestroyPanel(false);
        Destroy(gameObject);
    }
    public void OnPointerClick(PointerEventData eventData)
    {
        if (_battleUI.GetDestroyPopupState)
        {
            return;
        }

        // 1. 핸들링중인 아이템 있는지 체크
        if (_handleItem == null)
        {
            _handleItem = this;

            //1. 이동 전 좌표 저장 [ 실패시 복귀 ]
            _prevItemPos = _rectTr.localPosition;

            //2. 기준점 변경
            _rectTr.pivot = new Vector2(0.5f, 0.5f);

            //3. 아이템 가려짐 방지
            AddItemCanvas(gameObject);
        }
        else if (_handleItem != null)
        {
            bool moveComplite = false;
            bool destroyItem = false;

            if (eventData.pointerCurrentRaycast.isValid)
            {
                List<RaycastResult> _raycastAll = new();

                EventSystem.current.RaycastAll(eventData, _raycastAll);

                foreach (RaycastResult hitObject in _raycastAll)
                {
                    bool isContainer = hitObject.gameObject.TryGetComponent<CContainer>(out CContainer hitContainer);

                    if (isContainer)
                    {
                        CPrint.Find(hitContainer.ContainerId);

                        Vector3 pos = new(_rectTr.rect.min.x, _rectTr.rect.max.y, 0);
                        Vector2Int movePointInt = hitContainer.GetItemPosInt(hitContainer.PanelTr.InverseTransformPoint(_rectTr.TransformPoint(pos)), ItemGridSize);
                        CItemUI swapItem = null;

                        // 필드에 버리기
                        if (hitContainer.ContainerId == "Field")
                        {
                            _battleUI.SetDestroyItem(this);
                            _battleUI.ToggleItemDestroyPanel(true);
                            destroyItem = true;
                        }
                        // 동일한 컨테이너: TryMove
                        else if (_item.ContainerId == hitContainer.ContainerId)
                        {
                            moveComplite = hitContainer.TryMoveItem(this, movePointInt, out swapItem);
                        }
                        // 다른 컨테이너ㅣ TryTransfer
                        else if (_item.ContainerId != hitContainer.ContainerId)
                        {
                            moveComplite = hitContainer.TryTransferItem(this, movePointInt, out swapItem);
                        }

                        if (moveComplite)
                        {
                            CPrint.Log($"Move: {movePointInt}");
                            _rectTr.localPosition = hitContainer.GetItemPos(movePointInt);
                            _rectTr.pivot = new Vector2(0, 1);
                            _handleItem = null;

                            if (swapItem != null)
                            {
                                CPrint.Ready($"Swap : {swapItem.name}");
                                swapItem._rectTr.pivot = new Vector2(0.5f, 0.5f);
                                AddItemCanvas(swapItem.gameObject);
                                _handleItem = swapItem;
                            }

                            RemoveItemCanvas();
                        }

                        break;
                    }
                }
            }

            if (!moveComplite && !destroyItem)
            {
                CPrint.NotFind("Move Panel");

                if (_handleItem.Item.ItemPos != new Vector2(-1, -1))
                {
                    _rectTr.localPosition = _prevItemPos;
                    _rectTr.pivot = new Vector2(0, 1);
                    _handleItem = null;
                    RemoveItemCanvas();
                }
            }
        }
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

    public void OnEndDrag(PointerEventData eventData)
    {
        /*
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

                    Vector3 pos = new Vector3(_rectTr.rect.min.x, _rectTr.rect.max.y, 0);
                    Vector2Int movePointInt = hitContainer.GetItemPosInt(hitContainer.PanelTr.InverseTransformPoint(_rectTr.TransformPoint(pos)), ItemGridSize);
                    CItemUI swapItem = null;


                    // 동일한 컨테이너: TryMove
                    if (_item.ContainerId == hitContainer.ContainerId)
                    {
                        moveComplite = hitContainer.TryMoveItem(this, movePointInt, out swapItem);
                    }
                    // 다른 컨테이너ㅣ TryTransfer
                    else
                    {
                        moveComplite = hitContainer.TryTransferItem(this, movePointInt, out swapItem);
                    }

                    if (moveComplite)
                    {
                        CPrint.Log($"Move: {movePointInt}");
                        _rectTr.localPosition = hitContainer.GetItemPos(movePointInt);
                    }

                    if (swapItem != null)
                    {
                        CPrint.Ready($"Swap : {swapItem.name}");
                    }

                    _handleItem = swapItem;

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
        }*/
    }


}
