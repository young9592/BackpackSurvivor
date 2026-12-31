using UnityEngine;

public class CSoundManager : MonoBehaviour
{
    #region Inspector
    [Header("Audio Sources")]
    [SerializeField] private AudioSource _audioSource;
    #endregion

    #region Field
    private static CSoundManager _instance;
    #endregion

    #region Property
    public static CSoundManager Instance => _instance;
    #endregion

    private void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(_instance);
            return;
        }

        _instance = this;

        if (_audioSource == null)
        {
            CPrint.NullMessage(this);
            enabled = false;
            return;
        }
    }

    public void PlaySound(AudioClip audioClip)
    {
        float volumeScale = 1;

        if(COptionManager.Instance != null)
        {
            var option = COptionManager.Instance.GameOptionData;

            volumeScale = option.SFXVolume;
        }

        _audioSource.PlayOneShot(audioClip, volumeScale);
    }

}
