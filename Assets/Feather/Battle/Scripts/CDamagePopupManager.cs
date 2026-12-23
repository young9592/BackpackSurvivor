using TMPro;
using UnityEngine;

public class CDamagePopupManager : MonoBehaviour
{
    #region Inspector
    [Header("Object Pool")]
    [SerializeField] private CObjectPool _pool;
    #endregion

    #region Field
    private string[] _damages = new string[10000];

    private static CDamagePopupManager _instance;
    #endregion

    #region Property
    public static CDamagePopupManager Instance => _instance;
    #endregion

    private void Awake()
    {
        if (_pool == null)
        {
            CPrint.NullMessage(this);
            enabled = false;
            return;
        }

        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
            return;
        }

        _instance = this;

        for (int i = 0; i < 10000; i++)
        {
            _damages[i] = i.ToString();
        }
    }

    private void OnDestroy()
    {
        if (_instance == this)
        {
            _instance = null;
        }
    }

    public void ShowDamage(Vector3 pos, int damage)
    {
        GameObject damagePrefab = _pool.SpawnUIObject(pos);

        if (damagePrefab == null)
        {
            return;
        }

        TextMeshPro textMesh = damagePrefab.GetComponent<TextMeshPro>();

        textMesh.text = _damages[damage];



        damagePrefab.SetActive(true);
    }
}
