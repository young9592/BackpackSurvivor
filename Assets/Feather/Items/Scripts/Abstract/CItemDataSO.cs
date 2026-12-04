using UnityEngine;

[CreateAssetMenu(fileName = "ItemSO_", menuName = "Data/Item")]
public class CItemDataSO : ScriptableObject
{
    #region Inspector
    [Header("Item Infomation")]
    [SerializeField] private string _id;
    [SerializeField] private string _name;
    [SerializeField] private int _baseDamage = 1;
    [SerializeField] private float _baseDelay = 1f;
    [SerializeField] private Sprite _itemSprite;
    [SerializeField] private Vector2Int _gridSize;
    [SerializeField] private CFireStrategySO _fireStrategy;

    #endregion

    #region Property
    public string Id => _id;
    public string Name => _name;
    public int BaseDamage => _baseDamage;
    public float BaseDelay => _baseDelay;
    public Sprite ItemSprite => _itemSprite;
    public Vector2Int GridSize => _gridSize;
    public int Width => _gridSize.x;
    public int Height => _gridSize.y;
    public CFireStrategySO FireStrategy => _fireStrategy;
    #endregion


    private void OnValidate()
    {
        if (string.IsNullOrWhiteSpace(_id))
        {
            CPrint.InvalidData(this);
        }

        if (string.IsNullOrWhiteSpace(_name))
        {
            CPrint.InvalidData(this);
        }

        if (_itemSprite == null)
        {
            CPrint.InvalidData(this);
        }

        if (_fireStrategy == null)
        {
            CPrint.InvalidData(this);
        }

        Mathf.Max(0, _baseDamage);
        Mathf.Max(0.1f, _baseDelay);

        // 아이템 크기 최소 1x1
        _gridSize.x = Mathf.Max(1, _gridSize.x);
        _gridSize.y = Mathf.Max(1, _gridSize.y);
    }
}
