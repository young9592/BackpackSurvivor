
using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

#region QualityLevel
/*
Graphic Setting
0 = Very Low / 1 = Low / 2 = Medium / 3 = High / 4 = Very High / 5 = Ultra
*/
#endregion

[Serializable]
public class GameOptionData
{
    private float _masterVolume = 1f;
    private float _bgmVolume = 1f;
    private float _sfxVolume = 1f;
    private float _mouseSensitive = 5f;
    private int _qualityLevel = 2;
    private bool _isFullScreen = true;

    public float MasterVolume => _masterVolume;
    public float BGMVolume => _bgmVolume;
    public float SFXVolume => _sfxVolume;
    public float MouseSensitive => _mouseSensitive;
    public int QualityLevel => _qualityLevel;
    public bool IsFullScreen => _isFullScreen;

    public GameOptionData() { }

    public GameOptionData(float masterVolume, float bgmVolume, float SFXVolume, float mouseSensitive, int qualityLevel, bool isFullScreen)
    {
        _masterVolume = masterVolume;
        _bgmVolume = bgmVolume;
        _sfxVolume = SFXVolume;
        _mouseSensitive = mouseSensitive;
        _qualityLevel = qualityLevel;
        _isFullScreen = isFullScreen;
    }
}


public class COptionManager : MonoBehaviour
{
    #region Inspector
    [Header("Shared")]
    [SerializeField] private GameObject _totalPanel;
    [SerializeField] private Button _exitBtn;
    [SerializeField] private Button _applyBtn;
    [SerializeField] private Button _resetBtn;
    [SerializeField] private Toggle _soundToggle;
    [SerializeField] private Toggle _mouseToggle;
    [SerializeField] private Toggle _graphicToggle;
    [SerializeField] private Sprite[] _tabSprites;


    [Header("Sound")]
    [SerializeField] private GameObject _soundPanel;
    [SerializeField] private Slider _masterSlider;
    [SerializeField] private Slider _bgmSlider;
    [SerializeField] private Slider _sfxSlider;

    [Header("Mouse")]
    [SerializeField] private GameObject _mousePanel;
    [SerializeField] private Slider _mouseSlider;

    [Header("Graphic")]
    [SerializeField] private GameObject _graphicPanel;
    [SerializeField] private TMP_Dropdown _graphicDropdown;
    [SerializeField] private Toggle _fullScreenToggle;
    #endregion

    #region Field
    // MOUSE
    private const float MAX_SENSITIVE = 100f;
    private const float MIN_SENSITIVE = 1f;

    private GameOptionData _gameOptionData = new();
    private static COptionManager _instance;
    #endregion

    #region Property
    public static COptionManager Instance => _instance;
    public GameOptionData GameOptionData => _gameOptionData;
    public bool OptionPanelOpen => _totalPanel.activeSelf;
    #endregion

    private void Awake()
    {
        if (
            _totalPanel == null ||
            _exitBtn == null ||
            _applyBtn == null ||
            _resetBtn == null ||
            _soundToggle == null ||
            _mouseToggle == null ||
            _graphicToggle == null ||
            _soundPanel == null ||
            _masterSlider == null ||
            _bgmSlider == null ||
            _sfxSlider == null ||
            _mousePanel == null ||
            _mouseSlider == null ||
            _graphicPanel == null ||
            _graphicDropdown == null ||
            _fullScreenToggle == null
            
            )
        {
            CPrint.NullMessage(this);
            enabled = false;
            return;
        }

        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
            return;
        }

        _instance = this;

        _exitBtn.onClick.AddListener(OnExitOption);
        _applyBtn.onClick.AddListener(OnApplySetting);
        _resetBtn.onClick.AddListener(OnResetSetting);

        _soundToggle.onValueChanged.AddListener(OnSoundTap);
        _mouseToggle.onValueChanged.AddListener(OnMouseTap);
        _graphicToggle.onValueChanged.AddListener(OnGraphicTap);

        _graphicDropdown.onValueChanged.AddListener(OnGraphicSetting);
        _fullScreenToggle.onValueChanged.AddListener(OnFullScreen);

        OnSoundTap(true);
        OnMouseTap(false);
        OnGraphicTap(false);

        InitializeData();

        OnExitOption();
    }

    private void InitializeData()
    {
        // TODO : 기존에 저장된 데이터가 있는지 파악하고 불러와야 합니다.

        _masterSlider.value = _gameOptionData.MasterVolume;
        _bgmSlider.value = _gameOptionData.BGMVolume;
        _sfxSlider.value = _gameOptionData.SFXVolume;

        _mouseSlider.value = _gameOptionData.MouseSensitive;

        _graphicDropdown.value = _gameOptionData.QualityLevel;
        _fullScreenToggle.isOn = _gameOptionData.IsFullScreen;
    }
    public void OnEnterOption()
    {
        _totalPanel.SetActive(true);
    }
    public void OnExitOption()
    {
        _totalPanel.SetActive(false);
    }
    public void OnToggleOptionPanel()
    {
        _totalPanel.SetActive(!_totalPanel.activeSelf);
    }

    private void OnSoundTap(bool isOn)
    {
        int value = isOn ? 1 : 0;

        _soundPanel.SetActive(isOn);
        _soundToggle.image.sprite = _tabSprites[value];
    }

    private void OnMouseTap(bool isOn)
    {
        int value = isOn ? 1 : 0;

        _mousePanel.SetActive(isOn);
        _mouseToggle.image.sprite = _tabSprites[value];
    }

    private void OnGraphicTap(bool isOn)
    {
        int value = isOn ? 1 : 0;

        _graphicPanel.SetActive(isOn);
        _graphicToggle.image.sprite = _tabSprites[value];
    }
    private void OnGraphicSetting(int index)
    {
        QualitySettings.SetQualityLevel(index);
    }

    private void OnFullScreen(bool isOn)
    {
        Screen.fullScreen = isOn;
    }


    private void OnApplySetting()
    {
        CPrint.Log("Apply Option Setting.");

        GameOptionData newOptionData = 
            new GameOptionData(
                _masterSlider.value, 
                _bgmSlider.value, 
                _sfxSlider.value, 
                _mouseSlider.value,
                _graphicDropdown.value, 
                _fullScreenToggle.isOn
                );

        _gameOptionData = newOptionData;

        SetMasterVolume();
    }

    private void SetMasterVolume()
    {
        AudioListener.volume = _masterSlider.value;
    }

    private void OnResetSetting()
    {
        CPrint.Log("Reset Option.");

        InitializeData();
    }

    public void ReconnectOptionPanel(ref GameObject obj)
    {
        obj = _totalPanel;
        CPrint.Ready(obj);
    }
}
