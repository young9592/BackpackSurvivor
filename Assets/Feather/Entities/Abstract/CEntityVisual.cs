using UnityEngine;

public class CEntityVisual : MonoBehaviour
{
    #region Inspector
    [Header("Body Root")]
    [SerializeField] private Transform _bodyRoot;

    [Header("Sprites")]
    [SerializeField] private SpriteRenderer[] _sprites;
    #endregion

    [ContextMenu("Auto Find Sprites")]
    private void AutoFindSprites()
    {
        _sprites = GetComponentsInChildren<SpriteRenderer>();

        if (_sprites.Length == 0)
        {
            CPrint.NotReady(this);
            return;
        }

        CPrint.Ready(this);
    }

    public void SetFlipX(bool filp)
    {
        Vector3 scale = _bodyRoot.localScale;
        float absX = Mathf.Abs(scale.x);
        scale.x = filp ? -absX : absX;
        _bodyRoot.localScale = scale;
    }

    // TODO: 쉐이더를 통한 피격 이펙트 구현 필요

    public void HitEffect()
    {
        if (_sprites.Length == 0)
        {
            CPrint.NotReady(this);
            return;
        }


    }
}
