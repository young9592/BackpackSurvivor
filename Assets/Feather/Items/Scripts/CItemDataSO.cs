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
    [SerializeField] private int _baseProjectileCount = 1;
    [SerializeField] private float _baseProjectileSpeed = 1f;
    [SerializeField] private Sprite _itemSprite;
    [SerializeField] private Vector2Int _gridSize;
    [SerializeField] private CFireStrategySO _fireStrategy;

    [Header("Upgrade Multiplier")]
    [SerializeField] private float _damageMultiplier = 1.8f;
    [SerializeField] private float _delayMultiplier = 0.8f;
    [SerializeField] private float _projectileCountMultiplier = 2f;
    [SerializeField] private float _projectileSpeedMultiplier = 1.2f;
    #endregion

    #region Property
    public string Id => _id;
    public string Name => _name;
    public int BaseDamage => _baseDamage;
    public float BaseDelay => _baseDelay;
    public int BaseProjectileCount => _baseProjectileCount;
    public float BaseProjectileSpeed => _baseProjectileSpeed;
    public float DamageMultiplier => _damageMultiplier;
    public float DelayMultiplier => _delayMultiplier;
    public float ProjectileCountMultiplier => _projectileCountMultiplier;
    public float ProjectileSpeedMultiplier => _projectileSpeedMultiplier;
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
        Mathf.Max(1, _baseProjectileCount);
        Mathf.Max(0, _baseProjectileSpeed);

        Mathf.Min(1f, _damageMultiplier);
        Mathf.Max(1f, _delayMultiplier);
        Mathf.Max(1f, _projectileCountMultiplier);
        Mathf.Max(1f, _projectileSpeedMultiplier);

        // 아이템 크기 최소 1x1
        _gridSize.x = Mathf.Max(1, _gridSize.x);
        _gridSize.y = Mathf.Max(1, _gridSize.y);
    }
}
