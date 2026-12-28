using Cysharp.Threading.Tasks;
using UnityEngine;

public enum EEffectOwner
{
    Player,
    Monster,
}

[CreateAssetMenu(fileName = "CFireStratagySO_", menuName = "Data/FireStratagy")]
public abstract class CFireStrategySO : ScriptableObject
{
    public abstract UniTask<bool> Fire(FireContext fireContext);
}

public struct FireContext
{
    public EEffectOwner owner;
    public Transform ownerTr;
    public int damage;
    public float projectileSpeed;
    public int projectileCount;

    public FireContext(EEffectOwner effectOwner, Transform ownerTr, int damage, int projectileCount, float projectileSpeed)
    {
        this.owner = effectOwner;
        this.ownerTr = ownerTr;
        this.damage = damage;
        this.projectileSpeed = projectileSpeed;
        this.projectileCount = projectileCount;
    }
}


