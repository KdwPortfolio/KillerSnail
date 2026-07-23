using UnityEngine;

public class CameraController : MonoBehaviour
{
    [SerializeField] Transform playerTransform;
    [SerializeField] Vector3 offset = new Vector3(0, 5f, -10f);

    void LateUpdate()
    {
        Vector3 newPos = playerTransform.position + offset;
        transform.position = newPos;
        transform.LookAt(playerTransform);
    }
}
