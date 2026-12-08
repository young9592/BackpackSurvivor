using System.Collections.Generic;
using UnityEngine;

public class CGameFlowManager : MonoBehaviour
{
    private enum EGameState
    {
        None,
        Character_Select_Init,
        Character_Select_Wait,
        PlayGame,
        GameClear,
        GameOver,
    }

    #region Inspector
    [Header("GameState")]
    [SerializeField] private EGameState _gameState = EGameState.None;

    [Header("BattleUI")]
    [SerializeField] private CBattleUIManager _battleUIManager;

    [Header("Follow Camera")]
    [SerializeField] private CFollowCamera _followCamera;

    [Header("InputManager")]
    [SerializeField] private CInputManager _inputManager;

    [Header("Character Data")]
    [SerializeField] private List<CPlayerDataSO> _characters;
    #endregion

    #region Field
    private string _selectedCharacterId = "";
    #endregion

    private void Awake()
    {
        if (
            _battleUIManager == null ||
            _followCamera == null ||
            _characters == null ||
            _characters == null ||
            _characters.Count != 3
            )
        {
            CPrint.NullMessage(this);
            enabled = false;
            return;
        }
    }

    private void Update()
    {
        ChangeState();
        ActiveState();
    }

    private void ChangeState()
    {
        switch (_gameState)
        {
            case EGameState.None:
                CheckSaveData();
                break;
            case EGameState.Character_Select_Init:
                break;
            case EGameState.Character_Select_Wait:
                CharacterSelectWaiting();
                break;
            case EGameState.PlayGame:
                //TODO: 캐릭터가 죽었는지 체크
                //TODO: 게임을 클리어하였는지 체크
                break;
            case EGameState.GameClear:
                break;
            case EGameState.GameOver:
                break;
        }
    }

    private void ActiveState()
    {
        switch (_gameState)
        {
            case EGameState.Character_Select_Init:
                CharacterSelectMenuInitialize();
                break;
            case EGameState.Character_Select_Wait:
                break;
            case EGameState.PlayGame:
                break;
            case EGameState.GameClear:
                break;
            case EGameState.GameOver:
                break;
        }
    }

    private void CheckSaveData()
    {
        if (false)
        {
            //TODO: 세이브 데이터가 있다면 건너뛰기
            CPrint.Ready("Save Data");
            _gameState = EGameState.PlayGame;
            return;
        }

        CPrint.NotReady("Save Data");
        _gameState = EGameState.Character_Select_Init;
    }

    public void SelectedCharacterData(string id)
    {
        _selectedCharacterId = id;
        CPrint.Log($"Choose Character: [{_selectedCharacterId}]");
    }

    private void CharacterSelectMenuInitialize()
    {
        _battleUIManager.OnCharacterSelectMenu(_characters);
        _battleUIManager.OnSelectData += SelectedCharacterData;
        _gameState = EGameState.Character_Select_Wait;
    }

    private void CharacterSelectWaiting()
    {
        if (_selectedCharacterId == "")
        {
            return;
        }

        GameObject _prefab = null;
        CPlayer player = null;

        //1. 선택한 캐릭터 필드위 생성
        for (int i = 0; i < _characters.Count; i++)
        {
            if (_selectedCharacterId == _characters[i].Id)
            {
                _prefab = Instantiate(_characters[i].Prefab);
                player = _prefab.GetComponent<CPlayer>();
                player.Initialize(_characters[i]);
                _prefab.transform.position = new Vector3(0, 0.1f, 0);
                _prefab.transform.rotation *= Quaternion.Euler(90f, 0, 0);
                break;
            }
        }

        //2. 구독해지 및 선택창 끄기
        _battleUIManager.OnSelectData -= SelectedCharacterData;
        _battleUIManager.CloseCharacterSelectMenu();

        //3. 인풋매니저 및 카메라, 배틀 UI 초기화 작업
        if (_prefab == null)
        {
            CPrint.NullMessage(this);
            return;
        }

        _inputManager.Initialize();
        _followCamera.Initialize(Camera.main, _prefab);
        _battleUIManager.Initialize(player);

        //4. 준비되었는지 검사
        if (!player.IsReady || !_inputManager.IsReady || !_followCamera.IsReady || !_battleUIManager.IsReady)
        {
            CPrint.NotReady("Managers");
            return;
        }

        //5. 게임 플레이 상태로 변경
        _gameState = EGameState.PlayGame;
        CPrint.Ready("Managers");
    }
}
