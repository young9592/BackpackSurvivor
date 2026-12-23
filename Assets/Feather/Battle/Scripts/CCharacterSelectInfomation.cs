using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class CCharacterSelectInfomation : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerMoveHandler
{
    #region Inspector
    [Header("Character Infomation")]
    [SerializeField] private CPlayerDataSO _dataSO;

    [Header("Connect Object")]
    [SerializeField] private TextMeshProUGUI _heroName;
    [SerializeField] private RectTransform _characterPreviewTr;
    [SerializeField] private Button _chooseButton;
    #endregion

    #region Field
    private GameObject _prefab;
    #endregion

    #region Event
    public event Action<string> OnCharacterSelect;
    public event Action<Vector2, CPlayerDataSO, bool> OnHoverEnter;
    public event Action OnHoverExit;
    public event Action<Vector2> OnHoverMove; 
    #endregion


    public void Initialize(CPlayerDataSO dataSO)
    {
        // 1. 해당 패널에 data 추가
        _dataSO = dataSO;

        // 2. 데이터 적용
        _heroName.text = _dataSO.Name;

        _prefab = Instantiate(dataSO.Prefab, _characterPreviewTr);

        foreach(Transform tr in _prefab.GetComponentsInChildren<Transform>(true))
        {
            tr.gameObject.layer = 5;
        }

        RectTransform rectTr = _prefab.AddComponent<RectTransform>();

        rectTr.anchoredPosition = Vector2.zero;
        rectTr.localScale = Vector3.one * 15f;
        
        // 3. 버튼 리스너 등록
        _chooseButton.onClick.AddListener(() => OnCharacterSelect?.Invoke(_dataSO.Id));
    }

    private void OnDisable()
    {
        Destroy(_prefab);
        _chooseButton.onClick.RemoveAllListeners();
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        OnHoverEnter?.Invoke(eventData.position, _dataSO, true);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        OnHoverExit?.Invoke();
    }

    public void OnPointerMove(PointerEventData eventData)
    {
        OnHoverMove?.Invoke(eventData.position);
    }
}
