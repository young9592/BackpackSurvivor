using UnityEngine;

public class CPotionAnimation : MonoBehaviour
{
    private void Update()
    {
        transform.rotation *= Quaternion.Euler(0, 0, -180f * Time.deltaTime);
    }
}
