using UnityEngine;

public class CRangerAI : CMonsterAI
{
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
        }

        _monsterState = EMonsterState.Attack;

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
                _monster.Attack();
                break;
            default:
                break;
        }
    }
}
