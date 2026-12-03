
using System;
using UnityEngine;

#region QualityLevel
/*
Graphic Setting
0 = Very Low / 1 = Low / 2 = Medium / 3 = High / 4 = Very High / 5 = Ultra
*/
#endregion

[Serializable]
public class GameOptionData
{
    public float _masterVolume = 1f;
    public float _bgmVolume = 1f;
    public float _sfxVolume = 1f;
    public float _mouseSensitive = 5f;
    public float _qualityLevel = 2f;
    public bool _isFullScreen = true;
}


public class COptionManager : MonoBehaviour
{
    // VOLUME
    private const float MAX_VOLUME = 1f;
    private const float MIN_VOLUME = 0f;

    // MOUSE
    private const float MAX_SENSITIVE = 100f;
    private const float MIN_SENSITIVE = 1f;

    private GameOptionData _gameOptionData = new GameOptionData();

    public void ApplySetting()
    {
       
    }


}
