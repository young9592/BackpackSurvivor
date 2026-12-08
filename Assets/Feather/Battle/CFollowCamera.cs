using UnityEngine;

public class CFollowCamera : MonoBehaviour
{
    #region Inspector
    [Header("Connect Object")]
    [SerializeField] private Camera _cam;
    [SerializeField] private GameObject _target;
    #endregion

    #region Field
    private Transform _camTr;
    private Transform _targetTr;
    #endregion

    private void Awake()
    {
        if (_cam == null)
        {
            return;
        }

        if (_target == null)
        {
            return;
        }

        _camTr = _cam.transform;
        _targetTr = _target.transform;
    }

    public void Initialize(Camera cam, GameObject target)
    {
        _cam = cam;
        _target = target;

        _camTr = _cam.transform;
        _targetTr = _target.transform;
    }

    private void LateUpdate()
    {
        if (_camTr == null || _targetTr == null)
        {
            return;
        }
        
        Vector3 targetPos = _targetTr.position;

        _camTr.position = new Vector3(targetPos.x, _camTr.position.y, targetPos.z);

    }
}
