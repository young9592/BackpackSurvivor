using System.Collections;
using UnityEngine;
using static UnityEngine.Rendering.DebugUI;

public class CEntityVisual : MonoBehaviour
{
    #region Inspector
    [Header("Body Root")]
    [SerializeField] private Transform _bodyRoot;

    [Header("HitShader")]
    [SerializeField] private Material _material;

    [Header("Sprites")]
    [SerializeField] private SpriteRenderer[] _sprites;
    #endregion

    #region Field
    private MaterialPropertyBlock _propertyBlock;
    private static Material _hitEffect;
    private string _triggerName = "_LastHitTime";
    private int _triggerId;
    #endregion

    private void Awake()
    {
        _propertyBlock = new MaterialPropertyBlock();
        _triggerId = Shader.PropertyToID(_triggerName);

        AutoFindSprites();
        SetHitEffectMaterials();
    }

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

    private void SetHitEffectMaterials()
    {
        if (_hitEffect == null)
        {
            _hitEffect = _material;
        }

        for (int i = 0; i < _sprites.Length; i++)
        {
            if (_sprites[i] == null)
            {
                continue;
            }

            if (_sprites[i].name == "Shadow")
            {
                continue;
            }

            _sprites[i].material = _hitEffect;
        }
    }

    public void SetFlipX(bool filp)
    {
        Vector3 scale = _bodyRoot.localScale;
        float absX = Mathf.Abs(scale.x);
        scale.x = filp ? -absX : absX;
        _bodyRoot.localScale = scale;
    }

    public void HitEffect()
    {
        if (_sprites.Length == 0)
        {
            CPrint.NotReady(this);
            return;
        }

        for (int i = 0; i < _sprites.Length; i++)
        {
            if (_sprites[i] == null)
            {
                continue;
            }

            if (_sprites[i].name == "Shadow")
            {
                continue;
            }

            _sprites[i].GetPropertyBlock(_propertyBlock);
            _propertyBlock.SetFloat(_triggerId, Time.time);
            _sprites[i].SetPropertyBlock(_propertyBlock);
        }
    }
}
