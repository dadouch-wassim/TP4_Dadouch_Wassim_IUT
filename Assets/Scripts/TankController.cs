using UnityEngine;

public class TankController : MonoBehaviour
{
    public float speed = 7f;
    public float rotationSpeed = 120f;

    private Rigidbody _rb;

    void Start()
    {
        _rb = GetComponent<Rigidbody>();
    }

    void FixedUpdate()
    {
        float v = Input.GetAxis("Vertical");    
        float h = Input.GetAxis("Horizontal");   

        _rb.MovePosition(_rb.position + transform.forward * v * speed * Time.fixedDeltaTime);
        _rb.MoveRotation(_rb.rotation * Quaternion.Euler(0f, h * rotationSpeed * Time.fixedDeltaTime, 0f));
    }
}
