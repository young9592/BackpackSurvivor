using System.Collections.Generic;
using UnityEngine;

public class CTitleCloud : MonoBehaviour
{
    #region Inspector
    [Header("Cloud Option")]
    [SerializeField] private List<GameObject> _clouds;
    [SerializeField] private List<Sprite> _cloudSprites;
    [SerializeField] private float _maxSpeed = 3f;
    [SerializeField] private float _minSpeed = 1f;
    [SerializeField] private Vector2 _maxPos = new(15, 6);
    [SerializeField] private Vector2 _minPos = new(-15, 3);
    #endregion

    #region Field
    private List<SpriteRenderer> _cloudsSpriteRenderer = new List<SpriteRenderer>();
    private List<Transform> _cloudsTr = new List<Transform>();
    private List<float> _cloudSpeeds = new List<float>();
    #endregion

    private void Awake()
    {
        if (
            _clouds == null ||
            _clouds.Count == 0 ||
            _cloudSprites == null ||
            _clouds.Count == 0
           )
        {
            CPrint.NullMessage(gameObject);
            enabled = false;
            return;
        }

        for (int i = 0; i < _clouds.Count; i++)
        {
            _cloudsSpriteRenderer.Add(_clouds[i].GetComponent<SpriteRenderer>());
            _cloudsTr.Add(_clouds[i].GetComponent<Transform>());
            _cloudSpeeds.Add(Random.Range(_minSpeed, _maxSpeed));
        }
    }

    private void Update()
    {
        MoveCloud();           
    }

    private void MoveCloud()
    {
        for (int i = 0; i < _clouds.Count; i++)
        {
            _cloudsTr[i].position += new Vector3(_cloudSpeeds[i] * Time.deltaTime, 0, 0);

            // Cloud Reset
            if (_cloudsTr[i].position.x >= _maxPos.x)
            {
                ResetCloud(i);
            }
        }
    }

    private void ResetCloud(int index)
    {
        // 1. 구름 스프라이트 설정
        _cloudsSpriteRenderer[index].sprite = _cloudSprites[Random.Range(0, _cloudSprites.Count)];
        // 2. 구름 순서 설정
        _cloudsSpriteRenderer[index].sortingOrder = Random.Range(0, -5);
        // 3. 구름 시작위치 설정
        _cloudsTr[index].position = new Vector3(_minPos.x, Random.Range(_minPos.y, _maxPos.y), 0);
        // 4. 구름 속도 설정
        _cloudSpeeds[index] = Random.Range(_minSpeed, _maxSpeed);
    }
}
