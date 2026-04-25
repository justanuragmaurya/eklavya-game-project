using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float speed = 100f;
    public float jumpForce = 5f;
    public float groundCheckDistance = 1.1f;
    public LayerMask groundLayer;
    public Animator animator;

    Rigidbody rb;
    bool isGrounded;

    static readonly int isWalkingHash = Animator.StringToHash("isWalking");
    static readonly int isGroundedHash = Animator.StringToHash("isGrounded");
    static readonly int jumpHash = Animator.StringToHash("Jump");

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        if (!rb)
        {
            Debug.Log("Rigidbody component not found");
        }
        rb.freezeRotation = true;
    }

    void Update()
    {
        isGrounded = Physics.Raycast(transform.position, Vector3.down, groundCheckDistance, groundLayer);

        var (x, y) = TakeInput();

        MovePlayer(x, y);
        PlayAnimations(x, y);

        if (Input.GetButtonDown("Jump") && isGrounded)
        {
            Jump();
        }
    }

    (float, float) TakeInput()
    {
        float x = Input.GetAxis("Horizontal");
        float y = Input.GetAxis("Vertical");
        return (x, y);
    }

    void MovePlayer(float x, float y)
    {
        Vector3 move = (transform.forward * y + transform.right * x) * speed * Time.deltaTime;
        rb.MovePosition(rb.position + move);
    }

    void PlayAnimations(float x, float y)
    {
        bool walking = Mathf.Abs(x) > 0.001f || Mathf.Abs(y) > 0.001f;
        animator.SetBool(isWalkingHash, walking);
        animator.SetBool(isGroundedHash, isGrounded);
    }

    void Jump()
    {
        rb.linearVelocity = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);
        rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
        animator.SetTrigger(jumpHash);
    }
}
