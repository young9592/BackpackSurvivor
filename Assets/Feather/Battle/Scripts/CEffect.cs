using System.Collections.Generic;
using UnityEngine;

public enum EEffectType
{
    Projectile_Target,
    Projectile_Direction,
    Tile,
    Buff,
}

public enum EProjectileMovement
{
    Straight,
    Homing,
    Spiral,
    Boomerang
}

public enum EProjectileCollision
{
    None,
    SingleHit,
    Piercing,
    Explosive
}

public struct EffectContext
{
    public EEffectType effectType;
    public EProjectileMovement movement;
    public EProjectileCollision collision;

    public EffectContext(EEffectType effectType, EProjectileMovement movement, EProjectileCollision collision)
    {
        this.effectType = effectType;
        this.movement = movement;
        this.collision = collision;
    }
}

public class CEffect : MonoBehaviour
{
    #region Field
    [Header("Hit Effect Id")]
    [SerializeField] private EEffectId _hitEffectId;
    #endregion

    #region Field
    private FireContext _fireContext;
    private Transform _targetTr;
    private EffectContext _effectContext;
    private Vector3 _offsetPos;

    private string _targetLayerName;
    private Vector3 _targetPos;
    private HashSet<GameObject> _hitList = new();
    #endregion

    public void Initialize(FireContext fireContext, Transform targetTr, EffectContext effectContext, Vector3 offsetPos, float offsetAngle = 0f)
    {

        _fireContext = fireContext;
        _targetTr = targetTr;
        _effectContext = effectContext;
        _offsetPos = offsetPos;


        if (_targetTr == null)
        {
            Vector3 randomDir = Random.insideUnitSphere;
            randomDir.y = 0;
            randomDir.Normalize();

            _targetPos = fireContext.ownerTr.position + randomDir * 10f;
        }
        else
        {
            Vector3 dir = _targetTr.position - transform.position;

            dir = Quaternion.Euler(0, offsetAngle, 0) * dir;

            switch (_effectContext.effectType)
            {
                case EEffectType.Projectile_Target:
                    _targetPos = transform.position + dir + _offsetPos;
                    break;
                case EEffectType.Projectile_Direction:
                    _targetPos = transform.position + dir * 100f + _offsetPos;
                    break;
                case EEffectType.Tile:
                    break;
                case EEffectType.Buff:
                    break;
                default:
                    break;
            }
        }

        if (_fireContext.ownerTr.gameObject.layer == LayerMask.NameToLayer("Player"))
        {
            _targetLayerName = "Monster";
        }
        else
        {
            _targetLayerName = "Player";
        }

        _hitList.Clear();
    }

    private void Update()
    {
        MoveEffect();
    }

    private void OnTriggerEnter(Collider other)
    {
        switch (_effectContext.effectType)
        {
            case EEffectType.Projectile_Target:
            case EEffectType.Projectile_Direction:
            case EEffectType.Tile:
                break;
            default:
                return;
        }

        if (_hitList.Contains(other.gameObject))
        {
            return;
        }

        if (other != null && other.gameObject.layer == LayerMask.NameToLayer(_targetLayerName))
        {
            OnEffect(other.gameObject);
        }
    }

    private void MoveEffect()
    {
        switch (_effectContext.effectType)
        {
            case EEffectType.Projectile_Target:
            case EEffectType.Projectile_Direction:
                break;
            default:
                return;
        }

        switch (_effectContext.movement)
        {
            case EProjectileMovement.Straight:
                break;
            case EProjectileMovement.Homing:
                _targetPos = _targetTr.position;
                break;
            case EProjectileMovement.Spiral:
                break;
            case EProjectileMovement.Boomerang:
                break;
            default:
                break;
        }

        Vector3 dist = _targetPos - transform.position;
        Vector3 dir = dist.normalized;
        transform.rotation = Quaternion.LookRotation(dir, Vector3.up);

        if (dist.sqrMagnitude <= 0.1f)
        {
            OnArrivedEffect();
            return;
        }

        transform.position = Vector3.MoveTowards(transform.position, _targetPos, _fireContext.projectileSpeed * Time.deltaTime);
    }

    private void OnArrivedEffect()
    {
        switch (_effectContext.collision)
        {
            case EProjectileCollision.Explosive:
                break;
            default:
                break;
        }

        gameObject.SetActive(false);
    }

    private void OnEffect(GameObject obj)
    {
        if (_targetLayerName == "Monster")
        {
            if (!obj.TryGetComponent(out CMonster monster))
            {
                return;
            }

            CallHitEffect(obj.transform.position);
            monster.TakeDamage(transform.position, _fireContext.damage);
        }
        else if (_targetLayerName == "Player")
        {
            if (!obj.TryGetComponent(out CPlayer player))
            {
                return;
            }

            CallHitEffect(player.gameObject.transform.position);
            player.TakeDamage(_fireContext.damage);
        }

        _hitList.Add(obj);

        switch (_effectContext.collision)
        {
            case EProjectileCollision.None:
                break;
            case EProjectileCollision.SingleHit:
                gameObject.SetActive(false);
                break;
            case EProjectileCollision.Piercing:
                break;
            case EProjectileCollision.Explosive:
                //TODO: Å¸°Ý½Ã Æø¹ß ÀÌÆåÆ® Ãß°¡
                gameObject.SetActive(false);
                break;
            default:
                break;
        }
    }

    private void CallHitEffect(Vector3 hitPos)
    {
        switch (_hitEffectId)
        {
            case EEffectId.Projectile_Magic_Hit:
            case EEffectId.PRojectile_Fire_Hit:
            case EEffectId.Projectile_Ice_Hit:
            case EEffectId.Projectile_Light_Hit:
                CEffectFactory.Instance.CreateHitEffect(_hitEffectId, hitPos);
                break;
            default:
                break;
        }
    }


}
