using UnityEngine;

public class FirstPersonMovement : MonoBehaviour
{
    public float walkSpeed = 5f;
    public float sprintSpeed = 8f;

    Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        if (!rb)
        {
            Debug.LogError("FirstPersonMovement requires a Rigidbody component.");
            return;
        }

        rb.freezeRotation = true;
    }

    void Update()
    {
        var (x, y) = TakeInput();
        bool sprinting = Input.GetKey(KeyCode.LeftShift);
        float speed = sprinting ? sprintSpeed : walkSpeed;

        MovePlayer(x, y, speed);
    }

    (float, float) TakeInput()
    {
        float x = Input.GetAxis("Horizontal");
        float y = Input.GetAxis("Vertical");
        return (x, y);
    }

    void MovePlayer(float x, float y, float speed)
    {
        Vector3 move = (transform.forward * y + transform.right * x) * speed * Time.deltaTime;
        rb.MovePosition(rb.position + move);
    }
}
