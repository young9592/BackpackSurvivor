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
    private bool _isReady = false;
    #endregion

    #region Property
    public bool IsReady => _isReady;
    #endregion

    public void Initialize(Camera cam, GameObject target)
    {
        _cam = cam;
        _target = target;

        _camTr = _cam.transform;
        _targetTr = _target.transform;

        _isReady = true;
        CPrint.Ready(this);
    }

    private void LateUpdate()
    {
        if (!_isReady)
        {
            return;
        }

        if (_camTr == null || _targetTr == null)
        {
            return;
        }
        
        Vector3 targetPos = _targetTr.position;

        _camTr.position = new Vector3(targetPos.x, _camTr.position.y, targetPos.z);

    }
}
