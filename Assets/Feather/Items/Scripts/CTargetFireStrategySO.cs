using System.Collections;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using UnityEngine;

[CreateAssetMenu(fileName = "CTargetFireStratagySO_", menuName = "Data/FireStratagy/Target")]
public class CTargetFireStrategySO : CFireStrategySO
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


    public override async UniTask Fire(FireContext fireContext)
    {
        _effectContext = new EffectContext(_type, _movement, _collision);

        if (fireContext.ownerTr == null)
        {
            return;
        }

        CEffectFactory.Instance.CreateEffect(_effectId, fireContext, fireContext.ownerTr, _effectContext);

        await UniTask.NextFrame();
    }
}
