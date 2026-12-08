using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class CSceneTransition : MonoBehaviour
{
    #region Inspector
    [Header("Fade")]
    [SerializeField] private CanvasGroup _fadeGroup;
    [SerializeField] private Image _fadeImage;

    [Header("Option")]
    [SerializeField] private float _defaultFadeDuration = 0.25f;
    #endregion

    #region Field
    private Material _mat;
    #endregion

    public void Initialize()
    {
        if (
            _fadeGroup == null ||
            _fadeImage == null
            )
        {
            CPrint.NullMessage(this);
            return;
        }

        _fadeGroup.blocksRaycasts = false;
        _fadeGroup.interactable = false;
        _mat = _fadeImage.material;
        _mat.SetFloat("_Prograss", 0);

        CPrint.Log("Transition Init Complete.");
    }

    public IEnumerator CoFade(float desire, float duration)
    {
        if (
            _fadeGroup == null ||
            _fadeImage == null ||
            _mat == null
            )
        {
            CPrint.NullMessage(this);
            yield break;
        }

        if (duration <= 0f)
        {
            duration = _defaultFadeDuration;
        }

        // 1. Fade Start
        float start = _mat.GetFloat("_Prograss");
        _fadeGroup.blocksRaycasts = (desire >= 0.99f);
        
        float t = 0f;

        while (t < duration)
        {
            t += Time.deltaTime;
            float lerp = Mathf.Clamp01(t / duration);
            _mat.SetFloat("_Prograss", Mathf.Lerp(start, desire, lerp));

            yield return null;
        }


        // 2. Fade End
        _mat.SetFloat("_Prograss", desire);
        _fadeGroup.blocksRaycasts = (desire >= 0.99f);
    }

}
