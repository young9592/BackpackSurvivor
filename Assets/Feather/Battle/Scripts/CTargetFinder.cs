using UnityEngine;
using UnityEngine.UIElements;
using static UnityEngine.GraphicsBuffer;


public enum ETargetSelection
{
    None,           // 타겟 없음
    Nearest,        // 가장 가까운 적
    Farthest,       // 가장 먼 적
    Random,         // 무작위 적
    Player,         // 플레이어
    Boss,           // 보스
    Elite,          // 엘리트
}
public class CTargetFinder : MonoBehaviour
{
    #region Field
    private static CMonsterManager MonsterManager => CMonsterManager.Instance;
    #endregion

    public static Transform FindTarget(ETargetSelection targetSelection, Vector3 position)
    {
        if (MonsterManager == null)
        {
            CPrint.NotReady("CMonsterManager");
            return null;
        }

        switch (targetSelection)
        {
            case ETargetSelection.None:
                return null;
            case ETargetSelection.Nearest:
                return Nearest(position);
            case ETargetSelection.Farthest:
                return Farthest(position);
            case ETargetSelection.Random:
                return FindRandom();
            case ETargetSelection.Player:
                return MonsterManager.PlayerTr;
            case ETargetSelection.Boss:
                return FindBoss();
            case ETargetSelection.Elite:
                return FindElite();
            default:
                return null;
        }
    }
    private static Transform FindElite()
    {
        var monsters = MonsterManager.Monsters;

        if (monsters.Count == 0)
        {
            return null;
        }

        for (int i = 0; i < monsters.Count; i++)
        {
            if (monsters[i].monster.MonsterTier == EMonsterTier.Elite)
            {
                return monsters[i].monsterTr;
            }
        }

        return null;
    }
    private static Transform FindBoss()
    {
        var monsters = MonsterManager.Monsters;

        if (monsters.Count == 0)
        {
            return null;
        }

        for (int i = 0; i < monsters.Count; i++)
        {
            if (monsters[i].monster.MonsterTier == EMonsterTier.Boss)
            {
                return monsters[i].monsterTr;
            }
        }

        return null;
    }
    private static Transform FindRandom()
    {
        var monsters = MonsterManager.Monsters;

        if (monsters.Count == 0)
        {
            return null;
        }

        int rand = Random.Range(0, monsters.Count);

        return monsters[rand].monsterTr;
    }
    private static Transform Farthest(Vector3 position)
    {
        var monsters = MonsterManager.Monsters;
        Transform target = null;
        float farDist = float.MinValue;

        for (int i = 0; i < monsters.Count; i++)
        {
            float dist = Vector3.SqrMagnitude(position - monsters[i].monsterTr.position);

            if (dist > farDist)
            {
                target = monsters[i].monsterTr;
                farDist = dist;
            }
        }

        return target;
    }
    private static Transform Nearest(Vector3 position)
    {
        var monsters = MonsterManager.Monsters;
        Transform target = null;
        float nearDist = float.MaxValue;

        for (int i = 0; i < monsters.Count; i++)
        {
            float dist = Vector3.SqrMagnitude(position - monsters[i].monsterTr.position);

            if (dist < nearDist)
            {
                target = monsters[i].monsterTr;
                nearDist = dist;
            }
        }

        return target;
    }
}
