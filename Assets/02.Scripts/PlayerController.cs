using UnityEngine;

public class PlayerController : MonoBehaviour
{
    float moveSpeed = 10f;
    Rigidbody rb;

    float x, z;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        x = Input.GetAxis("Horizontal");
        z = Input.GetAxis("Vertical");

        Vector3 velocity = new Vector3(x, 0, z) * moveSpeed;
        rb.velocity = velocity;
    }
}
