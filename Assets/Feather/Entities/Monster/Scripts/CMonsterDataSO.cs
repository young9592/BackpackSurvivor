using System;
using System.Collections.Generic;
using JetBrains.Annotations;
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
	Mage,
	Warrior,
	Berserker,
	King,
}

[Serializable]
public class CSkillData
{
    [SerializeField] public CFireStrategySO fireStrategySO;
    [SerializeField] public int projectileCount;
    [SerializeField] public float projectileSpeed;
    [SerializeField] public float rangeDelay;
    [SerializeField] public float rangeDist;
	[SerializeField] public int animationIndex;
}

[CreateAssetMenu(fileName = "CMonsterDataSO_", menuName = "Data/MonsterData")]
public class CMonsterDataSO : CEntityDataSO
{
    #region Inspector
    [Header("Monster Tier")]
	[SerializeField] private EMonsterTier _monsterTier = EMonsterTier.Normal;

	[Header("Monster AI")]
	[SerializeField] private EMonsterAI _monsterAI = EMonsterAI.Chaser;

	[Header("SKILL List")]
	[SerializeField] private List<CSkillData> _skills;


	#endregion

	#region Property
	public EMonsterTier MonsterTier => _monsterTier;
	public EMonsterAI MonsterAI => _monsterAI;
	public IReadOnlyList<CSkillData> Skills => _skills; 
	#endregion
}
