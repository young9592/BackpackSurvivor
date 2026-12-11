using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CEntityVisual : MonoBehaviour
{
    #region Inspector
    [Header("Body Root")]
    [SerializeField] private Transform _bodyRoot;

    [Header("Sprites")]
    [SerializeField] private SpriteRenderer[] _sprites;
    #endregion

    #region Field
    private Coroutine _hitEffectCoroutine;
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

        if (_hitEffectCoroutine != null)
        {
            return;
        }

        _hitEffectCoroutine = StartCoroutine(HitEffectAnimation());
    }

    private IEnumerator HitEffectAnimation()
    {
        Color[] _initColor = new Color[_sprites.Length];

        for (int i = 0; i < _sprites.Length; i++)
        {
            if (_sprites == null)
            {
                continue;
            }
            _initColor[i] = _sprites[i].color;
            _sprites[i].color = Color.red;
        }
        
        yield return new WaitForSeconds(0.2f);

        for (int i = 0; i < _sprites.Length; i++)
        {
            if (_sprites == null)
            {
                continue;
            }

            _sprites[i].color = _initColor[i];
        }



        _hitEffectCoroutine = null;
    }
}
