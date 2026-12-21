using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using UnityEngine;

public enum EEffectType
{
    Projectile,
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
    private ETargetSelection _targetSelection;
    private EffectContext _effectContext;

    private string _targetLayerName;
    private Transform _target;
    private Vector3 _targetPos;
    private HashSet<GameObject> _hitList = new();
    #endregion

    public void Initialize(FireContext fireContext, ETargetSelection selection, EffectContext effectContext)
    {

        _fireContext = fireContext;
        _targetSelection = selection;
        _effectContext = effectContext;

        _target = CTargetFinder.FindTarget(_targetSelection, fireContext.ownerTr.position);

        if (_target == null)
        {
            Vector3 randomDir = Random.insideUnitSphere;
            randomDir.y = 0;
            randomDir.Normalize();

            _targetPos = fireContext.ownerTr.position + randomDir * 10f;
        }
        else
        {
            _targetPos = _target.position;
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
        if (_effectContext.effectType != EEffectType.Projectile)
        {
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
        if (_effectContext.effectType != EEffectType.Projectile)
        {
            return;
        }

        switch (_effectContext.movement)
        {
            case EProjectileMovement.Straight:
                break;
            case EProjectileMovement.Homing:
                _targetPos = _target.position;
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

            CallHitEffect();
            monster.TakeDamage(transform.position, _fireContext.damage);
            gameObject.SetActive(false);
        }
        else if (_targetLayerName == "Player")
        {
            if (!obj.TryGetComponent(out CPlayer player))
            {
                return;
            }

            CallHitEffect();
            player.TakeDamage(_fireContext.damage);
            gameObject.SetActive(false);
        }

        _hitList.Add(obj);
    }

    private void CallHitEffect()
    {
        switch (_hitEffectId)
        {
            case EEffectId.Projectile_Magic_Hit:
            case EEffectId.PRojectile_Fire_Hit:
            case EEffectId.Projectile_Ice_Hit:
            case EEffectId.Projectile_Light_Hit:
                CEffectFactory.Instance.CreateEffect(_hitEffectId, _fireContext, _targetSelection, _effectContext, transform.position);
                break;
            default:
                break;
        }
    }


}
