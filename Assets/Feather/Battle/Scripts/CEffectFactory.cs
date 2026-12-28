using System.Collections.Generic;
using UnityEngine;

public enum EEffectId
{
    None,
    Projectile_Magic,
    Projectile_Magic_Hit,
    Projectile_Fire,
    Projectile_Fire_Hit,
    Projectile_Ice,
    Projectile_Ice_Hit,
    Projectile_Light,
    Projectile_Light_Hit,
    Slash_Normal,
    Throw_Poison,
    Fog_Poison,
    Regeneration_Health,
}

[System.Serializable]
public class EffectPoolEntry
{
    [SerializeField] private EEffectId id;
    [SerializeField] private CObjectPool pool;

    public EEffectId Id => id;
    public CObjectPool Pool => pool;
}

public class CEffectFactory : MonoBehaviour
{
    #region Inspector
    [Header("Effect Object Pool List")]
    [SerializeField] private List<EffectPoolEntry> _entries;
    #endregion

    #region Field
    private Dictionary<EEffectId, CObjectPool> _objectPools = new();
    private static CEffectFactory _instance;
    #endregion

    #region Property
    public static CEffectFactory Instance => _instance;
    #endregion

    private void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
            return;
        }

        _instance = this;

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

    public void CreateEffect(EEffectId id, FireContext fireContext, Transform targetTr, EffectContext effectContext, Vector3 offsetPos = default, float offsetAngle = 0f, Vector3 rot = default, float lifeTime = 0f)
    {
        if (!_objectPools.TryGetValue(id, out CObjectPool pool))
        {
            CPrint.NotFind($"{id}");
            return;
        }

        GameObject spawnEffect = pool.SpawnObject(fireContext.ownerTr.position + offsetPos, rot, lifeTime);

        if (spawnEffect == null)
        {
            return;
        }


        if (spawnEffect.TryGetComponent(out CEffect effect))
        {
            effect.Initialize(fireContext, targetTr, effectContext, offsetPos, offsetAngle);
        }



        foreach (var trail in spawnEffect.GetComponentsInChildren<TrailRenderer>(true))
        {
            trail.Clear();
            trail.emitting = true;
        }

        spawnEffect.SetActive(true);
    }

    public void CreateInstanceEffect(EEffectId id, Vector3 spawnPos, Transform parent = null)
    {
        if (!_objectPools.TryGetValue(id, out CObjectPool pool))
        {
            CPrint.NotFind($"{id}");
            return;
        }

        GameObject spawnEffect = (parent == null ?  pool.SpawnObject(spawnPos, default) : pool.SpawnTargetObject(parent));

        if (spawnEffect == null)
        {
            return;
        }

        spawnEffect.SetActive(true);
    }

    /*
    public void CreateBuffEffect(EEffectId id, FireContext fireContext, ETargetSelection selection, EffectContext effectContext, Vector3 pos, Vector3 rot = default, float lifeTime = 0f)
    {
        if (!_objectPools.TryGetValue(id, out CObjectPool pool))
        {
            CPrint.NotFind($"{id}");
            return;
        }

        GameObject spawnEffect = pool.SpawnTargetObject(fireContext.ownerTr, lifeTime);

        if (spawnEffect == null)
        {
            return;
        }

        if (spawnEffect.TryGetComponent(out CEffect effect))
        {
            effect.Initialize(fireContext, selection, effectContext);
        }

        spawnEffect.SetActive(true);
    }
    */
}
