using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class CSceneFlowManager : MonoBehaviour
{
    #region Inspector
    [Header("Catalog")]
    [SerializeField] private CSceneCatalog _catalog;

    [Header("Transition")]
    [SerializeField] private CSceneTransition _transition;

    [Header("Option")]
    [SerializeField] private bool _dontDestroyOnLoad = true;
    [SerializeField] private float _fadeDuration = 1.5f;
    #endregion

    #region Field
    private static CSceneFlowManager _instance;
    private int _cursorIdx = 0;
    private bool _isLoading = false;
    #endregion

    #region Property
    public bool IsLoading => _isLoading;
    public static CSceneFlowManager Instance => _instance;
    #endregion

    private void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
            return;
        }

        _instance = this;

        if (_dontDestroyOnLoad)
        {
            DontDestroyOnLoad(gameObject);
        }

        if (_catalog == null)
        {
            Destroy(gameObject);
            return;
        }



        SetSceneCursor();
    }

    private void Start()
    {
        if (_transition != null)
        {
            _transition.Initialize();
        }
    }

    private void SetSceneCursor()
    {
        IReadOnlyList<SceneEntry> entries = _catalog.Entries;

        if (entries == null || entries.Count == 0)
        {
            return;
        }

        string currentSceneName = SceneManager.GetActiveScene().name;

        for (int i = 0; i < entries.Count; i++)
        {
            if (entries[i].sceneName == currentSceneName)
            {
                _cursorIdx = i;
                CPrint.Log($"Set Cursor : [<color=#00FF00>{_cursorIdx}</color>]");
                return;
            }
        }

        _cursorIdx = 0;
        CPrint.Warn($"Cursor Sync Fail : [<color=#FFFF00>{currentSceneName}</color>]");
    }

    public void LoadScene(ESceneId id)
    {
        if (_catalog.TryGetSceneName(id, out string sceneName) == false)
        {
            CPrint.Warn($"Scene Load Fail [SceneIdEmpty]: [<color=#FFFF00>{id.ToString()}</color>]");
            return;
        }

        if (string.IsNullOrEmpty(sceneName))
        {
            CPrint.Warn($"Scene Load Fail [SceneNameEmpty]: [<color=#FFFF00>{id.ToString()}</color>]");
            return;
        }

        StartCoroutine(CoLoadSceneTransition(id, sceneName));
    }

    private IEnumerator CoLoadSceneTransition(ESceneId nextId, string sceneName)
    {
        if (_isLoading)
        {
            yield break;
        }

        _isLoading = true;

        CPrint.Log($"id = {nextId} / sceneName = {sceneName}");

        if (_transition != null)
        {
            yield return _transition.CoFade(1f, _fadeDuration);
        }

        CPrint.Log("Fade Out Completed.");

        AsyncOperation op = SceneManager.LoadSceneAsync(sceneName);

        op.allowSceneActivation = false;

        while(op.progress < 0.9f)
        {
            yield return null;
        }

        op.allowSceneActivation = true;

        yield return null;

        if (_transition != null)
        {
            yield return _transition.CoFade(0f, _fadeDuration);
        }

        CPrint.Log("Fade In Completed.");

        SetSceneCursor();

        CPrint.Log($"Scene Load Complete : [<color=#00FF00>{sceneName}</color>]");
        _isLoading = false;
    }
}
