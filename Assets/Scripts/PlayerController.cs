using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float rotationSpeed = 10f;

    [Header("Ball Control")]
    [SerializeField] private float controlRadius = 1.6f;
    [SerializeField] private float idealBallDistance = 0.85f;
    [SerializeField] private float dribbleStrength = 18f;
    [SerializeField] private float ballVelocityDamping = 0.82f;
    [SerializeField] private float maxControlledBallSpeed = 5.5f;

    [Header("Kick Settings")]
    [SerializeField] private float kickForce = 15f;
    [SerializeField] private float passForce = 8.5f;
    [SerializeField] private float kickCooldown = 0.5f;
    [SerializeField] private Transform kickPoint;
    [SerializeField] private float kickRadius = 1.5f;
    
    [Header("Pass Settings")]
    [SerializeField] private float minPassForce = 10f;
    [SerializeField] private float maxPassForce = 22f;
    [SerializeField] private float passForcePerMeter = 1.7f;
    [SerializeField] private float passLeadTime = 0.35f;
    [SerializeField] private float passAimHeight = 0f;

    [Header("References")]
    [SerializeField] private Rigidbody rb;
    [SerializeField] private KickTypeManager kickTypeManager;
    [SerializeField] private Transform passTarget;

    [Header("Control")]
    [SerializeField] private bool isHumanControlled = true;

    private float lastKickTime;
    private Vector3 moveDirection;
    private BallPhysics controlledBall;

    public bool IsHumanControlled => isHumanControlled;

    private void Awake()
    {
        if (rb == null)
            rb = GetComponent<Rigidbody>();

        if (kickTypeManager == null)
            kickTypeManager = GetComponent<KickTypeManager>();

        if (kickPoint == null)
        {
            GameObject kp = new GameObject("KickPoint");
            kp.transform.SetParent(transform);
            kp.transform.localPosition = Vector3.forward * 0.6f;
            kickPoint = kp.transform;
        }

        if (rb != null)
        {
            rb.constraints = RigidbodyConstraints.FreezeRotation | RigidbodyConstraints.FreezePositionY;
        }
    }

    private void Update()
    {
        if (!isHumanControlled)
            return;

        HandleInput();
        HandleRotation();
    }

    private void FixedUpdate()
    {
        if (!isHumanControlled)
            return;

        HandleMovement();
        HandleBallControl();
    }

    private void HandleInput()
    {
        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");

        moveDirection = new Vector3(-vertical, 0f, horizontal).normalized;

        if (Input.GetKeyDown(KeyCode.Space) && Time.time >= lastKickTime + kickCooldown)
        {
            TryKick();
        }

        if (Input.GetKeyDown(KeyCode.L) && Time.time >= lastKickTime + kickCooldown)
        {
            TryPass();
        }

        if (kickTypeManager != null)
        {
            if (Input.GetKeyDown(KeyCode.Alpha1))
                kickTypeManager.SetKickType(KickType.Normal);
            else if (Input.GetKeyDown(KeyCode.Alpha2))
                kickTypeManager.SetKickType(KickType.Curved);
            else if (Input.GetKeyDown(KeyCode.Alpha3))
                kickTypeManager.SetKickType(KickType.Heavy);
        }
    }

    private void HandleMovement()
    {
        Vector3 movement = moveDirection * moveSpeed;
        rb.linearVelocity = new Vector3(movement.x, rb.linearVelocity.y, movement.z);
    }

    private void HandleRotation()
    {
        if (moveDirection.magnitude > 0.1f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(moveDirection);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
        }
    }

    private void HandleBallControl()
    {
        BallPhysics ball = FindNearbyBall(controlRadius);
        if (ball == null)
        {
            controlledBall = null;
            return;
        }

        controlledBall = ball;

        Rigidbody ballRb = ball.GetComponent<Rigidbody>();
        if (ballRb == null)
            return;

        Vector3 desiredBallPosition = transform.position + transform.forward * idealBallDistance;
        desiredBallPosition.y = ball.transform.position.y;

        Vector3 toDesired = desiredBallPosition - ball.transform.position;
        toDesired.y = 0f;

        if (moveDirection.magnitude > 0.1f)
        {
            ballRb.AddForce(toDesired * dribbleStrength, ForceMode.Acceleration);

            Vector3 flatVelocity = new Vector3(ballRb.linearVelocity.x, 0f, ballRb.linearVelocity.z);

            if (flatVelocity.magnitude > maxControlledBallSpeed)
            {
                flatVelocity = flatVelocity.normalized * maxControlledBallSpeed;
                ballRb.linearVelocity = new Vector3(flatVelocity.x, ballRb.linearVelocity.y, flatVelocity.z);
            }
        }
        else
        {
            ballRb.linearVelocity = new Vector3(
                ballRb.linearVelocity.x * ballVelocityDamping,
                ballRb.linearVelocity.y,
                ballRb.linearVelocity.z * ballVelocityDamping
            );
        }
    }

    private void TryKick()
    {
        BallPhysics ball = FindNearbyBall(kickRadius);
        if (ball == null)
            return;

        Vector3 kickDirection = transform.forward;
        kickDirection.y = 0f;
        kickDirection.Normalize();

        if (kickTypeManager != null)
            kickTypeManager.ApplyKick(ball, kickDirection, kickForce);
        else
            ball.ApplyKickForce(kickDirection * kickForce);

        controlledBall = null;
        lastKickTime = Time.time;
    }

    private void TryPass()
    {
        BallPhysics ball = FindNearbyBall(kickRadius);
        if (ball == null || passTarget == null)
            return;

        Vector3 targetPosition = passTarget.position;

        Rigidbody targetRb = passTarget.GetComponent<Rigidbody>();
        if (targetRb != null)
        {
            Vector3 targetVelocity = targetRb.linearVelocity;
            targetVelocity.y = 0f;

            targetPosition += targetVelocity * passLeadTime;
        }

        Vector3 passDirection = targetPosition - ball.transform.position;
        passDirection.y = passAimHeight;

        float distanceToTarget = passDirection.magnitude;

        if (distanceToTarget < 0.1f)
            return;

        passDirection.Normalize();

        float calculatedPassForce = distanceToTarget * passForcePerMeter;
        calculatedPassForce = Mathf.Clamp(calculatedPassForce, minPassForce, maxPassForce);

        ball.ApplyKickForce(passDirection * calculatedPassForce);
        ball.SetLastKickType(KickType.Normal);

        controlledBall = null;
        lastKickTime = Time.time;
    }

    private BallPhysics FindNearbyBall(float radius)
    {
        Collider[] colliders = Physics.OverlapSphere(kickPoint.position, radius);

        foreach (Collider col in colliders)
        {
            BallPhysics ball = col.GetComponent<BallPhysics>();
            if (ball != null)
                return ball;
        }

        return null;
    }

    public void SetHumanControlled(bool value)
    {
        isHumanControlled = value;
        controlledBall = null;

        if (!isHumanControlled && rb != null)
        {
            rb.linearVelocity = Vector3.zero;
        }
    }

    public void SetPassTarget(Transform target)
    {
        passTarget = target;
    }

    public float GetMoveSpeed()
    {
        return moveSpeed;
    }

    private void OnDrawGizmosSelected()
    {
        if (kickPoint != null)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(kickPoint.position, kickRadius);

            Gizmos.color = Color.cyan;
            Gizmos.DrawWireSphere(kickPoint.position, controlRadius);
        }
    }
}
