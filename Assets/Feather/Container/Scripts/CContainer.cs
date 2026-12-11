using System.Collections.Generic;
using UnityEngine;

public class CContainer : MonoBehaviour
{
    private enum EContainerType
    {
        None,
        Backpack,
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
    [SerializeField] private Vector2 _cellShrinkRatio = new Vector2(0.047f, 0.025f);
    #endregion

    #region Field
    private RectTransform _panelTr;
    // 컨테이너 공간
    private Vector2Int _containerSize;
    // 1칸 공간
    private Vector2 _onebyOneSize;
    // 여백 크기
    private Vector2 _spaceSize;
    private static Dictionary<string, CContainer> _containers = new Dictionary<string, CContainer>();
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

        _containers.Add(_containerId, this);

        CItemUI item01 = CItemFactory.Instance.CreateItem(0);
        CItemUI item02 = CItemFactory.Instance.CreateItem(1);
        CItemUI item03 = CItemFactory.Instance.CreateItem(2);

        TryAddItem(item01);
        TryAddItem(item02);
        TryAddItem(item03);
    }
    // 아이템 추가 [ 주로 획득 ]
    public bool TryAddItem(CItemUI itemUI, Vector2Int pos)
    {
        bool canPlaceItem = CanPlaceItem(itemUI, pos);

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
                Vector2Int pos = new Vector2Int(x, y);

                if (TryAddItem(itemUI, pos))
                {
                    itemUI.DrawItem(this);
                    return true;
                }
            }
        }

        return false;
    }
    // 다른 컨테이너로 이동 시 처리
    public bool TryTransferItem(CItemUI itemUI, Vector2Int pos)
    {
        bool canPlaceItem = CanPlaceItem(itemUI, pos);

        if (!canPlaceItem)
        {
            return false;
        }

        string prevContainerId = itemUI.Item.ContainerId;
        _containers[prevContainerId].ClearItem(itemUI);
        SetItem(itemUI, pos);
        itemUI.SetDrawContainer(this);
        return true;

    }

    // 아이템 이동 [ 컨테이너 내부 ]
    public bool TryMoveItem(CItemUI itemUI, Vector2Int pos)
    {
        bool canPlaceItem = CanPlaceItem(itemUI, pos, true);

        if (!canPlaceItem)
        {
            return false;
        }

        ClearItem(itemUI);
        SetItem(itemUI, pos);

        return true;
    }
    // 기존 위치 지우기
    private void ClearItem(CItemUI itemUI)
    {
        Vector2Int pos = itemUI.ItemPos;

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
        itemUI.Item.ClearContainerId();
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

        CPrint.Log("place: "+ pos.ToString());
        itemUI.Item.SetItemPos(pos);
        itemUI.Item.SetContainerId(_containerId);
        CPrint.InputItem($"{itemUI.ItemId}");
    }

    // 해당 위치에 놓을수 있는가?
    private bool CanPlaceItem(CItemUI itemUI, Vector2Int pos, bool isMove = false)
    {
        if (pos.x + itemUI.ItemGridSize.x > _containerSize.x || pos.x < 0 || pos.y + itemUI.ItemGridSize.y > _containerSize.y || pos.y < 0)
        {
            CPrint.Warn("Item index range out.");
            return false;
        }

        for (int y = pos.y; y < pos.y + itemUI.ItemGridSize.y; y++)
        {
            for (int x = pos.x; x < pos.x + itemUI.ItemGridSize.x; x++)
            {
                // 같은 인벤토리 이동일 때
                if (isMove && itemUI == _containItems[GetIndex(x, y)])
                {
                    continue;
                }

                if (_containItems[GetIndex(x, y)] != null)
                {
                    CPrint.Warn($"[{x}, {y}] already contain.");
                    return false;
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
    public Vector2Int GetItemPosInt(Vector2 pos)
    {
        int x = ((int)(pos.x / (_onebyOneSize.x + _spaceSize.x)));
        int y = ((int)(pos.y / (_onebyOneSize.y + _spaceSize.y)));

        return new Vector2Int(x, -y);
    }
}
