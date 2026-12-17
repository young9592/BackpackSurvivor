using System.Collections;
using System.Collections.Generic;
using UnityEngine;

//TODO: ECS작성시 고려
public class CMonsterManager : MonoBehaviour
{
    #region Field
    private Transform _target;
    private List<CMonster> _monsters = new();
    private List<Transform> _monstersTr = new();
    private List<CMonsterAI> _monstersAI = new();
    private bool _isReady = false;
    private static CMonsterManager _instance;
    #endregion

    #region Property
    public IReadOnlyList<CMonster> Monsters => _monsters;
    public IReadOnlyList<Transform> MonstersTr => _monstersTr;
    public IReadOnlyList<CMonsterAI> MonstersAI => _monstersAI;
    public bool IsReady => _isReady;
    public static CMonsterManager Instance => _instance;
    #endregion

    private void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
            return;
        }

        _instance = this;
    }

    private void OnDestroy()
    {
        if (_instance == this)
        {
            _instance = null;
        }
    }

    public void Initialize(Transform target)
    {
        _target = target;
        _isReady = true;
        CPrint.Ready(this);
    }

    private void Update()
    {
        if (!_isReady)
        {
            return;
        }

        for (int i = _monsters.Count - 1; i >= 0; i--)
        {
            if (_monsters[i].IsDead)
            {
                UnRegister(i);
                continue;
            }

            _monstersAI[i].ChangeState();
            _monstersAI[i].ActiveState(_target);
        }
    }


    public bool Register(GameObject monster)
    {
        // 중복 방지 및 반환처리 안된 개체 체크
        if (_monstersTr.Contains(monster.transform))
        {
            return false;
        }

        _monstersTr.Add(monster.transform);
        _monsters.Add(monster.GetComponent<CMonster>());
        _monstersAI.Add(monster.GetComponent<CMonsterAI>());

        return true;
    }

    public void UnRegister(int index)
    {
        _monsters.RemoveAt(index);
        _monstersTr.RemoveAt(index);
        _monstersAI.RemoveAt(index);
    }


}
