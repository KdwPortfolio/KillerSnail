using UnityEngine;

public class CameraController : MonoBehaviour
{
    [SerializeField] Transform playerTransform;

    [SerializeField] float pointerSpeed = 2f;
    [SerializeField] float minPitch = -75f;
    [SerializeField] float maxPitch = 75f;

    float pitch;

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        float mouseX = Input.GetAxis("Mouse X") * pointerSpeed;
        float mouseY = Input.GetAxis("Mouse Y") * pointerSpeed;

        playerTransform.Rotate(Vector3.up * mouseX);

        pitch -= mouseY;
        pitch = Mathf.Clamp(pitch, minPitch, maxPitch);
        transform.localRotation = Quaternion.Euler(pitch, 0f, 0f);
    }
}
