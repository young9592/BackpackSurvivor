using UnityEngine;

public abstract class CEntity : MonoBehaviour
{
	#region Inspector
	[Header("EntityData")]
	[SerializeField] protected CEntityDataSO _entityDataSO;

    [Header("EntityVisual")]
    [SerializeField] protected CEntityVisual _entityVisual;

    [Header("Animator")]
    [SerializeField] protected SPUM_Prefabs _spum;

    [Header("Current State")]
    [SerializeField] protected int _currentHealth = 0;
    [SerializeField] protected bool _isDead = false;
    #endregion

    #region Property
    public int CurrentHealth => _currentHealth;
    public int MaxHealth => _entityDataSO.MaxHealth;
    public bool IsDead => _isDead;
    #endregion

    protected virtual void Awake()
    {
        _entityVisual = GetComponent<CEntityVisual>();
        _spum = GetComponent<SPUM_Prefabs>();

        if (
            _entityDataSO == null ||
            _entityVisual == null ||
            _spum == null
            )
        {
            CPrint.NullMessage(this);
            enabled = false;
            return;
        }

        _spum.OverrideControllerInit();
    }
}
