using System.Collections.Generic;
using UnityEngine;

public enum EEntityId
{
    Goblin,
    GoblinWarrior,
    GoblinArcher,
    GoblinShaman,
    GoblinBerserker,
    GoblinKing,
}

[System.Serializable]
public class MonsterPoolEntry
{
    [SerializeField] private EEntityId id;
    [SerializeField] private CObjectPool pool;

    public EEntityId Id => id;
    public CObjectPool Pool => pool;
}

public class CMonsterFactory : MonoBehaviour
{
    #region Inspector
    [Header("Spawn Object Pool List")]
    [SerializeField] private List<MonsterPoolEntry> _entries;
    #endregion

    #region Field
    private Dictionary<EEntityId, CObjectPool> _objectPools = new();
    private int _multiplier = 1;
    private static CMonsterFactory _instance;
    #endregion

    #region Property
    public static CMonsterFactory Instance => _instance;
    #endregion

    private void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
            return;
        }

        _instance = this;   

        if (_entries == null || _entries.Count == 0)
        {
            CPrint.NullMessage(this);
            enabled = false;
            return;
        }

        for (int i = 0; i < _entries.Count; i++)
        {
            if (_entries[i] == null || _entries[i].Pool == null)
            {
                CPrint.NullMessage(this);
                enabled = false;
                return;
            }

            if (!_objectPools.TryAdd(_entries[i].Id, _entries[i].Pool))
            {
                CPrint.Error($"[{_entries[i].Id}] 중복 등록 시도. 확인 요망");
                enabled = false;
                return;
            }
        }
    }

    private void OnDestroy()
    {
        if (_instance == this)
        {
            _instance = null;
        }
    }

    public bool SpawnMonster(EEntityId id, Vector3 spawnPos, Vector3 rot = default, float lifeTime = 0f)
    {
        if (!_objectPools.TryGetValue(id, out CObjectPool pool))
        {
            CPrint.NotFind($"{id}");
            return false; 
        }

        if (rot == default)
        {
            rot = new Vector3(90f, 0, 0);
        }

        GameObject spawnMonster = pool.SpawnObject(spawnPos, rot, lifeTime);

        if (spawnMonster == null)
        {
            return false;
        }

        if (!CMonsterManager.Instance.Register(spawnMonster))
        {
            spawnMonster.SetActive(false);
            return false;
        }

        CMonster monster = spawnMonster.GetComponent<CMonster>();
        monster.Initialize(_multiplier);
        spawnMonster.SetActive(true);

        return true;
    }

    public void SetMonsterStatus(int minutes)
    {
        _multiplier = minutes;
    }

}
