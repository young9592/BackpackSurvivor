using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class SpawnData
{
    [SerializeField] public ESpawnFlag spawnFlag;
    [SerializeField] public float spawnTime;
    [SerializeField] public EEntityId entityId;
    [SerializeField] public int spawnCount;
}

[System.Flags]
public enum ESpawnFlag
{
    None = 0,

    Goblin_0Min = 1 << 0,
    Goblin_1Min = 1 << 1,
    Goblin_2Min = 1 << 2,
    Goblin_Archer_2Min = 1 << 3,
    Goblin_3Min = 1 << 4,
    Goblin_Archer_3Min = 1 << 5,
    Goblin_Berserker_3Min = 1 << 6,
    Goblin_4min = 1 << 7,
    Goblin_Mage_4min = 1 << 8,
    Goblin_5min = 1 << 9,
    Goblin_Archer_5Min = 1 << 10,
    Goblin_Mage_5min = 1 << 11,
    Goblin_6min = 1 << 12,
    Goblin_Warrior_6min = 1 << 13,
    Goblin_Archer_6min = 1 << 14,
    Goblin_Mage_6min = 1 << 15,
    Goblin_Berserker_6min = 1 << 16,
    Goblin_7min = 1 << 17,
    Goblin_Warrior_7min = 1 << 18,
    Goblin_Mage_7min = 1 << 19,
    Goblin_Warrior_8min = 1 << 20,
    Goblin_Archer_8min = 1 << 21,
    Goblin_Mage_8min = 1 << 22,
    Goblin_Warrior_9min = 1 << 23,
    Goblin_Mage_9min = 1 << 24,
    Goblin_Berserker_9min = 1 << 25,
    Goblin_King_10min = 1 << 26,
    Goblin_Berserker_10min = 1 << 27,
    Goblin_Warrior_10min = 1 << 28,
    Goblin_Archer_10min = 1 << 29,
    Goblin_Mage_10min = 1 << 30,
}

public class CMonsterSpawner : MonoBehaviour
{
    #region Inspector
    [Header("Spawn Data")]
    [SerializeField] private List<SpawnData> _spawnDatas;
    #endregion


    #region Field
    private ESpawnFlag _spawnedFlag;
    private CPlayer _player;
    private static CMonsterSpawner _instance;
    private bool _isReady = false;
    #endregion

    #region Property
    public static CMonsterSpawner Instance => _instance;
    public bool IsReady => _isReady;
    #endregion


    private void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
            return;
        }

        _instance = this;

        if (_spawnDatas == null || _spawnDatas.Count == 0)
        {
            CPrint.NotReady(this);
            enabled = false;
            return;
        }
    }

    private void OnDestroy()
    {
        if (_instance == this)
        {
            _instance = null;
        }
    }

    public void Initialize(CPlayer player)
    {
        _player = player;
        _isReady = true;

        CPrint.Ready(this);
    }

    public void SpawnMonsterWave(float time)
    {
        for (int i = 0; i < _spawnDatas.Count; i++)
        {
            if (time < _spawnDatas[i].spawnTime)
            {
                continue;
            }

            if ((_spawnedFlag & _spawnDatas[i].spawnFlag) != 0)
            {
                continue;
            }

            for (int j = 0; j < _spawnDatas[i].spawnCount; j++)
            {
                float randX = Random.Range(5f, 30f) * (Random.Range(0, 2) == 1 ? 1 : -1);
                float randY = Random.Range(5f, 30f) * (Random.Range(0, 2) == 1 ? 1 : -1);

                Vector3 spawnPos = _player.transform.position + new Vector3(randX, 0, randY);
                bool spawnSuccess = CMonsterFactory.Instance.SpawnMonster(_spawnDatas[i].entityId, spawnPos);

                // 재소환 시도
                if (!spawnSuccess)
                {
                    j = j - 1;
                }
            }

            _spawnedFlag |= _spawnDatas[i].spawnFlag;
        }
    }
}
