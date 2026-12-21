using System;
using Cysharp.Threading.Tasks;
using UnityEngine;

public class CMonster : CEntity
{
    #region Field
    private float _multiplier = 1f;

    private PlayerState _currentState;

    private float _pushPower = 2f;
    private float _pushRange;

    #endregion

    #region Property
    public new int MaxHealth => Mathf.CeilToInt(_entityDataSO.MaxHealth * _multiplier);
    public CMonsterDataSO MonsterDataSO => _entityDataSO as CMonsterDataSO;
    public EMonsterTier MonsterTier => MonsterDataSO.MonsterTier;
    public EMonsterAI MonsterAI => MonsterDataSO.MonsterAI;
    public float MonsterRangeDist => MonsterDataSO.RangeDist;
    public float PushRange => _pushRange;
    #endregion

    protected override void Awake()
    {
        base.Awake();

        switch (MonsterAI)
        {
            case EMonsterAI.Chaser:
                gameObject.AddComponent<CChaserAI>();
                break;
            case EMonsterAI.Ranger:
                gameObject.AddComponent<CRangerAI>();
                break;
            default:
                break;
        }

        _pushRange = gameObject.GetComponent<SphereCollider>().radius;
        _pushPower = BaseMoveSpeed * 2f;
    }

    private void OnTriggerStay(Collider other)
    {
        if (other == null)
        {
            return;
        }

        if (other.gameObject.layer != LayerMask.NameToLayer("Monster"))
        {
            return;
        }

        if (!other.TryGetComponent(out CMonster orherMonster))
        {
            return;
        }


        Vector3 dist = transform.position - other.gameObject.transform.position;
        dist.y = 0f;

        if (dist.sqrMagnitude < 0.0001f)
        {
            return;
        }

        float overlap = Mathf.Max(0f, _pushRange + orherMonster.PushRange);
        float force = overlap * _pushPower;

        transform.position += dist.normalized * force * Time.fixedDeltaTime;
    }


    public void Initialize(float multiplier = 1f)
    {
        _multiplier = multiplier;

        _currentHealth = MaxHealth;
        _currentDamage = BaseDamage;
        _currentDefense = BaseDefense;
        _currentMoveSpeed = BaseMoveSpeed;
        _isDead = false;
    }

    public void Attack(Transform playerTr)
    {
        if (_isDead)
        {
            return;
        }

        PlayerState nextState = PlayerState.ATTACK;
        int index = 0;

        switch (MonsterAI)
        {
            case EMonsterAI.Chaser:
                index = 0;
                break;
            case EMonsterAI.Ranger:
                index = 2;
                break;
            default:
                break;
        }

        Vector3 dir = (playerTr.position - transform.position).normalized;

        if (dir.x > 0f)
        {
            _entityVisual.SetFlipX(true);
        }
        else if (dir.x < 0f)
        {
            _entityVisual.SetFlipX(false);
        }

        _currentState = nextState;
        _spum.PlayAnimation(nextState, index);

        if (MonsterAI == EMonsterAI.Ranger)
        {
            FireContext fireContext = new(transform, _currentDamage, MonsterDataSO.ProjectileCount, MonsterDataSO.ProjectileSpeed);
            EffectContext effectContext = new(EEffectType.Projectile, MonsterDataSO.ProjectileMovement, MonsterDataSO.ProjectileCollision);
            CEffectFactory.Instance.CreateEffect(MonsterDataSO.ProjectileId, fireContext, MonsterDataSO.TargetSelection, effectContext, transform.position);
        }
    }
    public void Move(Vector3 moveDir)
    {
        if (_isDead)
        {
            return;
        }

        //1. 이동 
        bool isMoving = moveDir.sqrMagnitude > 0.0001f;

        if (isMoving)
        {
            transform.position += _currentMoveSpeed * Time.deltaTime * moveDir;

            //2. 방향에 맞춰 이미지 조정
            if (moveDir.x > 0f)
            {
                _entityVisual.SetFlipX(true);
            }
            else if (moveDir.x < 0f)
            {
                _entityVisual.SetFlipX(false);
            }
        }

        //3. 이동 애니메이션
        PlayerState nextState = isMoving ? PlayerState.MOVE : PlayerState.IDLE;

        if (_currentState != nextState)
        {
            _currentState = nextState;
            _spum.PlayAnimation(nextState, 0);
        }
    }

    public void TakeDamage(Vector3 hitEffectPos, int damage)
    {
        if (_isDead)
        {
            return;
        }

        _currentHealth -= Mathf.Max(1, damage - _currentDefense);

        _currentHealth = Mathf.Max(0, _currentHealth);

        Vector3 dir = transform.position - hitEffectPos;

        transform.position += dir.normalized * 0.2f;

        _entityVisual.HitEffect();

        if (!_isDead && _currentHealth <= 0)
        {
            Die().Forget();
        }
    }

    public async UniTaskVoid Die()
    {
        _isDead = true;
        _spum.PlayAnimation(PlayerState.DEATH, 0);
        await UniTask.Delay(TimeSpan.FromSeconds(1));
        gameObject.SetActive(false);
    }



}
