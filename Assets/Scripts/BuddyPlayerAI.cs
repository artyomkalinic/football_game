using UnityEngine;

public class BuddyPlayerAI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform ball;
    [SerializeField] private Transform humanPlayer;

    [Header("Movement")]
    [SerializeField] private float moveSpeed = 4.2f;
    [SerializeField] private float rotationSpeed = 9f;
    [SerializeField] private float receiveRadius = 2.2f;
    [SerializeField] private float supportDistanceX = 3.2f;
    [SerializeField] private float supportDistanceZ = 2.4f;
    [SerializeField] private Vector2 fieldXBounds = new Vector2(-7.5f, 7.5f);
    [SerializeField] private Vector2 fieldZBounds = new Vector2(-11.5f, 11.5f);

    [Header("Ball Control")]
    [SerializeField] private float dribbleDistance = 0.75f;
    [SerializeField] private float dribbleForce = 16f;
    [SerializeField] private float maxBallSpeed = 7f;

    private Rigidbody rb;
    private BallPhysics controlledBall;
    private Rigidbody controlledBallRb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        if (rb == null)
            rb = gameObject.AddComponent<Rigidbody>();

        rb.mass = 1f;
        rb.linearDamping = 2f;
        rb.angularDamping = 1f;
        rb.constraints = RigidbodyConstraints.FreezeRotation | RigidbodyConstraints.FreezePositionY;
    }

    private void Start()
    {
        if (ball == null)
        {
            BallPhysics foundBall = FindFirstObjectByType<BallPhysics>();
            if (foundBall != null) ball = foundBall.transform;
        }

        if (humanPlayer == null)
        {
            GameObject player = GameObject.Find("Player");
            if (player != null) humanPlayer = player.transform;
        }
    }

    private void FixedUpdate()
    {
        Vector3 target = GetSupportPosition();
        MoveTowards(target);
        TryReceiveBall();
        MaintainBallIfClose();
    }

    private Vector3 GetSupportPosition()
    {
        Vector3 basePosition = humanPlayer != null ? humanPlayer.position : transform.position;
        Vector3 ballPosition = ball != null ? ball.position : basePosition;

        float side = basePosition.x <= 0f ? 1f : -1f;
        float forward = Mathf.Sign(ballPosition.z - basePosition.z);
        if (Mathf.Abs(forward) < 0.1f) forward = 1f;

        Vector3 support = basePosition + new Vector3(side * supportDistanceX, 0f, forward * supportDistanceZ);
        support.x = Mathf.Clamp(support.x, fieldXBounds.x, fieldXBounds.y);
        support.z = Mathf.Clamp(support.z, fieldZBounds.x, fieldZBounds.y);
        support.y = transform.position.y;
        return support;
    }

    private void MoveTowards(Vector3 target)
    {
        Vector3 toTarget = target - transform.position;
        toTarget.y = 0f;

        Vector3 velocity = Vector3.zero;
        if (toTarget.magnitude > 0.2f)
        {
            velocity = toTarget.normalized * moveSpeed;
            Quaternion targetRotation = Quaternion.LookRotation(toTarget.normalized);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.fixedDeltaTime);
        }

        SetVelocity(rb, new Vector3(velocity.x, GetVelocity(rb).y, velocity.z));
    }

    private void TryReceiveBall()
    {
        if (ball == null || controlledBall != null) return;

        float distance = Vector3.Distance(transform.position, ball.position);
        if (distance > receiveRadius) return;

        BallPhysics candidate = ball.GetComponent<BallPhysics>();
        Rigidbody candidateRb = ball.GetComponent<Rigidbody>();
        if (candidate == null || candidateRb == null) return;

        Vector3 toBall = ball.position - transform.position;
        toBall.y = 0f;
        if (toBall.sqrMagnitude > 0.01f)
        {
            Quaternion lookAtBall = Quaternion.LookRotation(toBall.normalized);
            transform.rotation = Quaternion.Slerp(transform.rotation, lookAtBall, rotationSpeed * Time.fixedDeltaTime);
        }

        controlledBall = candidate;
        controlledBallRb = candidateRb;
    }

    private void MaintainBallIfClose()
    {
        if (controlledBall == null || controlledBallRb == null) return;

        float distance = Vector3.Distance(transform.position, controlledBall.transform.position);
        if (distance > receiveRadius * 1.35f)
        {
            controlledBall = null;
            controlledBallRb = null;
            return;
        }

        Vector3 targetPosition = transform.position + transform.forward * dribbleDistance;
        targetPosition.y = controlledBall.transform.position.y;

        Vector3 toTarget = targetPosition - controlledBall.transform.position;
        toTarget.y = 0f;

        if (toTarget.magnitude > 0.2f)
        {
            Vector3 desiredVelocity = toTarget.normalized * Mathf.Min(maxBallSpeed, toTarget.magnitude * dribbleForce);
            Vector3 ballVelocity = GetVelocity(controlledBallRb);
            Vector3 velocityChange = desiredVelocity - ballVelocity;
            velocityChange.y = 0f;
            controlledBallRb.AddForce(velocityChange, ForceMode.Acceleration);
        }
    }

    public void Configure(Transform ballTransform, Transform playerTransform)
    {
        ball = ballTransform;
        humanPlayer = playerTransform;
    }

    private static Vector3 GetVelocity(Rigidbody body)
    {
#if UNITY_6000_0_OR_NEWER
        return body.linearVelocity;
#else
        return body.velocity;
#endif
    }

    private static void SetVelocity(Rigidbody body, Vector3 velocity)
    {
#if UNITY_6000_0_OR_NEWER
        body.linearVelocity = velocity;
#else
        body.velocity = velocity;
#endif
    }
}
