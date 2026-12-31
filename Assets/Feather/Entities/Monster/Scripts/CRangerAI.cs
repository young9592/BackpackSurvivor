using UnityEditor.Experimental.GraphView;
using UnityEngine;

public class CRangerAI : CMonsterAI
{
    #region Field
    private float _skillCoolTime = 0f;
    private bool _isFiring = false;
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
            return;
        }

        float targetDist = (_playerTr.position - transform.position).sqrMagnitude;

        float attackDist = _monster.MonsterDataSO.Skills[0].rangeDist * _monster.MonsterDataSO.Skills[0].rangeDist;

        if (targetDist > attackDist)
        {
            _monsterState = EMonsterState.Chase;
            return;
        }

        if (_skillCoolTime > Time.time)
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
                if (_isFiring)
                {
                    return;
                }

                if (_skillCoolTime > Time.time)
                {
                    return;
                }

                if (_monster.Attack(_playerTr, _monster.MonsterDataSO.Skills[0].animationIndex))
                {
                    ShotArrow();
                }
                break;
            default:
                break;
        }
    }

    public void ShotArrow()
    {
        CSkillData skill = _monster.MonsterDataSO.Skills[0];

        _skillCoolTime = Time.time + skill.rangeDelay;

        FireContext fireContext = new(EEffectOwner.Monster, transform, _monster.CurrentDamage, skill.projectileCount, skill.projectileSpeed);
        skill.fireStrategySO.Fire(fireContext);
    }
}
