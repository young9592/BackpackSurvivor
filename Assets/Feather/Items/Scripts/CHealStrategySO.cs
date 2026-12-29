using Cysharp.Threading.Tasks;
using UnityEngine;

[CreateAssetMenu(fileName = "CHealStrategySO_", menuName = "Data/FireStratagy/Heal")]
public class CHealStrategySO : CFireStrategySO
{
    #region Inspector
    [Header("Effect ID")]
    [SerializeField] private EEffectId _effectId;

    [Header("Burster Delay")]
    [SerializeField] private float _regenerationHealth = 0.3f;
    #endregion


    public override async UniTask Fire(FireContext fireContext)
    {
        switch (fireContext.owner)
        {
            case EEffectOwner.Player:
                if (!fireContext.ownerTr.TryGetComponent(out CPlayer player))
                {
                    return;
                }

                if (Mathf.Clamp01((float)player.CurrentHealth / (float)player.MaxHealth) > _regenerationHealth)
                {
                    return;
                }

                player.Heal(fireContext.damage);
                CEffectFactory.Instance.CreateInstanceEffect(_effectId, Vector3.zero, fireContext.ownerTr);
                break;
            case EEffectOwner.Monster:

                if (!fireContext.ownerTr.TryGetComponent(out CMonster monster))
                {
                    return;
                }

                if (Mathf.Clamp01((float)monster.CurrentHealth / (float)monster.MaxHealth) > _regenerationHealth)
                {
                    return;
                }

                monster.Heal(fireContext.damage);
                CEffectFactory.Instance.CreateInstanceEffect(_effectId, Vector3.zero, fireContext.ownerTr);
                break;
            default:
                break;
        }

        await UniTask.NextFrame();
    }
}
