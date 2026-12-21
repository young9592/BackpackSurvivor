using UnityEngine;

public enum EMonsterTier
{
    Normal,
    Elite,
    Boss,
}

public enum EMonsterAI
{
    Chaser,
    Ranger,
}

[CreateAssetMenu(fileName = "CMonsterDataSO_", menuName = "Data/MonsterData")]
public class CMonsterDataSO : CEntityDataSO
{
    #region Inspector
    [Header("Monster Tier")]
	[SerializeField] private EMonsterTier _monsterTier = EMonsterTier.Normal;

	[Header("Monster AI")]
	[SerializeField] private EMonsterAI _monsterAI = EMonsterAI.Chaser;

	[Header("Range Effect")]
	[SerializeField] private EEffectId _projectileId;
	[SerializeField] private int _projectileCount;
	[SerializeField] private float _projectileSpeed;
	[SerializeField] private ETargetSelection _targetSelection;
	[SerializeField] private EProjectileMovement _projectileMovement;
	[SerializeField] private EProjectileCollision _projectileCollision;
	[SerializeField] private float _rangeDelay = 3f;
	[SerializeField] private float _rangeDist = 5f;
	#endregion

	#region Property
	public EMonsterTier MonsterTier => _monsterTier;
	public EMonsterAI MonsterAI => _monsterAI;
	public EEffectId ProjectileId => _projectileId;
	public int ProjectileCount => _projectileCount;
	public float ProjectileSpeed => _projectileSpeed;
	public ETargetSelection TargetSelection => _targetSelection;
	public EProjectileMovement ProjectileMovement => _projectileMovement;
	public EProjectileCollision ProjectileCollision => _projectileCollision;
	public float RangeDelay => _rangeDelay;
	public float RangeDist => _rangeDist;
	#endregion
}
