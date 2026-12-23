using TMPro;
using UnityEngine;

public class CDamageAnimation : MonoBehaviour
{
    #region Inspector
    [Header("TextMesh")]
    [SerializeField] private TextMeshPro _textMeshPro;

	[Header("Animation Inspector")]
	[SerializeField] private AnimationCurve _scaleCurve;
	[SerializeField] private AnimationCurve _alphaCurve;
	[SerializeField] private AnimationCurve _moveCurve;

	[Header("LifeTime")]
	[SerializeField] private float _lifeTime = 0.6f;
    #endregion

    #region Field
	private float _elapsedTime = 0f;
    private Vector3 _startPos;
    #endregion

    private void OnEnable()
    {
		_elapsedTime = 0f;
        _startPos = transform.position;

        UpdateText();
    }

    private void Update()
    {
		UpdateText(Time.deltaTime);
    }

    // 텍스트 애니메이션
	private void UpdateText(float dt = 0f)
	{
		_elapsedTime += dt;

        float t = Mathf.Clamp01(_elapsedTime / _lifeTime);
        float scale = _scaleCurve.Evaluate(t);
        float alpha = _alphaCurve.Evaluate(t);
        float move = _moveCurve.Evaluate(t);

        // 1. 크기 설정
        transform.localScale = Vector3.one * scale;

        // 2. 위치 설정
        transform.localPosition = _startPos + Vector3.forward * move;

        // 3. 투명도 설정
        Color color = _textMeshPro.color;
        color.a = Mathf.Clamp01(alpha);

        _textMeshPro.color = color;


    }
}
