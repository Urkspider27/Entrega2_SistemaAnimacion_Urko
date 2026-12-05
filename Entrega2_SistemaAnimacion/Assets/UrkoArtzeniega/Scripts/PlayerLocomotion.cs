using UnityEngine;

[RequireComponent(typeof(CharacterController), typeof(Animator))]
public class PlayerLocomotion : MonoBehaviour
{
    [Header("Movimiento")]
    public float walkSpeed = 3.5f;
    public float runSpeed = 7f;
    public float rotationSpeed = 12f;

    [Header("Salto variable")]
    public float jumpForce = 7.5f;
    public float maxJumpHoldTime = 0.25f;
    public float extraHoldUpwardForce = 10f;
    public float gravity = -20f;
    public float fallGravityMultiplier = 1.6f;

    private CharacterController controller;
    private Animator animator;
    private Vector3 velocity;
    private bool isHoldingJump;
    private float jumpHoldTimer;

    void Awake()
    {
        controller = GetComponent<CharacterController>();
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        bool isGrounded = controller.isGrounded;
        if (isGrounded && velocity.y < 0f)
        {
            velocity.y = -2f;
        }

        float h = Input.GetAxisRaw("Horizontal"); // A / D
        float v = Input.GetAxisRaw("Vertical");   // W / S
        Vector3 moveDir = new Vector3(h, 0f, v).normalized;

        bool wantsRun = Input.GetKey(KeyCode.LeftShift) && moveDir.sqrMagnitude > 0.01f;
        float targetSpeed = moveDir.sqrMagnitude > 0.01f ? (wantsRun ? runSpeed : walkSpeed) : 0f;

        if (moveDir.sqrMagnitude > 0.01f)
        {
            Quaternion targetRot = Quaternion.LookRotation(moveDir);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, rotationSpeed * Time.deltaTime);
            controller.Move(moveDir * targetSpeed * Time.deltaTime);
        }

        // Hace que solo pueda saltar si esta tocandoi el suelo
        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            velocity.y = jumpForce;
            isHoldingJump = true;
            jumpHoldTimer = 0f;
            isGrounded = false;
            animator.SetTrigger("Jump");
        }

        if (isHoldingJump && Input.GetKey(KeyCode.Space) && jumpHoldTimer < maxJumpHoldTime && velocity.y > 0f)
        {
            velocity.y += extraHoldUpwardForce * Time.deltaTime;
            jumpHoldTimer += Time.deltaTime;
        }
        else if (Input.GetKeyUp(KeyCode.Space) || jumpHoldTimer >= maxJumpHoldTime)
        {
            isHoldingJump = false;
        }

        float currentGravity = velocity.y < 0f ? gravity * fallGravityMultiplier : gravity;
        velocity.y += currentGravity * Time.deltaTime;
        controller.Move(new Vector3(0f, velocity.y, 0f) * Time.deltaTime);

        float horizontalSpeed = new Vector3(controller.velocity.x, 0f, controller.velocity.z).magnitude;
        animator.SetFloat("Speed", horizontalSpeed);
        animator.SetBool("IsGrounded", controller.isGrounded);
        animator.SetFloat("VerticalVelocity", velocity.y);
    }
}