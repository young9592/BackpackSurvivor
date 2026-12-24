using System.Collections.Generic;
using UnityEngine;

public class CContainer : MonoBehaviour
{
    private enum EContainerType
    {
        None,
        Backpack,
        Field,
    }

    #region Inspector
    [Header("Item Panel")]
    [SerializeField] private GameObject _panel;

    [Header("Container State")]
    [SerializeField] private string _containerId = "None";
    [SerializeField] private EContainerType _containerType = EContainerType.None;

    [Header("ItemList")]
    [SerializeField] private CItemUI[] _containItems;

    [Header("Option")]
    [SerializeField] private Vector2 _cellShrinkRatio = new(0.047f, 0.025f);
    #endregion

    #region Field
    private RectTransform _panelTr;
    // 컨테이너 공간
    private Vector2Int _containerSize;
    // 1칸 공간
    private Vector2 _onebyOneSize;
    // 여백 크기
    private Vector2 _spaceSize;
    private static Dictionary<string, CContainer> _containers = new();
    #endregion

    #region Property
    public Vector2 OneByOneSize => _onebyOneSize;
    public Vector2 SpaceSize => _spaceSize;
    public RectTransform PanelTr => _panelTr;
    public string ContainerId => _containerId;
    public static Dictionary<string, CContainer> Containers => _containers;
    #endregion

    private void Awake()
    {
        if (_panel == null)
        {
            CPrint.NullMessage(this);
            enabled = false;
            return;
        }

        _panelTr = _panel.GetComponent<RectTransform>();

        float width = _panelTr.rect.width;
        float height = _panelTr.rect.height;

        CPrint.Log("Panel Size");
        CPrint.Log($"{width} * {height}");

        //1. 컨테이너 종류에 따른 사이즈 정해주기
        switch (_containerType)
        {
            case EContainerType.Backpack:
                _containerSize = new Vector2Int(4, 3);
                break;
            default:
                _containerSize = new Vector2Int(1, 1);
                break;
        }

        _containItems = new CItemUI[_containerSize.x * _containerSize.y];

        //2. 1x1을 구하기 위한 임시 여백
        Vector2 tempSpaceSize;
        tempSpaceSize.x = (width / _containerSize.x) * _cellShrinkRatio.x;
        tempSpaceSize.y = (height / _containerSize.y) * _cellShrinkRatio.y;

        //3. 1x1 정규화 사이즈
        _onebyOneSize = new Vector2(width / _containerSize.x - tempSpaceSize.x, height / _containerSize.y - tempSpaceSize.y);
        //4. 실제 여백 구하기
        _spaceSize = new Vector2((width - _containerSize.x * _onebyOneSize.x) / (_containerSize.x - 1), (height - _containerSize.y * _onebyOneSize.y) / (_containerSize.y - 1));

        CPrint.Ready("Item Size : 1x1");
        CPrint.Log(_onebyOneSize.ToString());

        CPrint.Ready("Backpack Space");
        CPrint.Log(_spaceSize.ToString());

        _containers.TryAdd(_containerId, this);
    }

    private void OnDestroy()
    {
        _containers.Clear();
    }
    // 아이템 추가 [ 주로 획득 ]
    public bool TryAddItem(CItemUI itemUI, Vector2Int pos)
    {
        bool canPlaceItem = CanPlaceItem(itemUI, pos, out _, false);

        if (!canPlaceItem)
        {
            return false;
        }

        SetItem(itemUI, pos);

        return true;
    }
    // 아이템 추가 [ 자동 탐색 ]
    public bool TryAddItem(CItemUI itemUI)
    {
        Vector2Int size = itemUI.ItemGridSize;

        for (int y = 0; y <= _containerSize.y - size.y; y++)
        {
            for (int x = 0; x <= _containerSize.x - size.x; x++)
            {
                Vector2Int pos = new(x, y);

                if (TryAddItem(itemUI, pos))
                {
                    itemUI.DrawItem(this);
                    return true;
                }
            }
        }
        return false;
    }

    public static void LootingItem(CItemUI itemUI, GameObject fieldBox = null)
    {
        CContainer main = _containers["container_main"];

        if (!main.TryAddItem(itemUI))
        {
            CContainer sub = _containers["container_sub"];

            if (!sub.TryAddItem(itemUI))
            {
                CPrint.Warn("No item slot available");
                itemUI.DestroyItem();
                return;
            }
        }

        if (fieldBox != null)
        {
            Destroy(fieldBox);
        }
    }

    public static void SubTestLootItem(CItemUI itemUI, GameObject fieldBox = null)
    {
        CContainer sub = _containers["container_sub"];

        if (!sub.TryAddItem(itemUI))
        {
            CPrint.Warn("No item slot available");
            itemUI.DestroyItem();
            return;
        }

        if (fieldBox != null)
        {
            Destroy(fieldBox);
        }
    }


    // 다른 컨테이너로 이동 시 처리
    public bool TryTransferItem(CItemUI itemUI, Vector2Int pos, out CItemUI swapItem)
    {
        bool canPlaceItem = CanPlaceItem(itemUI, pos, out swapItem, true);

        if (!canPlaceItem)
        {
            return false;
        }

        string prevContainerId = itemUI.Item.ContainerId;

        if (swapItem != null)
        {
            ClearItem(swapItem, true);
        }

        _containers[prevContainerId].ClearItem(itemUI);


        SetItem(itemUI, pos);
        itemUI.SetDrawContainer(this);
        return true;

    }

    // 아이템 이동 [ 컨테이너 내부 ]
    public bool TryMoveItem(CItemUI itemUI, Vector2Int pos, out CItemUI swapItem)
    {
        bool canPlaceItem = CanPlaceItem(itemUI, pos, out swapItem, true);

        if (!canPlaceItem)
        {
            return false;
        }

        if (swapItem != null)
        {
            ClearItem(swapItem, true);
        }

        ClearItem(itemUI);

        SetItem(itemUI, pos);

        return true;
    }
    // 기존 위치 지우기
    public void ClearItem(CItemUI itemUI, bool isSwap = false)
    {
        Vector2Int pos = itemUI.ItemPos;

        // 스왑된 상태일땐 현재 -1, -1 상태
        if (pos == new Vector2Int(-1, -1))
        {
            return;
        }

        for (int y = pos.y; y < pos.y + itemUI.ItemGridSize.y; y++)
        {
            for (int x = pos.x; x < pos.x + itemUI.ItemGridSize.x; x++)
            {
                int index = GetIndex(x, y);

                if (itemUI == _containItems[index])
                {
                    _containItems[index] = null;
                }
            }
        }

        itemUI.Item.ClearPos();

        if (itemUI.Item.ContainerId == "container_main")
        {
            CItemFireController.Instance.UnRegister(itemUI.Item);
        }

        if (!isSwap)
        {
            itemUI.Item.ClearContainerId();
        }

        CPrint.OutputItem($"{itemUI.ItemId}");
    }

    // 아이템을 위치에 배치
    private void SetItem(CItemUI itemUI, Vector2Int pos)
    {
        for (int y = pos.y; y < pos.y + itemUI.ItemGridSize.y; y++)
        {
            for (int x = pos.x; x < pos.x + itemUI.ItemGridSize.x; x++)
            {
                _containItems[GetIndex(x, y)] = itemUI;
            }
        }

        itemUI.Item.SetItemPos(pos);
        itemUI.Item.SetContainerId(_containerId);

        if (itemUI.Item.ContainerId == "container_main")
        {
            CItemFireController.Instance.Register(itemUI.Item);
        }

        CPrint.InputItem($"{itemUI.ItemId}");
    }

    // 해당 위치에 놓을수 있는가?
    private bool CanPlaceItem(CItemUI itemUI, Vector2Int pos, out CItemUI swapItem, bool doSwap = false)
    {
        swapItem = null;

        if (pos.x + itemUI.ItemGridSize.x > _containerSize.x || pos.x < 0 || pos.y + itemUI.ItemGridSize.y > _containerSize.y || pos.y < 0)
        {
            CPrint.Warn("Item index range out.");
            return false;
        }

        for (int y = pos.y; y < pos.y + itemUI.ItemGridSize.y; y++)
        {
            for (int x = pos.x; x < pos.x + itemUI.ItemGridSize.x; x++)
            {
                // 동일 아이템 자리 변경일때
                if (itemUI == _containItems[GetIndex(x, y)])
                {
                    continue;
                }


                if (_containItems[GetIndex(x, y)] != null)
                {
                    if (!doSwap)
                    {
                        return false;
                    }

                    // 스왑 시도
                    if (swapItem == null)
                    {
                        swapItem = _containItems[GetIndex(x, y)];
                        continue;
                    }

                    // 스왑 시도 아이템이 2종류로 겹칠경우 
                    if (swapItem != _containItems[GetIndex(x, y)])
                    {
                        swapItem = null;
                        return false;
                    }
                }
            }
        }

        return true;
    }

    private int GetIndex(int x, int y)
    {
        return x + y * _containerSize.x;
    }

    // 배치될 좌표 변환
    public Vector2 GetItemPos(Vector2Int pos)
    {
        float x = pos.x * _onebyOneSize.x + pos.x * _spaceSize.x;
        float y = pos.y * _onebyOneSize.y + pos.y * _spaceSize.y;

        return new Vector2(x, -y);
    }
    public Vector2Int GetItemPosInt(Vector2 pos, Vector2Int itemSize)
    {
        Vector2 oneSize = _onebyOneSize + _spaceSize;
        Vector2Int maxPos = _containerSize - itemSize;

        int x = Mathf.Clamp(Mathf.RoundToInt(pos.x / oneSize.x), 0, maxPos.x);
        int y = Mathf.Clamp(Mathf.RoundToInt(-pos.y / oneSize.y), 0, maxPos.y);
        return new Vector2Int(x, y);
    }
}
