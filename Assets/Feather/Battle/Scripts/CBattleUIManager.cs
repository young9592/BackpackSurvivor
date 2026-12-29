using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CBattleUIManager : MonoBehaviour
{
    #region Inspector
    [Header("Subscribe")]
    [SerializeField] private CInputManager _inputManager;

    [Header("UI Camera")]
    [SerializeField] private Camera _uiCamera;

    [Header("Pause Menu")]
    [SerializeField] private GameObject _pauseMenu;
    [SerializeField] private Button _resumeButton;
    [SerializeField] private Button _optionButton;
    [SerializeField] private Button _quitButton;

    [Header("Exit Popup")]
    [SerializeField] private GameObject _exitPopup;
    [SerializeField] private Button _exitYesButton;
    [SerializeField] private Button _exitNoButton;

    [Header("Character Select Menu")]
    [SerializeField] private GameObject _selectMenu;
    [SerializeField] private CCharacterSelectInfomation _charSlot01;
    [SerializeField] private CCharacterSelectInfomation _charSlot02;
    [SerializeField] private CCharacterSelectInfomation _charSlot03;

    [Header("Character Tooltip")]
    [SerializeField] private GameObject _charTooltipPanel;
    [SerializeField] private TextMeshProUGUI _charTooltipText;

    [Header("GameOver Popup")]
    [SerializeField] private GameObject _gameoverPanel;
    [SerializeField] private Button _gotoMainMenuButton;

    [Header("Item Destroy Popup")]
    [SerializeField] private GameObject _itemDestroyPanel;
    [SerializeField] private Button _destroyYesButton;
    [SerializeField] private Button _destroyNoButton;

    [Header("MainBackpack")]
    [SerializeField] private GameObject _mainBackpack;
    [SerializeField] private float _desireInX = 415f;
    [SerializeField] private float _desireOutX = 0f;

    [Header("SubBackpack")]
    [SerializeField] private GameObject _subBackpack;

    [Header("Enemy Health UI")]
    [SerializeField] private GameObject _enemyHealthPanel;
    [SerializeField] private Image _enemyHealthFill;
    [SerializeField] private Image _enemyHealthLost;
    [SerializeField] private Image _enemyHealthRecover;
    [SerializeField] private Image _enemyRank;
    [SerializeField] private List<Sprite> _enemyRankSprites;

    [Header("Player Health UI")]
    [SerializeField] private GameObject _playerHealthPanel;
    [SerializeField] private Image _playerHealthFill;

    [Header("Time Panel")]
    [SerializeField] private GameObject _timePanel;
    [SerializeField] private TextMeshProUGUI _timeText;
    #endregion

    #region Field
    private CMonster _currentHitMonster;
    private float _nextTime = 0f;
    private float _healthDelay = 5f;
    private int _prevHealth = 0;
    private float _nextFill = 0;
    private Coroutine _healthFadeCoroutine;
    private Coroutine _healthAnimationCoroutine;
    private float _time;

    private RectTransform _toolTipRectTr;

    private RectTransform _mainBackpackRectTr;
    private RectTransform _subBackpackTr;

    private CancellationTokenSource _mainCts;
    private CancellationTokenSource _subCts;

    private CItemUI _targetDestroyItem = null;

    private bool _isReady = false;

    private static CBattleUIManager _instance;
    #endregion

    #region Property
    public bool IsReady => _isReady;
    public bool GetDestroyPopupState => _itemDestroyPanel.activeSelf;
    public static CBattleUIManager Instance => _instance;
    #endregion

    #region Event
    public event Action<string> OnSelectData;
    #endregion

    private void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
            return;
        }

        _instance = this;

        if (
            _inputManager == null ||
            _uiCamera == null ||
            _pauseMenu == null ||
            _resumeButton == null ||
            _optionButton == null ||
            _quitButton == null ||
            _exitPopup == null ||
            _exitYesButton == null ||
            _exitNoButton == null ||
            _selectMenu == null ||
            _charSlot01 == null ||
            _charSlot02 == null ||
            _charSlot03 == null ||
            _charTooltipPanel == null ||
            _charTooltipText == null ||
            _gameoverPanel == null ||
            _itemDestroyPanel == null ||
            _destroyYesButton == null ||
            _destroyNoButton == null ||
            _gotoMainMenuButton == null ||
            _mainBackpack == null ||
            _subBackpack == null ||
            _enemyHealthPanel == null ||
            _enemyHealthFill == null ||
            _enemyHealthLost == null ||
            _enemyHealthRecover == null ||
            _enemyRank == null ||
            _enemyRankSprites == null ||
            _enemyRankSprites.Count != 2 ||
            _playerHealthPanel == null ||
            _playerHealthFill == null ||
            _timePanel == null ||
            _timeText == null
            )
        {
            CPrint.NullMessage(this);
            enabled = false;
            return;
        }

        _inputManager.OnPauseMenuPressed += TogglePauseMenu;
        _inputManager.OnMainBackpackPressed += ToggleMainBackpack;
        _inputManager.OnSubBackpackPressed += ToggleSubBackpack;

        _mainBackpackRectTr = _mainBackpack.GetComponent<RectTransform>();
        _subBackpackTr = _subBackpack.GetComponent<RectTransform>();

        _resumeButton.onClick.AddListener(OnResumeButton);
        _optionButton.onClick.AddListener(OnOptionButton);
        _quitButton.onClick.AddListener(OnQuitButton);

        _exitYesButton.onClick.AddListener(OnGameExitYesButton);
        _exitNoButton.onClick.AddListener(OnGameExitNoButton);

        _destroyYesButton.onClick.AddListener(OnItemDestroy);
        _destroyNoButton.onClick.AddListener(() => ToggleItemDestroyPanel(false));


        _toolTipRectTr = _charTooltipPanel.GetComponent<RectTransform>();

        _gotoMainMenuButton.onClick.AddListener(OnGameExitYesButton);

        _pauseMenu.SetActive(false);
        _exitPopup.SetActive(false);
        _enemyHealthPanel.SetActive(false);
        _playerHealthPanel.SetActive(false);
        _mainBackpack.SetActive(false);
        _subBackpack.SetActive(false);
        _gameoverPanel.SetActive(false);
        _itemDestroyPanel.SetActive(false);
        _timePanel.SetActive(false);
    }

    private void OnDestroy()
    {
        _inputManager.OnPauseMenuPressed -= TogglePauseMenu;
        _inputManager.OnMainBackpackPressed -= ToggleMainBackpack;
        _inputManager.OnSubBackpackPressed -= ToggleSubBackpack;

        _resumeButton.onClick.RemoveAllListeners();
        _optionButton.onClick.RemoveAllListeners();
        _quitButton.onClick.RemoveAllListeners();

        _exitYesButton.onClick.RemoveAllListeners();
        _exitNoButton.onClick.RemoveAllListeners();

        _destroyYesButton.onClick.RemoveAllListeners();
        _destroyNoButton.onClick.RemoveAllListeners();

        _charSlot01.OnCharacterSelect -= OnSelectedCharacterData;
        _charSlot02.OnCharacterSelect -= OnSelectedCharacterData;
        _charSlot03.OnCharacterSelect -= OnSelectedCharacterData;

        _charSlot01.OnHoverEnter -= HoverEnterCharacterSlot;
        _charSlot02.OnHoverEnter -= HoverEnterCharacterSlot;
        _charSlot03.OnHoverEnter -= HoverEnterCharacterSlot;

        _charSlot01.OnHoverExit -= HoverExitCharacterSlot;
        _charSlot02.OnHoverExit -= HoverExitCharacterSlot;
        _charSlot03.OnHoverExit -= HoverExitCharacterSlot;

        _charSlot01.OnHoverMove -= HoverMoveCharacterSlot;
        _charSlot02.OnHoverMove -= HoverMoveCharacterSlot;
        _charSlot03.OnHoverMove -= HoverMoveCharacterSlot;

        if (_instance == this)
        {
            _instance = null;
        }
    }

    public void Update()
    {

        if (!_enemyHealthPanel.activeSelf)
        {
            return;
        }

        if (_nextTime > Time.time)
        {
            return;
        }

        if (_healthFadeCoroutine != null)
        {
            return;
        }

        _healthFadeCoroutine = StartCoroutine(CoFadeEnemyHealthPanel(0));
    }

    public void Initialize(CPlayer player)
    {
        _playerHealthFill.fillAmount = Mathf.Clamp01(player.CurrentHealth / player.MaxHealth);
        _playerHealthPanel.SetActive(true);
        _mainBackpack.SetActive(true);
        _subBackpack.SetActive(true);

        _isReady = true;
        CPrint.Ready(this);
    }

    public void ShowTimer()
    {
        _timePanel.SetActive(true);
    }
    public void UpdateTime(int minutes, int seconds)
    {
        if (!_timePanel.activeSelf)
        {
            return;
        }

        _timeText.text = $"{minutes:D2}:{seconds:D2}";
        
    }
    public void ChangePlayerHealth(CPlayer player)
    {
        _playerHealthFill.fillAmount = Mathf.Clamp01((float)player.CurrentHealth / (float)player.MaxHealth);
    }
    public void ChangeEnemyHealth(CMonster monster)
    {
        // 일반 몬스터 제외
        if (monster.MonsterTier == EMonsterTier.Normal)
        {
            return;
        }

        _nextTime = Time.time + _healthDelay;

        if (!_enemyHealthPanel.activeSelf && _healthFadeCoroutine == null)
        {
            _healthFadeCoroutine = StartCoroutine(CoFadeEnemyHealthPanel(1));
        }


        switch (monster.MonsterTier)
        {
            case EMonsterTier.Elite:
                _enemyRank.sprite = _enemyRankSprites[0];
                break;
            case EMonsterTier.Boss:
                _enemyRank.sprite = _enemyRankSprites[1];
                break;
        }

        if (_currentHitMonster == monster)
        {
            // 체력변환 애니메이션
            if (_healthAnimationCoroutine != null)
            {
                _nextFill = Mathf.Clamp01((float)monster.CurrentHealth / (float)monster.MaxHealth);
                return;
            }

            _healthAnimationCoroutine = StartCoroutine(CoHealthAnimation(monster.CurrentHealth));

        }
        else
        {
            _prevHealth = monster.CurrentHealth;
            _enemyHealthFill.fillAmount = Mathf.Clamp01((float)monster.CurrentHealth / (float)monster.MaxHealth);
            _enemyHealthLost.gameObject.SetActive(false);
            _enemyHealthRecover.gameObject.SetActive(false);

            if (_healthAnimationCoroutine != null)
            {
                StopCoroutine(_healthAnimationCoroutine);
                _healthAnimationCoroutine = null;
            }

            _currentHitMonster = monster;
        }


    }

    private IEnumerator CoHealthAnimation(int nextHealth)
    {

        float delay = 2f;
        float nextTime = Time.time + delay;
        float prevFill = Mathf.Clamp01((float)_prevHealth / (float)_currentHitMonster.MaxHealth);
        _nextFill = Mathf.Clamp01((float)nextHealth / (float)_currentHitMonster.MaxHealth);

        if (nextHealth < _prevHealth)
        {
            _enemyHealthLost.gameObject.SetActive(true);
            _enemyHealthRecover.gameObject.SetActive(false);

            while (nextTime > Time.time)
            {
                float t = 1f - Mathf.Clamp01((nextTime - Time.time) / delay);

                _enemyHealthLost.fillAmount = Mathf.Lerp(prevFill, _nextFill, t);
                _enemyHealthFill.fillAmount = _nextFill;

                yield return null;
            }

            _enemyHealthLost.fillAmount = _nextFill;
        }
        else if(nextHealth > _prevHealth)
        {
            _enemyHealthLost.gameObject.SetActive(false);
            _enemyHealthRecover.gameObject.SetActive(true);

            while (nextTime > Time.time)
            {
                float t = 1f - Mathf.Clamp01((nextTime - Time.time) / delay);

                _enemyHealthFill.fillAmount = Mathf.Lerp(prevFill, _nextFill, t);
                _enemyHealthRecover.fillAmount = _nextFill;

                yield return null;
            }

            _enemyHealthFill.fillAmount = _nextFill;
        }

        _prevHealth = _currentHitMonster.CurrentHealth;
        _healthAnimationCoroutine = null;
    }

    private IEnumerator CoFadeEnemyHealthPanel(float desireAlpha)
    {
        if (_healthFadeCoroutine != null)
        {
            yield break;
        }
        
        CanvasGroup canvasGroup = _enemyHealthPanel.GetComponent<CanvasGroup>();

        if (desireAlpha == 1)
        {
            canvasGroup.alpha = 0;
            _enemyHealthPanel.SetActive(true);
        }


        float delay = 2f;
        float nextTime = Time.time + delay;
        float startAlpha = canvasGroup.alpha;

        while (nextTime > Time.time)
        {
            float t = 1f - Mathf.Clamp01((nextTime - Time.time) / delay);

            canvasGroup.alpha = Mathf.Lerp(startAlpha, desireAlpha, t);
            yield return null;
        }

        canvasGroup.alpha = desireAlpha;

        if (desireAlpha == 0)
        {
            _enemyHealthPanel.SetActive(false);
        }

        _healthFadeCoroutine = null;
    }

    #region Item Destroy
    public void SetDestroyItem(CItemUI target)
    {
        _targetDestroyItem = target;
    }

    public void ToggleItemDestroyPanel(bool toggle)
    {
        _itemDestroyPanel.SetActive(toggle);

        if (_targetDestroyItem != null)
        {
            if (toggle)
            {
                _targetDestroyItem.HideImage();
            }
            else
            {
                _targetDestroyItem.ViewImage();
            }
        }
    }

    public void OnItemDestroy()
    {
        _targetDestroyItem.DestroyItem();
    }
    #endregion

    #region GameOver
    public void ToggleGameOverPanel(bool toggle)
    {
        _gameoverPanel.SetActive(toggle);
    }

    #endregion

    #region Choose Character Menu

    // Choose Character Menu
    public void OnCharacterSelectMenu(List<CPlayerDataSO> characters)
    {
        if (characters.Count != 3)
        {
            CPrint.Error($"Character Count Error.");
            return;
        }

        _selectMenu.SetActive(true);
        _charSlot01.Initialize(characters[0]);
        _charSlot02.Initialize(characters[1]);
        _charSlot03.Initialize(characters[2]);

        _charSlot01.OnCharacterSelect += OnSelectedCharacterData;
        _charSlot02.OnCharacterSelect += OnSelectedCharacterData;
        _charSlot03.OnCharacterSelect += OnSelectedCharacterData;

        _charSlot01.OnHoverEnter += HoverEnterCharacterSlot;
        _charSlot02.OnHoverEnter += HoverEnterCharacterSlot;
        _charSlot03.OnHoverEnter += HoverEnterCharacterSlot;

        _charSlot01.OnHoverExit += HoverExitCharacterSlot;
        _charSlot02.OnHoverExit += HoverExitCharacterSlot;
        _charSlot03.OnHoverExit += HoverExitCharacterSlot;

        _charSlot01.OnHoverMove += HoverMoveCharacterSlot;
        _charSlot02.OnHoverMove += HoverMoveCharacterSlot;
        _charSlot03.OnHoverMove += HoverMoveCharacterSlot;

    }

    // 캐릭터 선택 시 데이터 FlowManager에 넘겨주기
    private void OnSelectedCharacterData(string id)
    {
        OnSelectData?.Invoke(id);
    }

    public void CloseCharacterSelectMenu()
    {
        _selectMenu.SetActive(false);
        _charSlot01.enabled = false;
        _charSlot02.enabled = false;
        _charSlot03.enabled = false;
    }

    private void HoverEnterCharacterSlot(Vector2 pos, CPlayerDataSO dataSO, bool isOpen)
    {
        _charTooltipPanel.SetActive(isOpen);

        RectTransformUtility.ScreenPointToLocalPointInRectangle
            (
            _toolTipRectTr.parent as RectTransform,
            pos,
            _uiCamera,
            out Vector2 localPos
            );

        _toolTipRectTr.anchoredPosition = localPos + new Vector2(_toolTipRectTr.sizeDelta.x * 8f, -_toolTipRectTr.sizeDelta.y * 8f);

        string health = $"Health: {dataSO.MaxHealth}\n";
        string moveSpeed = $"Move Speed: {dataSO.BaseMoveSpeed}\n";
        string defense = $"Defense: {dataSO.BaseDefense}\n";
        string invincibility = $"Invincibility Duration: {dataSO.BaseInvincibilityDuration}";

        _charTooltipText.text = dataSO.Description + "\n\n" + health + moveSpeed + defense + invincibility;
    }

    private void HoverExitCharacterSlot()
    {
        _charTooltipPanel.SetActive(false);
    }

    private void HoverMoveCharacterSlot(Vector2 pos)
    {
        RectTransformUtility.ScreenPointToLocalPointInRectangle
            (
            _toolTipRectTr.parent as RectTransform,
            pos,
            _uiCamera,
            out Vector2 localPos
            );

        _toolTipRectTr.anchoredPosition = localPos + new Vector2(_toolTipRectTr.sizeDelta.x * 8f, -_toolTipRectTr.sizeDelta.y * 8f);

    }
    #endregion

    #region Pause Menu
    // Pause Menu
    private void TogglePauseMenu()
    {
        if (_pauseMenu == null)
        {
            CPrint.NullMessage(this);
            return;
        }

        if (_exitPopup.activeSelf)
        {
            _exitPopup.SetActive(false);
        }

        if (COptionManager.Instance != null)
        {
            if (COptionManager.Instance.OptionPanelOpen)
            {
                COptionManager.Instance.OnToggleOptionPanel();
            }
        }

        _pauseMenu.SetActive(!_pauseMenu.activeSelf);
        Time.timeScale = _pauseMenu.activeSelf ? 0f : 1f;
    }

    private void OnResumeButton()
    {
        if (_exitPopup.activeSelf)
        {
            CPrint.Log("Exit popup is open. Button does not work.");
            return;
        }

        TogglePauseMenu();
    }

    private void OnOptionButton()
    {
        if (COptionManager.Instance == null)
        {
            CPrint.NullMessage(this);
            return;
        }

        COptionManager.Instance.OnToggleOptionPanel();
    }

    private void OnQuitButton()
    {
        if (_exitPopup == null)
        {
            CPrint.NullMessage(this);
            return;
        }

        if (_exitPopup.activeSelf)
        {
            CPrint.Log("Already Open Exit Popup.");
            return;
        }

        _exitPopup.SetActive(!_exitPopup.activeSelf);
    }

    private void OnGameExitYesButton()
    {
        if (CSceneFlowManager.Instance == null)
        {
            CPrint.NullMessage(this);
            return;
        }

        Time.timeScale = 1f;
        _exitPopup.SetActive(false);
        _pauseMenu.SetActive(false);
        CSceneFlowManager.Instance.LoadScene(ESceneId.Title);
    }

    private void OnGameExitNoButton()
    {
        if (_exitPopup == null)
        {
            CPrint.NullMessage(this);
            return;
        }

        _exitPopup.SetActive(false);
    }
    #endregion

    #region Backpack

    // Backpack
    private void ToggleMainBackpack(bool isOpen)
    {
        if (_mainCts != null)
        {
            _mainCts?.Cancel();
            _mainCts?.Dispose();
            _mainCts = null;
        }

        _mainCts = new CancellationTokenSource();

        BackpackAnimation(_mainCts.Token, this.GetCancellationTokenOnDestroy(), _mainBackpackRectTr, isOpen).Forget();
    }

    private void ToggleSubBackpack(bool isOpen)
    {
        if (_subCts != null)
        {
            _subCts?.Cancel();
            _subCts?.Dispose();
            _subCts = null;
        }

        _subCts = new CancellationTokenSource();

        BackpackAnimation(_subCts.Token, this.GetCancellationTokenOnDestroy(), _subBackpackTr, isOpen).Forget();
    }

    private async UniTaskVoid BackpackAnimation(CancellationToken ctsToken, CancellationToken destroyToken, RectTransform targetTr, bool isOpen)
    {
        using CancellationTokenSource linkedCts
            = CancellationTokenSource.CreateLinkedTokenSource
            (
                ctsToken,
                destroyToken
            );

        CancellationToken token = linkedCts.Token;

        float currentX = targetTr.anchoredPosition.x;

        float desireX = isOpen ? _desireOutX : _desireInX;
        Vector2 desirePos = new Vector2(desireX, targetTr.anchoredPosition.y);

        float delay = 1f * Mathf.Clamp01(Mathf.Abs(desireX - currentX) / _desireInX);
        float nextTime = Time.unscaledTime + delay;

        try
        {
            while (nextTime > Time.unscaledTime)
            {
                float t = 1f - Mathf.Exp(-5f * Time.unscaledDeltaTime);
                targetTr.anchoredPosition = Vector2.Lerp(targetTr.anchoredPosition, desirePos, t);
                await UniTask.Yield(PlayerLoopTiming.Update, token);
            }

            token.ThrowIfCancellationRequested();
            targetTr.anchoredPosition = desirePos;
        }
        catch (OperationCanceledException)
        {
            // 새로운 애니메이션 요청 또는 오브젝트 파괴
            string reason = destroyToken.IsCancellationRequested ? "Object Destroyed" : "Animation Replaced";
            CPrint.CancleToken(this, reason);
        }
    }

    #endregion

}
