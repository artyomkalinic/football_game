using UnityEngine;

public class GoalkeeperAI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform ball;
    [SerializeField] private Transform goalLine;
    [SerializeField] private float goalWidth = 5f;
    
    [Header("Movement Settings")]
    [SerializeField] private float baseSpeed = 3f;
    [SerializeField] private float currentSpeed;
    [SerializeField] private float maxSpeed = 8f;
    [SerializeField] private float speedIncreasePerGoal = 0.5f;
    
    [Header("Reaction Settings")]
    [SerializeField] private float reactionDelay = 0.2f;
    [SerializeField] private float predictionDistance = 10f;
    
    [Header("AI Settings")]
    [SerializeField] private float minDistanceToReact = 15f;
    [SerializeField] private AnimationCurve reactionCurve = AnimationCurve.EaseInOut(0, 0, 1, 1);
    
    private Vector3 targetPosition;
    private float reactionTimer;
    private bool isReacting;
    private Rigidbody rb;
    
    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.constraints = RigidbodyConstraints.FreezeRotation | 
                           RigidbodyConstraints.FreezePositionY;
        }
        
        currentSpeed = baseSpeed;
    }
    
    private void Start()
    {
        if (goalLine == null)
        {
            goalLine = transform;
        }
        
        targetPosition = transform.position;
    }
    
    private void Update()
    {
        if (ball == null) return;
        
        TrackBall();
    }
    
    private void FixedUpdate()
    {
        MoveToTarget();
    }
    
    private void TrackBall()
    {
        float distanceToBall = Vector3.Distance(transform.position, ball.position);
        
        if (distanceToBall < minDistanceToReact && IsBallComingTowardsGoal())
        {
            if (!isReacting)
            {
                isReacting = true;
                reactionTimer = reactionDelay;
            }
            
            reactionTimer -= Time.deltaTime;
            
            if (reactionTimer <= 0)
            {
                PredictBallPosition();
            }
        }
        else
        {
            isReacting = false;
            targetPosition = goalLine.position;
        }
    }
    
    private bool IsBallComingTowardsGoal()
    {
        Rigidbody ballRb = ball.GetComponent<Rigidbody>();
        if (ballRb == null) return false;
        
        Vector3 ballVelocity = ballRb.linearVelocity;
        Vector3 toGoal = (goalLine.position - ball.position).normalized;
        
        float dot = Vector3.Dot(ballVelocity.normalized, toGoal);
        return dot > 0.3f; 
    }
    
    private void PredictBallPosition()
    {
        Rigidbody ballRb = ball.GetComponent<Rigidbody>();
        if (ballRb == null) return;
        
        Vector3 predictedPosition = ball.position + ballRb.linearVelocity * 0.5f;

        float halfWidth = goalWidth * 0.5f;
        float clampedX = Mathf.Clamp(
            predictedPosition.x,
            goalLine.position.x - halfWidth,
            goalLine.position.x + halfWidth
        );
        
        targetPosition = new Vector3(
            clampedX,
            goalLine.position.y,
            goalLine.position.z
        );
    }
    
    private void MoveToTarget()
    {
        Vector3 currentPos = transform.position;
        Vector3 direction = (targetPosition - currentPos).normalized;
        
        direction.y = 0;
        direction.z = 0;
        
        float distance = Vector3.Distance(currentPos, targetPosition);
        
        if (distance > 0.1f)
        {
            if (rb != null)
            {
                rb.linearVelocity = new Vector3(
                    direction.x * currentSpeed,
                    rb.linearVelocity.y,
                    0
                );
            }
            else
            {
                transform.position = Vector3.MoveTowards(
                    currentPos,
                    targetPosition,
                    currentSpeed * Time.fixedDeltaTime
                );
            }
        }
        else
        {
            if (rb != null)
            {
                rb.linearVelocity = new Vector3(0, rb.linearVelocity.y, 0);
            }
        }
    }
    
    public void OnGoalScored()
    {
        currentSpeed = Mathf.Min(currentSpeed + speedIncreasePerGoal, maxSpeed);
        Debug.Log($"Goalkeeper speed increased to: {currentSpeed}");
        
        reactionDelay = Mathf.Max(reactionDelay - 0.02f, 0.05f);
    }
    
    public void ResetDifficulty()
    {
        currentSpeed = baseSpeed;
        reactionDelay = 0.2f;
    }
    
    private void OnDrawGizmosSelected()
    {
        if (goalLine != null)
        {
            Gizmos.color = Color.red;
            float halfWidth = goalWidth * 0.5f;
            Vector3 left = goalLine.position + Vector3.left * halfWidth;
            Vector3 right = goalLine.position + Vector3.right * halfWidth;
            Gizmos.DrawLine(left, right);
        }
        
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(targetPosition, 0.3f);
    }
}
