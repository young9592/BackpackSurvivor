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

    [Header("Character")]
    [SerializeField] private List<CPlayerDataSO> _characters;
    #endregion

    #region Field
    private string _selectedCharacterId = "";
    #endregion

    private void Start()
    {
        if (_battleUIManager == null)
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
                _gameState = EGameState.Character_Select_Wait;
                break;
            case EGameState.Character_Select_Wait:
                CharacterSelectWaiting();
                break;
            case EGameState.PlayGame:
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
                _battleUIManager.OnCharacterSelectMenu(_characters);
                _battleUIManager.OnSelectData += SelectedCharacterData;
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
            _gameState = EGameState.PlayGame;
            return;
        }

        _gameState = EGameState.Character_Select_Init;
    }

    public void SelectedCharacterData(string id)
    {
        _selectedCharacterId = id;
    }

    private void CharacterSelectWaiting()
    {
        if (_selectedCharacterId == "")
        {
            return;
        }

        //TODO: 플레이어 캐릭터 필드 생성 



        _battleUIManager.OnSelectData -= SelectedCharacterData;
        _battleUIManager.CloseCharacterSelectMenu();
        _gameState = EGameState.PlayGame;
    }
}
