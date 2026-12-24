using System.Collections.Generic;
using UnityEngine;

public class CObjectPool : MonoBehaviour
{
    #region Inspector
    [Header("Prefab")]
    [SerializeField] private GameObject _prefab;

    [Header("Pool Root")]
    [SerializeField] private Transform _poolRoot;

    [Header("Spawn Root")]
    [SerializeField] private Transform _spawnRoot;

    [Header("LifeTime")]
    [Min(0.1f)]
    [SerializeField] private float _lifeTime = 5.0f;
    [SerializeField] private bool _useLifeTime = false;

    [Header("Pool Setting")]
    [SerializeField] private int _initialPoolSize = 30;
    [SerializeField] private Vector3 _offset;
    #endregion

    #region Field
    private readonly List<GameObject> _aliveObjects = new List<GameObject>();
    private readonly Dictionary<GameObject, float> _lifeMap = new Dictionary<GameObject, float>();
    private readonly Queue<GameObject> _pool = new Queue<GameObject>();
    private readonly HashSet<GameObject> _alreadyPooled = new HashSet<GameObject>();
    #endregion

    private void Awake()
    {
        if (_prefab == null)
        {
            CPrint.NullMessage(this);
            enabled = false;
            return;
        }

        CreatePoolRoot();
        CreateSpawnRoot();
        PrewarmPool();
    }

    private void Update()
    {
        UpdateAliveObject();
    }

    private void CreatePoolRoot()
    {
        if (_poolRoot != null)
        {
            CPrint.Ready(_poolRoot);
            return;
        }

        GameObject root = new GameObject("ObjectPool_Root");
        _poolRoot = root.transform;
        CPrint.Ready(_poolRoot);
    }

    private void CreateSpawnRoot()
    {
        if (_spawnRoot != null)
        {
            CPrint.Ready(_spawnRoot);
            return;
        }

        GameObject root = new GameObject("Spawn_Root");
        _spawnRoot = root.transform;
        CPrint.Ready(_spawnRoot);
    }

    private void PrewarmPool()
    {
        for (int i = 0; i < _initialPoolSize; i++)
        {
            GameObject spawnObject = Instantiate(_prefab, _poolRoot);
            spawnObject.SetActive(false);
            _pool.Enqueue(spawnObject);
            _alreadyPooled.Add(spawnObject);
        }

        CPrint.Ready($"Objects: {_pool.Count}");
    }

    private void ReturnToPool(GameObject target)
    {
        if (target == null)
        {
            return;
        }

        // 중복 처리된 개체
        if (!_alreadyPooled.Add(target))
        {
            CPrint.Warn($"[{target}]: 중복 반환된 개체.");
            return;
        }

        target.SetActive(false);
        target.transform.SetParent(_poolRoot);

        _pool.Enqueue(target);
    }

    public void ReturnAll()
    {
        for (int i = 0; i < _aliveObjects.Count; i++)
        {
            GameObject spawnObject = _aliveObjects[i];

            if (spawnObject == null)
            {
                continue;
            }

            ReturnToPool(spawnObject);
        }

        _aliveObjects.Clear();
        _lifeMap.Clear();

        CPrint.Log($"전체 오브젝트 반환 : [{_pool.Count}]");
    }

    // 생명주기를 가지고 있는 오브젝트 업데이트
    private void UpdateAliveObject()
    {
        for (int i = _aliveObjects.Count - 1; i >= 0; i--)
        {
            GameObject spawnObject = _aliveObjects[i];

            // Spawn Object 가 null인 경우 [ 외부 파괴 ]
            if (spawnObject == null)
            {
                _lifeMap.Remove(spawnObject);
                _aliveObjects.RemoveAt(i);
                continue;
            }
            // 외부에서 SetActive가 false로 변경되었을 경우 회수
            if (!spawnObject.activeSelf)
            {
                ReturnToPool(spawnObject);
                _aliveObjects.RemoveAt(i);
                RemoveLifeIfExists(spawnObject);

                continue;
            }

            // 생명주기를 사용 안한다면
            if (!_useLifeTime)
            {
                continue;
            }

            // 딕셔너리에 누락된 상태
            if (!_lifeMap.ContainsKey(spawnObject))
            {
                ReturnToPool(spawnObject);
                _aliveObjects.RemoveAt(i);
                continue;
            }

            _lifeMap[spawnObject] -= Time.deltaTime;

            if (_lifeMap[spawnObject] <= 0f)
            {
                ReturnToPool(spawnObject);
                _aliveObjects.RemoveAt(i);
                _lifeMap.Remove(spawnObject);
            }
        }
    }
    private void RemoveLifeIfExists(GameObject target)
    {
        if (!_useLifeTime)
        {
            return;
        }

        if (target == null)
        {
            return;
        }

        if (_lifeMap.ContainsKey(target))
        {
            _lifeMap.Remove(target);
        }
    }

    private GameObject GetSpawnObjectFromPool()
    {
        while (_pool.Count > 0)
        {
            GameObject spawnObject = _pool.Dequeue();
            _alreadyPooled.Remove(spawnObject);

            // 외부에서 파괴된 상태면..
            if (spawnObject == null)
            {
                continue;
            }

            return spawnObject;
        }

        GameObject extra = Instantiate(_prefab.gameObject, _poolRoot);
        extra.SetActive(false);

        return extra;
    }

    public GameObject SpawnObject(Vector3 spawnPos, Vector3 rot = default, float lifeTime = 0f)
    {
        GameObject spawnObject = GetSpawnObjectFromPool();

        if (_aliveObjects.Contains(spawnObject))
        {
            CPrint.Warn($"[{spawnObject.name}]: 중복 스폰 감지");
            return null;
        }

        spawnObject.transform.position = spawnPos + _offset;

        if (rot != default)
        {
            spawnObject.transform.rotation = Quaternion.Euler(rot.x, rot.y, rot.z);
        }

        spawnObject.transform.SetParent(_spawnRoot);

        _aliveObjects.Add(spawnObject);

        if (_useLifeTime)
        {
            _lifeMap[spawnObject] = lifeTime <= 0f ? _lifeTime : lifeTime;
        }
        return spawnObject;
    }

    public GameObject SpawnTargetObject(Transform spawnOwner, float lifeTime = 0f)
    {
        GameObject spawnObject = GetSpawnObjectFromPool();

        if (_aliveObjects.Contains(spawnObject))
        {
            CPrint.Warn($"[{spawnObject.name}]: 중복 스폰 감지");
            return null;
        }

        spawnObject.transform.SetParent(spawnOwner);

        _aliveObjects.Add(spawnObject);

        if (_useLifeTime)
        {
            _lifeMap[spawnObject] = lifeTime <= 0f ? _lifeTime : lifeTime;
        }
        return spawnObject;
    }
    public GameObject SpawnUIObject(Vector3 spawnPos, float lifeTime = 0f)
    {
        GameObject spawnObject = GetSpawnObjectFromPool();

        if (_aliveObjects.Contains(spawnObject))
        {
            CPrint.Warn($"[{spawnObject.name}]: 중복 스폰 감지");
            return null;
        }

        _aliveObjects.Add(spawnObject);

        if (_useLifeTime)
        {
            _lifeMap[spawnObject] = lifeTime <= 0f ? _lifeTime : lifeTime;
        }

        spawnObject.transform.SetParent(_spawnRoot);

        /*
        Vector3 screenPos = Camera.main.WorldToScreenPoint(spawnPos);

        RectTransformUtility.ScreenPointToLocalPointInRectangle(drawCanvas.GetComponent<RectTransform>(), screenPos, drawCanvas.worldCamera, out Vector2 localPoint);

        RectTransform rectTr =  spawnObject.GetComponent<RectTransform>();
        
        rectTr.localPosition = localPoint;
        */

        spawnObject.transform.position = spawnPos + _offset;

        return spawnObject;
    }
}
