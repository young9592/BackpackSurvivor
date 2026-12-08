using UnityEngine;

public class CPlayer : CEntity
{
    #region Inspector

    #endregion

    #region Field
    private Transform _tr;
    private PlayerState _currentState = PlayerState.IDLE;
    private bool _isReady = false;
    #endregion

    #region Property
    public bool IsReady => _isReady;

    #endregion

    protected override void Awake()
    {
        base.Awake();

        _tr = GetComponent<Transform>();
    }

    private void Update()
    {
        if (!_isReady)
        {
            return;
        }

        Move();
    }

    public void Initialize(CPlayerDataSO dataSO)
    {
        _entityDataSO = dataSO;

        _currentHealth = MaxHealth;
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

        //1. 이동 
        float moveX = CInputManager.Instance.MoveX;
        float moveY = CInputManager.Instance.MoveY;

        Vector3 moveVec = new Vector3(moveX, 0, moveY);

        bool isMoving = moveVec.sqrMagnitude > 0.0001f;

        if (isMoving)
        {
            //TODO: 추후에 상황에 따라 이속 변경 필요?
            _tr.position += moveVec.normalized * _entityDataSO.BaseMoveSpeed * Time.deltaTime;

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
}
