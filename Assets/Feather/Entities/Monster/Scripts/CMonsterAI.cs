using UnityEngine;



public abstract class CMonsterAI : MonoBehaviour
{
    public enum EMonsterState
    {
        Idle,
        Move,
        Chase,
        Attack,
    }

    #region Field
    protected CPlayer _player;
    protected Transform _playerTr;

    protected CMonster _monster;
    protected EMonsterState _monsterState = EMonsterState.Idle;
    #endregion

    protected virtual void Awake()
    {
        _monster = GetComponent<CMonster>();
    }

    public void ReadyAI()
    {
        _player = CMonsterManager.Instance.Player;
        _playerTr = CMonsterManager.Instance.PlayerTr;

        if (_player == null || _playerTr == null)
        {
            CPrint.NullMessage(this);
            enabled = false;
            return;
        }
    }

    public abstract void ChangeState();

    public abstract void ActiveState();
}
