using System.Collections.Generic;
using Unity.VisualScripting;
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


    [Header("FieldManager")]
    [SerializeField] private CFieldTileManager _fieldTileManager;

    [Header("Character Data")]
    [SerializeField] private List<CPlayerDataSO> _characters;

    [Header("Test Item")]
    [SerializeField] private List<CItemDataSO> _testItems;
    #endregion


    #region Field
    private string _selectedCharacterId = "";
    private GameObject _playerPrefab;
    private CPlayer _player;
    private float _time;
    #endregion

    private void Awake()
    {
        if (
            _battleUIManager == null ||
            _followCamera == null ||
            _characters == null ||
            _fieldTileManager == null ||
            _characters == null ||
            _characters.Count != 3
            )
        {
            CPrint.NullMessage(this);
            enabled = false;
            return;
        }

        _time = 0;
    }

    private void Update()
    {
        UpdateTime();
        ChangeState();
        ActiveState();
    }

    private void OnDestroy()
    {
        if (_player != null)
        {
            _player.OnChangedHealth -= ChangedPlayerHealth;
        }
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
                CheckBattleState();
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
                SpawnMonsters();
                break;
            case EGameState.GameClear:
                break;
            case EGameState.GameOver:
                break;
        }
    }

    private void UpdateTime()
    {
        if (_gameState != EGameState.PlayGame)
        {
            return;
        }

        _time += Time.deltaTime;

        int minutes = Mathf.FloorToInt(_time / 60f);
        int seconds = Mathf.FloorToInt(_time % 60f);

        _battleUIManager.UpdateTime(minutes, seconds);
        CMonsterFactory.Instance.SetMonsterStatus(minutes);

    }

    private void CheckBattleState()
    {
        if (_player.IsDead)
        {
            _gameState = EGameState.GameOver;
            _battleUIManager.ToggleGameOverPanel(true);
            Time.timeScale = 0f;
        }

        //TODO: 애니메이션 추가
        if (CheckVictory())
        {
            _gameState = EGameState.GameClear;
            Time.timeScale = 0f;
        }
    }

    private void CheckSaveData()
    {
        //초기 구상 : 세이브 데이터가 있다면 건너뛰기
        //하지만 기존 뱀서에선 세이브 데이터는 캐릭터 해금이나 골드밖에 없다고 합니다.
        if (false)
        {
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

        GameObject prefab = null;
        CPlayer player = null;

        //1. 선택한 캐릭터 필드위 생성
        for (int i = 0; i < _characters.Count; i++)
        {
            if (_selectedCharacterId == _characters[i].Id)
            {
                prefab = Instantiate(_characters[i].Prefab);
                player = prefab.GetComponent<CPlayer>();
                player.Initialize(_characters[i]);
                prefab.transform.position = new Vector3(0, 0.1f, 0);
                prefab.transform.rotation *= Quaternion.Euler(90f, 0, 0);
                prefab.AddComponent<CItemFireController>();

                // 1-2. 캐릭터 기본 아이템 지급
                for (int j = 0; j < _characters[i].InitItem.Count; j++)
                {
                    CItemUI itemUI = CItemFactory.Instance.CreateItem(_characters[i].InitItem[j]);
                    CContainer.LootingItem(itemUI);
                }

                for (int k = 0; k < _testItems.Count; k++)
                {
                    CItemUI itemUI = CItemFactory.Instance.CreateItem(_testItems[k]);
                    CContainer.SubTestLootItem(itemUI);
                }
                break;
            }
        }

        //2. 구독해지 및 선택창 끄기
        _battleUIManager.OnSelectData -= SelectedCharacterData;
        _battleUIManager.CloseCharacterSelectMenu();

        //3. 인풋매니저 및 카메라, 배틀 UI 초기화 작업
        _inputManager.Initialize();
        _followCamera.Initialize(Camera.main, prefab);
        _battleUIManager.Initialize(player);
        CMonsterManager.Instance.Initialize(prefab.transform);
        CMonsterSpawner.Instance.Initialize(player);
        //4. 준비되었는지 검사
        if (!player.IsReady || !_inputManager.IsReady || !_followCamera.IsReady || !_battleUIManager.IsReady || !CMonsterManager.Instance.IsReady || !CMonsterSpawner.Instance.IsReady)
        {
            CPrint.NotReady("Managers");
            return;
        }

        //5. 게임 플레이 상태로 변경
        _playerPrefab = prefab;
        _player = player;
        _player.OnChangedHealth += ChangedPlayerHealth;
        _fieldTileManager.Initialize(_player.transform);
        _gameState = EGameState.PlayGame;
        _battleUIManager.ShowTimer();
        CPrint.Ready("Managers");
    }

    private void ChangedPlayerHealth(CPlayer player)
    {
        _battleUIManager.ChangePlayerHealth(player);
    }

    // Play Game Monster Spawn
    private void SpawnMonsters()
    {
        CMonsterSpawner.Instance.SpawnMonsterWave(_time);
    }

    // Check Victory
    private bool CheckVictory()
    {
        if (_time > 600f && CMonsterManager.Instance.SpawnCount == 0)
        {
            return true;
        }

        return false;
    }

}
