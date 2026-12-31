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
    Explosive,
    ArriveExplosive,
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
    #region Inspector
    [Header("Hit Effect Id")]
    [SerializeField] private EEffectId _hitEffectId;

    [Header("Explosive Area Effect Id")]
    [SerializeField] private EEffectId _explosiveAreaEffectId;

    [Header("Tile Delay")]
    [SerializeField] private float _delay = 1f;
    [SerializeField] private float _startHitTimeDelay = 0f;
    [SerializeField] private int _maxHit = -1;
    #endregion

    #region Field
    private FireContext _fireContext;
    private Transform _targetTr;
    private EffectContext _effectContext;
    private Vector3 _offsetPos;

    private string _targetLayerName;
    private Vector3 _targetPos;
    // 피격된 개체인가?
    private HashSet<GameObject> _hitList = new();
    private float _nextTime = 0f;
    private float _startHitTime = 0f;
    private int _currentHit = 0;
    private bool _isSpriteRenderer = false;
    #endregion

    public void Initialize(FireContext fireContext, Transform targetTr, EffectContext effectContext, Vector3 offsetPos, float offsetAngle = 0f)
    {

        _fireContext = fireContext;
        _targetTr = targetTr;
        _effectContext = effectContext;
        _offsetPos = offsetPos;

        _isSpriteRenderer = gameObject.TryGetComponent(out SpriteRenderer _);

        if (_targetTr == null)
        {
            Vector3 randomDir = Random.insideUnitSphere;
            randomDir.y = 0;
            randomDir.Normalize();


            Vector3 dir = (randomDir - transform.position).normalized;

            dir = Quaternion.Euler(0, Random.Range(0, 360f), 0) * dir;

            switch (_effectContext.effectType)
            {
                case EEffectType.Projectile_Target:
                    _targetPos = transform.position + dir + _offsetPos;
                    break;
                case EEffectType.Projectile_Direction:
                    _targetPos = transform.position + dir * 100f + _offsetPos;
                    break;
                case EEffectType.Tile:
                    _nextTime = Time.time + _delay + _startHitTimeDelay;
                    _startHitTime = Time.time + _startHitTimeDelay;
                    _currentHit = 0;
                    break;
                case EEffectType.Buff:
                    break;
                default:
                    break;
            }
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
                    _nextTime = Time.time + _delay + _startHitTimeDelay;
                    _startHitTime = Time.time + _startHitTimeDelay;
                    _currentHit = 0;
                    break;
                case EEffectType.Buff:
                    break;
                default:
                    break;
            }
        }

        if (_fireContext.owner == EEffectOwner.Monster)
        {
            _targetLayerName = "Player";
        }
        else
        {
            _targetLayerName = "Monster";
        }

        _hitList.Clear();
    }

    private void Update()
    {
        MoveEffect();
        ResetAreaEffectTimer();
    }

    private void OnDisable()
    {
        foreach (var trail in GetComponentsInChildren<TrailRenderer>(true))
        {
            trail.emitting = false;
            trail.Clear();
        }
    }

    private void OnTriggerStay(Collider other)
    {
        switch (_effectContext.effectType)
        {
            case EEffectType.Projectile_Target:
            case EEffectType.Projectile_Direction:
                break;
            case EEffectType.Tile:
                if (_startHitTime > Time.time)
                {
                    return;
                }
                break;
            default:
                return;
        }

        switch (_effectContext.collision)
        {
            case EProjectileCollision.None:
                break;
            case EProjectileCollision.SingleHit:
                break;
            case EProjectileCollision.Piercing:
                break;
            case EProjectileCollision.Explosive:
                break;
            case EProjectileCollision.ArriveExplosive:
                return;
            default:
                break;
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

        if (!_isSpriteRenderer)
        {
            Vector3 dir = dist.normalized;
            transform.rotation = Quaternion.LookRotation(dir, Vector3.up);
        }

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
            case EProjectileCollision.ArriveExplosive:
                FireContext fireContext = new(_fireContext.owner, transform, _fireContext.damage, 1, 0);
                EffectContext effectContext = new(EEffectType.Tile, EProjectileMovement.Straight, EProjectileCollision.Piercing);

                CEffectFactory.Instance.CreateEffect(_explosiveAreaEffectId, fireContext, null, effectContext);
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
            monster.TakeDamage(transform.position, Mathf.CeilToInt(_fireContext.damage * UnityEngine.Random.Range(0.8f, 1.5f)));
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
                //TODO: 타격시 폭발 이펙트 추가
                gameObject.SetActive(false);
                break;
            case EProjectileCollision.ArriveExplosive:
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
            case EEffectId.Projectile_Fire_Hit:
            case EEffectId.Projectile_Ice_Hit:
            case EEffectId.Projectile_Light_Hit:
                CEffectFactory.Instance.CreateInstanceEffect(_hitEffectId, hitPos);
                break;
            default:
                break;
        }
    }

    private void ResetAreaEffectTimer()
    {
        if (_effectContext.effectType != EEffectType.Tile)
        {
            return;
        }

        if (_nextTime > Time.time)
        {
            return;
        }

        _nextTime = Time.time + _delay;

        if (_maxHit != -1)
        {
            if (_maxHit <= _currentHit)
            {
                return;
            }

            _currentHit++;
        }
        _hitList.Clear();
    }


}
