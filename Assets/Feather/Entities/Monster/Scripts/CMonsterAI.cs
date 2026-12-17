using System.Collections;
using System.Collections.Generic;
using UnityEngine;



public class CMonsterAI : MonoBehaviour
{
    public enum EMonsterState
    {
        Idle,
        Move,
        Move_Target,
        Attack,
    }

    #region Field
    private CMonster _monster;
    private EMonsterAI _monsterAI;
    private EMonsterState _monsterState = EMonsterState.Idle;
    #endregion

    private void Awake()
    {
        _monster = GetComponent<CMonster>();
        _monsterAI = _monster.MonsterAI;
    }
    public void ChangeState()
    {
        switch (_monsterAI)
        {
            case EMonsterAI.Chaser:
                _monsterState = EMonsterState.Move_Target;
                break;
            case EMonsterAI.Ranger:
                break;
            default:
                break;
        }
    }

    public void ActiveState(Transform target)
    {
        switch (_monsterState)
        {
            case EMonsterState.Idle:
                break;
            case EMonsterState.Move:
                break;
            case EMonsterState.Move_Target:
                Vector3 dir = (target.position - transform.position).normalized;
                _monster.Move(dir);
                break;
            case EMonsterState.Attack:
                break;
            default:
                break;
        }
    }
}
