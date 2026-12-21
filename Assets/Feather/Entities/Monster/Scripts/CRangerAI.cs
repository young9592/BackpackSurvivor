using UnityEngine;

public class CRangerAI : CMonsterAI
{
    #region Field
    private float _nextTime = 0f;
    #endregion

    public override void ChangeState()
    {
        if (_player == null || _playerTr == null)
        {
            return;
        }

        if (_player.IsDead)
        {
            _monsterState = EMonsterState.Idle;

        }

        float targetDist = (_playerTr.position - transform.position).sqrMagnitude;

        if (targetDist > _monster.MonsterRangeDist)
        {
            _monsterState = EMonsterState.Chase;
            return;
        }

        if (_nextTime > Time.time)
        {
            _monsterState = EMonsterState.Idle;
        }
        else
        {
            _monsterState = EMonsterState.Attack;
        }

    }
    public override void ActiveState()
    {
        if (_player == null || _playerTr == null)
        {
            return;
        }

        switch (_monsterState)
        {
            case EMonsterState.Idle:
                _monster.Move(Vector3.zero);
                break;
            case EMonsterState.Move:
                break;
            case EMonsterState.Chase:
                Vector3 dir = (_playerTr.position - transform.position).normalized;
                _monster.Move(dir);
                break;
            case EMonsterState.Attack:
                if (_nextTime <= Time.time)
                {
                    _nextTime = Time.time + _monster.MonsterDataSO.RangeDelay;
                    _monster.Attack(_playerTr);
                }
                break;
            default:
                break;
        }
    }
}
