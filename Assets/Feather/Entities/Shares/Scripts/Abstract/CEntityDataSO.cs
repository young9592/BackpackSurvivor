using UnityEngine;


[CreateAssetMenu(fileName = "CEntityDataSO_", menuName = "Data/EntityData")]
public class CEntityDataSO : ScriptableObject
{
    #region Inspector
    [Header("Entity Infomation")]
    [SerializeField] private string _id = "";
    [SerializeField] private string _name = "";
    [SerializeField] private int _maxBaseHealth = 100;
    [SerializeField] private int _baseDamage = 1;
    [SerializeField] private int _baseDefense = 0;
    [SerializeField] private int _baseMoveSpeed = 1;
    [SerializeField] private GameObject _prefab;
    #endregion

    #region Property
    public string Id => _id;
    public string Name => _name;
    public int MaxHealth => _maxBaseHealth;
    public int BaseDamage => _baseDamage;
    public int BaseDefense => _baseDefense;
    public int BaseMoveSpeed => _baseMoveSpeed;
    public GameObject Prefab => _prefab;
    #endregion

    protected virtual void OnValidate()
    {
        if (string.IsNullOrWhiteSpace(_id))
        {
            CPrint.InvalidData(this);
        }

        if (string.IsNullOrWhiteSpace(_name))
        {
            CPrint.InvalidData(this);
        }

        Mathf.Max(1, _maxBaseHealth);
        Mathf.Max(0, _baseDamage);
        Mathf.Max(0, _baseDefense);
        Mathf.Max(1, _baseMoveSpeed);
    }
}
