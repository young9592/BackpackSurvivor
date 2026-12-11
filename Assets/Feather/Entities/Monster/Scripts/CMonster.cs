using UnityEngine;

public class CMonster : CEntity
{
    #region Field
    private float _multiplier = 1f;
    #endregion

    #region Property
    public new int MaxHealth => Mathf.CeilToInt(_entityDataSO.MaxHealth * _multiplier);
    public int Damage => _entityDataSO.BaseDamage;
    #endregion

    public void Initialize(float multiplier = 1f)
    {
        _multiplier = multiplier;

        _currentHealth = MaxHealth;
        _isDead = false;
    }
}
