using System;
using UnityEngine;

public class CPlayer : CEntity
{
    #region Field
    private Transform _tr;
    private PlayerState _currentState = PlayerState.IDLE;
    private bool _isReady = false;
    private bool _isInvincibility = false;
    private float _nextInvincibleTime = 0f;

    private float _pushPower = 2f;
    private float _pushRange;
    #endregion

    #region Event
    public event Action<CPlayer> OnChangedHealth;
    #endregion

    #region Property
    public bool IsReady => _isReady;
    public float PushRange => _pushRange;

    #endregion

    protected override void Awake()
    {
        base.Awake();

        _tr = GetComponent<Transform>();

        _pushRange = gameObject.GetComponent<SphereCollider>().radius;
        _pushPower = BaseMoveSpeed * 2f;
    }

    private void Update()
    {
        if (!_isReady)
        {
            return;
        }

        Move();
        CheckInvincible();
    }

    public void Initialize(CPlayerDataSO dataSO)
    {
        _entityDataSO = dataSO;

        _currentHealth = MaxHealth;
        _currentDamage = BaseDamage;
        _currentDefense = BaseDefense;
        _currentMoveSpeed = BaseMoveSpeed;
        _isDead = false;

        _isReady = true;
        CPrint.Ready(this);
    }

    private void Move()
    {
        if (CInputManager.Instance == null)
        {
            CPrint.NullMessage(this);
            return;
        }

        if (_isDead)
        {
            return;
        }

        //1. 이동 
        float moveX = CInputManager.Instance.MoveX;
        float moveY = CInputManager.Instance.MoveY;

        Vector3 moveVec = new(moveX, 0, moveY);

        bool isMoving = moveVec.sqrMagnitude > 0.0001f;

        if (isMoving)
        {
            //TODO: 추후에 상황에 따라 이속 변경 필요?
            _tr.position += moveVec.normalized * _currentMoveSpeed * Time.deltaTime;

            //2. 방향에 맞춰 이미지 조정
            if (moveX > 0f)
            {
                _entityVisual.SetFlipX(true);
            }
            else if (moveX < 0f)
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
        CDamagePopupManager.Instance.ShowHeal(gameObject.transform.position, heal);

        _currentHealth = Mathf.Min(MaxHealth, _currentHealth);
        OnChangedHealth?.Invoke(this);
    }
    public void TakeDamage(int damage)
    {
        int totalDamage = Mathf.Max(1, damage - _currentDefense);
        CDamagePopupManager.Instance.ShowDamage(gameObject.transform.position, totalDamage);

        _currentHealth -= totalDamage;
        _currentHealth = Mathf.Max(0, _currentHealth);

        _entityVisual.HitEffect();

        OnChangedHealth?.Invoke(this);

        if (_currentHealth <= 0 && !_isDead)
        {
            _isDead = true;
            _spum.PlayAnimation(PlayerState.DEATH, 0);
        }
    }

    private void CheckInvincible()
    {
        if (_isInvincibility)
        {
            if (_nextInvincibleTime <= Time.time)
            {
                _isInvincibility = false;
            }
        }
    }

    private void OnTriggerStay(Collider other)
    {


        if (other.gameObject.layer == LayerMask.NameToLayer("Monster"))
        {
            if (!other.TryGetComponent(out CMonster monster))
            {
                return;
            }

            Vector3 dist = transform.position - other.gameObject.transform.position;
            dist.y = 0f;

            if (dist.sqrMagnitude < 0.0001f)
            {
                return;
            }

            float overlap = Mathf.Max(0f, _pushRange + monster.PushRange);
            float force = overlap * _pushPower;

            transform.position += dist.normalized * force * Time.fixedDeltaTime;

            if (_isInvincibility)
            {
                return;
            }

            int damage = monster.CurrentDamage;

            _isInvincibility = true;
            _nextInvincibleTime = Time.time + ((CPlayerDataSO)_entityDataSO).BaseInvincibilityDuration;
            TakeDamage(damage);
        }
    }
}
