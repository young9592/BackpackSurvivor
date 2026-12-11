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
    public EEntityId id;
    public CObjectPool pool;
}

public class CMonsterFactory : MonoBehaviour
{
    #region Inspector
    [Header("Spawn Object Pool List")]
    [SerializeField] private List<MonsterPoolEntry> _linkedObjectPool;
    #endregion

    #region Field
    private Dictionary<EEntityId, CObjectPool> _objectPools = new Dictionary<EEntityId, CObjectPool>();
    private int _currentRound = 1;
    #endregion

    private void Awake()
    {
        if (_linkedObjectPool == null || _linkedObjectPool.Count == 0)
        {
            CPrint.NullMessage(this);
            enabled = false;
            return;
        }

        for (int i = 0; i < _linkedObjectPool.Count; i++)
        {
            if (_linkedObjectPool[i] == null || _linkedObjectPool[i].pool == null)
            {
                CPrint.NullMessage(this);
                enabled = false;
                return;
            }

            if (!_objectPools.TryAdd(_linkedObjectPool[i].id, _linkedObjectPool[i].pool))
            {
                CPrint.Error($"[{_linkedObjectPool[i].id}] 중복 등록 시도. 확인 요망");
                enabled = false;
                return;
            }
        }
    }

    public void SpawnMonster(EEntityId id, Vector3 spawnPos, Vector3 rot = default, float lifeTime = 0f)
    {
        if (!_objectPools.TryGetValue(id, out CObjectPool pool))
        {
            CPrint.NotFind($"{id}");
            return;
        }

        if (rot == default)
        {
            rot = new Vector3(90f, 0, 0);
        }

        GameObject spawnMonster = pool.SpawnObject(spawnPos, rot, lifeTime);

        if (spawnMonster == null)
        {
            return;
        }

        CMonster monster = spawnMonster.GetComponent<CMonster>();
        //TODO: 라운드별 데이터 전달
        monster.Initialize(_currentRound);
        spawnMonster.SetActive(true);
    }

    public void SetRound(int currentRound)
    {
        _currentRound = currentRound;
    }

}
