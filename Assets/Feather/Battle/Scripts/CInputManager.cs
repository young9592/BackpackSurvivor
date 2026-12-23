using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class CInputManager : MonoBehaviour
{
    #region Inspector
    [Header("BackpackKey")]
    [SerializeField] private KeyCode _mainBackpackKey = KeyCode.I;
    [SerializeField] private KeyCode _subBackpackKey = KeyCode.U;

    [Header("Pause Key")]
    [SerializeField] private KeyCode _pauseKey = KeyCode.Escape;
    #endregion

    #region Field
    private bool _isReady = false;
    private bool _isMainBackpackOpen = false;
    private bool _isSubBackpackOpen = false;
    private float _moveX = 0f;
    private float _moveY = 0f;
    private static CInputManager _instance;
    #endregion

    #region Event
    public Action OnPauseMenuPressed;
    public Action<bool> OnMainBackpackPressed;
    public Action<bool> OnSubBackpackPressed;
    #endregion

    #region Property
    public float MoveX => _moveX;
    public float MoveY => _moveY;
    public bool IsReady => _isReady;
    public static CInputManager Instance => _instance;
    #endregion

    private void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
            return;
        }

        _instance = this;
    }
    private void OnDestroy()
    {
        if (_instance == this)
        {
            _instance = null;
        }
    }

    private void Update()
    {
        if (!_isReady)
        {
            return;
        }

        PressedKey();
    }
    // 게임이 준비되었을 때 호출
    public void Initialize()
    {
        _isReady = true;
        CPrint.Ready(this);
    }

    private void PressedKey()
    {
        //0. 씬 로딩중 조작 방지
        if (CSceneFlowManager.Instance != null)
        {
            if (CSceneFlowManager.Instance.IsLoading)
            {
                return;
            }
        }

        // 1. Pause Key
        if (Input.GetKeyDown(_pauseKey))
        {
            OnPauseMenuPressed?.Invoke();
        }

        // 일시정지 상태일 때
        if (Time.timeScale == 0f)
        {
            return;
        }

        // 2. Backpack Key
        if (Input.GetKeyDown(_mainBackpackKey))
        {
            _isMainBackpackOpen = !_isMainBackpackOpen;
            OnMainBackpackPressed?.Invoke(_isMainBackpackOpen);
        }
        if (Input.GetKeyDown(_subBackpackKey))
        {
            _isSubBackpackOpen = !_isSubBackpackOpen;
            OnSubBackpackPressed?.Invoke(_isSubBackpackOpen);
        }

        // 3. Movement Key
        _moveX = Input.GetAxisRaw("Horizontal");
        _moveY = Input.GetAxisRaw("Vertical");
    }
}
