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
    public new int MaxHealth => Mathf.CeilToInt(_entityDataSO.MaxHealth * (1 + _multiplier * 0.1f));
    public CMonsterDataSO MonsterDataSO => _entityDataSO as CMonsterDataSO;
    public EMonsterTier MonsterTier => MonsterDataSO.MonsterTier;
    public EMonsterAI MonsterAI => MonsterDataSO.MonsterAI;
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
            case EMonsterAI.Mage:
                gameObject.AddComponent<CMageAI>();
                break;
            case EMonsterAI.Warrior:
                gameObject.AddComponent<CWarriorAI>();
                break;
            case EMonsterAI.Berserker:
                gameObject.AddComponent<CBerserkerAI>();
                break;
            case EMonsterAI.King:
                gameObject.AddComponent<CKingAI>();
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

        if (other.gameObject.layer == LayerMask.NameToLayer("Monster"))
        {
            if (!other.TryGetComponent(out CMonster otherMonster))
            {
                return;
            }

            Vector3 dist = transform.position - other.gameObject.transform.position;
            dist.y = 0f;

            if (dist.sqrMagnitude < 0.0001f)
            {
                return;
            }


            float weight = 1f;

            if (MonsterTier > otherMonster.MonsterTier)
            {
                int tier = (int)(MonsterTier - otherMonster.MonsterTier);

                weight /= Mathf.Pow(3f, tier);
            }

            float range = _pushRange + otherMonster.PushRange;
            float overlap = Mathf.Max(0f, range - dist.magnitude);
            float ratio = Mathf.Clamp01(overlap / range);

            float force = _pushPower * Mathf.Lerp(0.5f, 1f, ratio) * weight;

            transform.position += dist.normalized * force * Time.fixedDeltaTime;

        }
        else if (other.gameObject.layer == LayerMask.NameToLayer("Player"))
        {
            if (!other.TryGetComponent(out CPlayer player))
            {
                return;
            }

            Vector3 dist = transform.position - other.gameObject.transform.position;
            dist.y = 0f;

            if (dist.sqrMagnitude < 0.0001f)
            {
                return;
            }

            float overlap = Mathf.Max(0f, _pushRange + player.PushRange);
            float force = overlap * _pushPower;

            transform.position += dist.normalized * force * Time.fixedDeltaTime;
        }
    }


    public void Initialize(float multiplier = 1f)
    {
        _multiplier = multiplier;

        _currentHealth = MaxHealth;
        _currentDamage = Mathf.CeilToInt(BaseDamage * (1 + multiplier * 0.1f));
        _currentDefense = BaseDefense;
        _currentMoveSpeed = BaseMoveSpeed;
        _isDead = false;
    }

    // 오로지 애니메이션만 처리. 실제 작업은 AI에서 동작
    public bool Attack(Transform playerTr)
    {
        if (_isDead)
        {
            return false;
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

        return true;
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
    public void Heal(int heal)
    {
        _currentHealth += heal;

        _currentHealth = Mathf.Min(MaxHealth, _currentHealth);
        CDamagePopupManager.Instance.ShowHeal(gameObject.transform.position, heal);
        CBattleUIManager.Instance.ChangeEnemyHealth(this);
    }
    public void TakeDamage(Vector3 hitEffectPos, int damage)
    {
        if (_isDead)
        {
            return;
        }

        int totalDamage = Mathf.Max(1, damage - _currentDefense);

        CDamagePopupManager.Instance.ShowDamage(gameObject.transform.position, totalDamage);
        CBattleUIManager.Instance.ChangeEnemyHealth(this);

        _currentHealth -= totalDamage;

        _currentHealth = Mathf.Max(0, _currentHealth);

        Vector3 dir = transform.position - hitEffectPos;

        transform.position += dir.normalized * 0.2f;

        Vector3 pos = transform.position;

        pos.y = 0f;

        transform.position = pos;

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
