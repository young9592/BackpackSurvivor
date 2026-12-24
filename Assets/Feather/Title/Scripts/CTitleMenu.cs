using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

public class CTitleMenu : MonoBehaviour
{
    #region Inspector
    [Header("Button")]
    [SerializeField] private Button _startBtn;
    [SerializeField] private Button _optionBtn;
    [SerializeField] private Button _creditBtn;
    [SerializeField] private Button _exitBtn;

    [Header("Panel")]
    [SerializeField] private GameObject _optionPanel;
    // TODO : Credit 패널 추가필요

    [Header("Mouse Option")]
    [SerializeField] private Camera _camera;
    [SerializeField] private float _maxX = 2f;
    [SerializeField] private float _minX = -2f;
    [SerializeField] private float _smoothSpeed = 5f;
    #endregion

    #region Field
    private Transform _camTr;
    #endregion

    // 타이틀 메뉴
    private void Awake()
    {
        if (
            _startBtn == null ||
            _optionBtn == null ||
            _creditBtn == null ||
            _exitBtn == null ||
            _camera == null
           )
        {
            CPrint.NullMessage(this);
            enabled = false;
            return;
        }

        _startBtn.onClick.AddListener(() => GameStart());
        _optionBtn.onClick.AddListener(() => GameOption());
        _creditBtn.onClick.AddListener(() => GameCredit());
        _exitBtn.onClick.AddListener(() => GameExit());

        _camTr = _camera.transform;
    }

    private void OnDestroy()
    {
        _startBtn.onClick.RemoveAllListeners();
        _optionBtn.onClick.RemoveAllListeners();
        _creditBtn.onClick.RemoveAllListeners();
        _exitBtn.onClick.RemoveAllListeners();
    }

    private void Update()
    {
        CheckConnect();
        MouseMove();
    }

    private void CheckConnect()
    {
        if (_optionPanel != null)
        {
            return;
        }

        COptionManager.Instance.ReconnectOptionPanel(ref _optionPanel);
        _startBtn.onClick.AddListener(() => GameStart());
        _optionBtn.onClick.AddListener(() => GameOption());
        _creditBtn.onClick.AddListener(() => GameCredit());
        _exitBtn.onClick.AddListener(() => GameExit());
    }

    // 타이틀 카메라 조작
    private void MouseMove()
    {
        if (_camTr == null)
        {
            CPrint.NullMessage(this);
            enabled = false;
            return;
        }

        float desireX = Mathf.Clamp01(Input.mousePosition.x / Screen.width) * (_maxX - _minX) + _minX;

        Vector3 desirePos = new(desireX, 1, -10);

        _camTr.position = Vector3.Lerp(_camTr.position, desirePos, Time.deltaTime * _smoothSpeed);
    }

    private void GameStart()
    {
        CPrint.Log("Game Start.");
        CSceneFlowManager.Instance.LoadScene(ESceneId.Battle);
    }

    private void GameOption()
    {
        CPrint.Log("Game Option Open.");
        _optionPanel.SetActive(true);

    }

    private void GameCredit()
    {
        CPrint.Log("Game Credit Open.");

    }

    private void GameExit()
    {
        CPrint.Log("Game Exit.");
#if UNITY_EDITOR
        EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
