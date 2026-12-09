
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    public GameManager gameManager;

    [Header("Movement")]
    public float moveSpeed = 5f;
    public float rotationSpeed = 10f;
    public float acceleration = 40f;

    [Header("Knockback")]
    public float knockbackDuration = 0.4f;

    private Rigidbody rb;
    private Vector2 moveInput;
    private float knockbackTimer;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        if (gameManager == null || !gameManager.isPlaying ||
            Keyboard.current == null)
        {
            moveInput = Vector2.zero;
            return;
        }

        float horizontal = 0f;
        float vertical = 0f;

        if (Keyboard.current.aKey.isPressed)
            horizontal = -1f;

        if (Keyboard.current.dKey.isPressed)
            horizontal = 1f;

        if (Keyboard.current.sKey.isPressed)
            vertical = -1f;

        if (Keyboard.current.wKey.isPressed)
            vertical = 1f;

        moveInput = new Vector2(horizontal, vertical);


        if (Keyboard.current != null &&
    Keyboard.current.wKey.isPressed)
        {
            Debug.Log(
                "W pressed | Game active: " +
                (gameManager != null && gameManager.isPlaying) +
                " | Velocity: " + rb.linearVelocity
            );
        }
    }

    void FixedUpdate()
    {
        if (gameManager == null || !gameManager.isPlaying)
            return;

        if (knockbackTimer > 0f)
        {
            knockbackTimer -= Time.fixedDeltaTime;
            return;
        }

        Vector3 movement = new Vector3(
            moveInput.x,
            0f,
            moveInput.y
        ).normalized;

        Vector3 targetVelocity = movement * moveSpeed;
        Vector3 currentVelocity = rb.linearVelocity;

        Vector3 horizontalVelocity = new Vector3(
            currentVelocity.x,
            0f,
            currentVelocity.z
        );

        Vector3 newVelocity = Vector3.MoveTowards(
            horizontalVelocity,
            targetVelocity,
            acceleration * Time.fixedDeltaTime
        );

        rb.linearVelocity = new Vector3(
            newVelocity.x,
            currentVelocity.y,
            newVelocity.z
        );

        FaceMovementDirection(movement);
    }

    public void ApplyKnockback(Vector3 direction, float force)
    {
        direction.y = 0f;
        direction.Normalize();

        rb.AddForce(direction * force, ForceMode.Impulse);
        knockbackTimer = knockbackDuration;
    }

    void FaceMovementDirection(Vector3 moveDirection)
    {
        if (moveDirection.sqrMagnitude > 0.001f)
        {
            Quaternion targetRotation =
                Quaternion.LookRotation(moveDirection);

            targetRotation *= Quaternion.Euler(0f, 180f, 0f);

            Quaternion smoothRotation = Quaternion.Slerp(
                rb.rotation,
                targetRotation,
                rotationSpeed * Time.fixedDeltaTime
            );

            rb.MoveRotation(smoothRotation);
        }
    }
}