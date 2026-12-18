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

	[Header("Range")]
	[SerializeField] private float _rangeDist = 5f;
	#endregion

	#region Property
	public EMonsterTier MonsterTier => _monsterTier;
	public EMonsterAI MonsterAI => _monsterAI;
	public float RangeDist => _rangeDist;
	#endregion
}
