using UnityEngine;

[CreateAssetMenu(fileName = "CMonsterDataSO_", menuName = "Data/MonsterData")]
public class CMonsterDataSO : CEntityDataSO
{
	public enum EMonsterTier
	{
		Normal,
		Elite,
		Boss,
	}

	#region Inspector
	[Header("Monster Tier")]
	[SerializeField] private EMonsterTier _monsterTier = EMonsterTier.Normal;
	#endregion

	#region Property
	public EMonsterTier MonsterTier => _monsterTier;
	#endregion
}
