using UnityEngine;

public class CPlayer : MonoBehaviour
{
    #region Inspector
    [Header("Player")]
    [SerializeField] private CPlayerDataSO _dataSO;
    #endregion

    #region Field
    private Transform _tr;
    #endregion

    private void Awake()
    {
        _tr = GetComponent<Transform>();
    }

    private void Update()
    {
        Move();
    }

    private void Move()
    {
        if (CInputManager.Instance == null)
        {
            CPrint.NullMessage(this);
            return;
        }

        Vector3 moveVec = new Vector3(CInputManager.Instance.MoveX * Time.deltaTime, 0, CInputManager.Instance.MoveY * Time.deltaTime);
        _tr.position += moveVec;
    }
}
