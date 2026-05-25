using UnityEngine;

public class FirstPersonLook : MonoBehaviour
{
    public float sensitivity = 100f;
    public Transform playerBody;
    public float minPitch = -80f;
    public float maxPitch = 80f;

    float pitch;
    float yaw;
    Rigidbody rb;

    void Start()
    {
        if (!playerBody)
        {
            playerBody = transform.parent;
        }

        if (!playerBody)
        {
            Debug.LogError("FirstPersonLook: Assign Player Body or make this camera a child of the player.");
            return;
        }

        rb = playerBody.GetComponent<Rigidbody>();
        yaw = playerBody.eulerAngles.y;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        if (!playerBody)
        {
            return;
        }

        float mouseX = Input.GetAxis("Mouse X") * sensitivity * Time.deltaTime;
        float mouseY = Input.GetAxis("Mouse Y") * sensitivity * Time.deltaTime;

        yaw += mouseX;

        pitch -= mouseY;
        pitch = Mathf.Clamp(pitch, minPitch, maxPitch);
        transform.localRotation = Quaternion.Euler(pitch, 0f, 0f);
    }

    void FixedUpdate()
    {
        if (!playerBody)
        {
            return;
        }

        Quaternion rotation = Quaternion.Euler(0f, yaw, 0f);

        if (rb)
        {
            rb.MoveRotation(rotation);
        }
        else
        {
            playerBody.rotation = rotation;
        }
    }
}
