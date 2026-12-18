using System;
using Cysharp.Threading.Tasks;
using Unity.VisualScripting;
using UnityEngine;

public class CMonster : CEntity
{
    #region Field
    private float _multiplier = 1f;

    private PlayerState _currentState;
    #endregion

    #region Property
    public new int MaxHealth => Mathf.CeilToInt(_entityDataSO.MaxHealth * _multiplier);
    public EMonsterTier MonsterTier => (_entityDataSO as CMonsterDataSO).MonsterTier;
    public EMonsterAI MonsterAI => (_entityDataSO as CMonsterDataSO).MonsterAI;
    public float MonsterRangeDist => (_entityDataSO as CMonsterDataSO).RangeDist;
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

    public void Attack()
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

        if (_currentState != nextState)
        {
            _currentState = nextState;
            _spum.PlayAnimation(nextState, index);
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

    public void TakeDamage(int damage)
    {
        _currentHealth -= Mathf.Max(1, damage - _currentDefense);

        _currentHealth = Mathf.Max(0, _currentHealth);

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
