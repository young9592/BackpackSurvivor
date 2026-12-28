using System;
using Cysharp.Threading.Tasks;
using UnityEngine;

[CreateAssetMenu(fileName = "CBusterStrategySO_", menuName = "Data/FireStratagy/Burster")]
public class CBusterStrategySO : CFireStrategySO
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

    [Header("Burster Delay")]
    [SerializeField] private float _bursterDelay = 0.1f;
    #endregion

    #region Field
    private EffectContext _effectContext;
    #endregion


    public override async UniTask<bool> Fire(FireContext fireContext)
    {
        _effectContext = new EffectContext(_type, _movement, _collision);

        Transform targetTr = CTargetFinder.FindTarget(_targetSelection, fireContext.ownerTr.position);

        for (int i = 0; i < fireContext.projectileCount; i++)
        {
            CEffectFactory.Instance.CreateEffect(_effectId, fireContext, targetTr, _effectContext);

            await UniTask.Delay(TimeSpan.FromSeconds(_bursterDelay));
        }

        await UniTask.NextFrame();
        return true;
    }
}
