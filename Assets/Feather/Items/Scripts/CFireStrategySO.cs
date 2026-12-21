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


