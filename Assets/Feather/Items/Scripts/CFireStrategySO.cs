using Cysharp.Threading.Tasks;
using UnityEngine;

[CreateAssetMenu(fileName = "CFireStratagySO_", menuName = "Data/FireStratagy")]
public abstract class CFireStrategySO : ScriptableObject
{
    public abstract UniTask Fire(FireContext fireContext);
}

public struct FireContext
{
    public Transform ownerTr;
    public int damage;
    public float projectileSpeed;
    public int projectileCount;

    public FireContext(Transform ownerTr, int damage, int projectileCount, float projectileSpeed)
    {
        this.ownerTr = ownerTr;
        this.damage = damage;
        this.projectileSpeed = projectileSpeed;
        this.projectileCount = projectileCount;
    }
}

public enum ETargetSelection
{
    None,           // 타겟 없음
    Nearest,        // 가장 가까운 적
    Farthest,       // 가장 먼 적
    Random,         // 무작위 적
}
