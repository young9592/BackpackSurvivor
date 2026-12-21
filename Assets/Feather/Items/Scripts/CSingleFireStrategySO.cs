using System.Threading.Tasks;
using Cysharp.Threading.Tasks;
using UnityEngine;

[CreateAssetMenu(fileName = "CSingleFireStratagySO_", menuName = "Data/FireStratagy")]
public class CSingleFireStrategySO : CFireStrategySO
{
    #region Inspector
    [Header("Effect ID")]
    [SerializeField] private EEffectId _effectId;
    
    [Header("Target Selection")]
    [SerializeField] private ETargetSelection _targetSelection = ETargetSelection.None;

    [Header("Effect Type")]
    [SerializeField] private EEffectType _type;
    [SerializeField] private EProjectileMovement _movement;
    [SerializeField] private EProjectileCollision _collision;
    #endregion

    #region Field
    private EffectContext _effectContext;
    #endregion

    private void Awake()
    {
        _effectContext = new EffectContext(_type, _movement, _collision);
    }

    public override async UniTask Fire(FireContext fireContext)
    {
        Vector3 spawnPos = fireContext.ownerTr.position;

        CEffectFactory.Instance.CreateEffect(_effectId, fireContext, _targetSelection, _effectContext, spawnPos);

        await UniTask.NextFrame();
    }
}
