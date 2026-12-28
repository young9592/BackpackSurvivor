using Cysharp.Threading.Tasks;
using UnityEngine;

[CreateAssetMenu(fileName = "CBowFireStratagySO_", menuName = "Data/FireStratagy/Bow")]
public class CBowFireStrategySO : CFireStrategySO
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

    [Header("Space Offset")]
    [SerializeField] private float _spacing = 0.5f;
    [SerializeField] private float _angle = 15f;
    #endregion

    #region Field
    private EffectContext _effectContext;
    #endregion


    public override async UniTask<bool> Fire(FireContext fireContext)
    {
        _effectContext = new EffectContext(_type, _movement, _collision);

        Transform targetTr = CTargetFinder.FindTarget(_targetSelection, fireContext.ownerTr.position);

        if (targetTr == null)
        {
            return false;
        }

        Vector3 dir = (targetTr.position - fireContext.ownerTr.position).normalized;

        Vector3 right = Vector3.Cross(Vector3.up, dir).normalized;

        for (int i = 0; i < fireContext.projectileCount; i++)
        {
            float offset = (i - (fireContext.projectileCount - 1) * 0.5f) * _spacing;

            Vector3 offsetPos = right * offset;

            float offsetAngle = (i - (fireContext.projectileCount - 1) * 0.5f)  * _angle;

            CEffectFactory.Instance.CreateEffect(_effectId, fireContext, targetTr, _effectContext, offsetPos, offsetAngle);
        }

        await UniTask.NextFrame();
        return true;
    }
}
