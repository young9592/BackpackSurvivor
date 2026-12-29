using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class MonsterEntry
{
    public Transform monsterTr;
    public CMonster monster;
    public CMonsterAI monsterAI;

    public MonsterEntry(Transform monsterTr, CMonster monster, CMonsterAI monsterAI)
    {
        this.monsterTr = monsterTr;
        this.monster = monster;
        this.monsterAI = monsterAI;
    }
}

public class CMonsterManager : MonoBehaviour
{
    #region Field
    private float _nextTime = 0f;
    private float _delay = 0.2f;
    private CPlayer _player;
    private Transform _playerTr;
    private List<MonsterEntry> _monsters = new();
    private HashSet<Transform> _monstersLookup = new();
    private bool _isReady = false;
    private static CMonsterManager _instance;
    #endregion

    #region Property
    public CPlayer Player => _player;
    public Transform PlayerTr => _playerTr;
    public IReadOnlyList<MonsterEntry> Monsters => _monsters;
    public int SpawnCount => _monsters.Count;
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
        _playerTr = target;
        _player = target.GetComponent<CPlayer>();

        _isReady = true;
        CPrint.Ready(this);
    }

    private void Update()
    {
        if (!_isReady)
        {
            return;
        }

        bool updateAI = Time.time >= _nextTime;

        if (updateAI)
        {
            _nextTime = Time.time + _delay;
        }

        for (int i = _monsters.Count - 1; i >= 0; i--)
        {
            {
                if (_monsters[i].monster.IsDead)
                {
                    UnRegister(i);
                    continue;
                }

                if (updateAI)
                {
                    _monsters[i].monsterAI.ChangeState();
                }

                _monsters[i].monsterAI.ActiveState();
            }
        }
    }

    public bool Register(GameObject obj)
    {
        if (obj == null)
        {
            return false;
        }

        Transform tr = obj.transform;

        // 중복 등록 방지
        if (!_monstersLookup.Add(tr))
        {
            return false;
        }

        CMonster monster = obj.GetComponent<CMonster>();
        CMonsterAI ai = obj.GetComponent<CMonsterAI>();

        if (monster == null || ai == null)
        {
            _monstersLookup.Remove(tr);
            return false;
        }

        MonsterEntry entry = new(tr, monster, ai);
        
        _monsters.Add(entry);

        ai.ReadyAI();

        return true;
    }

    public void UnRegister(int index)
    {
        MonsterEntry entry = _monsters[index];

        _monstersLookup.Remove(entry.monsterTr);
        _monsters.RemoveAt(index);
    }


}
