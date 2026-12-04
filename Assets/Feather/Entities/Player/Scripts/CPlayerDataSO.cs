

using UnityEngine;

[CreateAssetMenu(fileName = "CPlayerDataSO_", menuName = "Data/PlayerData")]
public class CPlayerDataSO : CEntityDataSO
{
    #region Inspector
    [Header("Player Data")]
    [SerializeField] private float _baseMagnetRange = 5;               // 자석 범위
    [SerializeField] private  float _baseInvincibilityDuration = 1;     // 무적 시간
    #endregion

    #region Property
    public float BaseMagnetRange => _baseMagnetRange;
    public float BaseInvincibilityDuration => _baseInvincibilityDuration;
    #endregion

    protected override void OnValidate()
    {
        base.OnValidate();

        Mathf.Max(1, _baseMagnetRange);
        Mathf.Max(0.1f, _baseInvincibilityDuration);
    }
}
