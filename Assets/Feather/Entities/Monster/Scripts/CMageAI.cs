using UnityEngine;

public class CMageAI : CMonsterAI
{
    #region Field
    private float[] _skillCoolTime;
    private float[] _skillDist;
    private int _useSkillIndex;
    private float _nextTime = 0f;
    private float _attackDelay = 3f;
    #endregion

    protected override void Awake()
    {
        base.Awake();

        _skillCoolTime = new float[_monster.MonsterDataSO.Skills.Count];
        _skillDist = new float[_monster.MonsterDataSO.Skills.Count];

        for (int i = 0; i < _skillDist.Length; i++)
        {
            float attackDist = _monster.MonsterDataSO.Skills[i].rangeDist * _monster.MonsterDataSO.Skills[i].rangeDist;
            _skillDist[i] = attackDist;
        }



    }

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

        if (_nextTime > Time.time)
        {
            _monsterState = EMonsterState.Idle;
            return;
        }

        _monsterState = EMonsterState.Chase;

        int randSkill = Random.Range(0, _skillDist.Length);

        if (targetDist <= _skillDist[randSkill] && _skillCoolTime[randSkill] <= Time.time)
        {
            _monsterState = EMonsterState.Attack;
            _useSkillIndex = randSkill;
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
                if (_skillCoolTime[_useSkillIndex] > Time.time)
                {
                    return;
                }

                if (_monster.Attack(_playerTr, _monster.MonsterDataSO.Skills[_useSkillIndex].animationIndex))
                {
                    if (_useSkillIndex == 0)
                    {
                        ShotMagicMissile();
                    }
                    else if (_useSkillIndex == 1)
                    {
                        TargetLightning();
                    }

                }
                break;
            default:
                break;
        }
    }

    private void ShotMagicMissile()
    {
        CSkillData skill = _monster.MonsterDataSO.Skills[0];

        _skillCoolTime[0] = Time.time + skill.rangeDelay;
        _nextTime = Time.time + _attackDelay;

        FireContext fireContext = new(EEffectOwner.Monster, transform, _monster.CurrentDamage, skill.projectileCount, skill.projectileSpeed);
        skill.fireStrategySO.Fire(fireContext);
    }

    private void TargetLightning()
    {
        CSkillData skill = _monster.MonsterDataSO.Skills[1];

        _skillCoolTime[1] = Time.time + skill.rangeDelay;
        _nextTime = Time.time + _attackDelay;

        FireContext fireContext = new(EEffectOwner.Monster, _playerTr, Mathf.CeilToInt(_monster.CurrentDamage * 0.1f), skill.projectileCount, skill.projectileSpeed);
        skill.fireStrategySO.Fire(fireContext);
    }
}
