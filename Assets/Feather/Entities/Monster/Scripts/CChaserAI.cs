using UnityEngine;

public class CChaserAI : CMonsterAI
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

        _monsterState = EMonsterState.Chase;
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
                break;
            default:
                break;
        }
    }
}
