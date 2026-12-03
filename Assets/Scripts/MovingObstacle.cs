
using UnityEngine;

// OpenAI Credit
public class MovingObstacle : MonoBehaviour
{
    [Header("Random Movement")]
    public float moveSpeed = 3f;
    public float movementRadius = 5f;
    public float pauseDuration = 0.5f;

    private Vector3 startingPosition;
    private Vector3 targetPosition;
    private float pauseTimer;

    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();

        startingPosition = transform.position;
        ChooseNewTarget();
    }

    void FixedUpdate()
    {
        if (pauseTimer > 0f)
        {
            pauseTimer -= Time.fixedDeltaTime;
            return;
        }

        Vector3 nextPosition = Vector3.MoveTowards(
            rb != null ? rb.position : transform.position,
            targetPosition,
            moveSpeed * Time.fixedDeltaTime
        );

        if (rb != null)
            rb.MovePosition(nextPosition);
        else
            transform.position = nextPosition;

        if (Vector3.Distance(nextPosition, targetPosition) < 0.1f)
        {
            pauseTimer = pauseDuration;
            ChooseNewTarget();
        }
    }

    void ChooseNewTarget()
    {
        Vector2 randomPoint =
            Random.insideUnitCircle * movementRadius;

        targetPosition = new Vector3(
            startingPosition.x + randomPoint.x,
            startingPosition.y,
            startingPosition.z + randomPoint.y
        );
    }
}