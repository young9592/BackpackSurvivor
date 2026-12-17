using UnityEngine;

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
            default:
                return null;
        }
    }
    private static Transform FindRandom()
    {
        var monsters = MonsterManager.MonstersTr;

        if (monsters.Count == 0)
        {
            return null;
        }

        int rand = Random.Range(0, monsters.Count);

        return monsters[rand];
    }
    private static Transform Farthest(Vector3 position)
    {
        var monsters = MonsterManager.MonstersTr;
        Transform target = null;
        float farDist = float.MinValue;

        for (int i = 0; i < monsters.Count; i++)
        {
            float dist = Vector3.SqrMagnitude(position - monsters[i].position);

            if (dist > farDist)
            {
                target = monsters[i];
                farDist = dist;
            }
        }

        return target;
    }
    private static Transform Nearest(Vector3 position)
    {
        var monsters = MonsterManager.MonstersTr;
        Transform target = null;
        float nearDist = float.MaxValue;

        for (int i = 0; i < monsters.Count;i++)
        {
            float dist = Vector3.SqrMagnitude(position - monsters[i].position);

            if (dist < nearDist)
            {
                target = monsters[i];
                nearDist = dist;
            }
        }

        return target;
    }
}
