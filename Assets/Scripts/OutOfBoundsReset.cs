using UnityEngine;

public class OutOfBoundsReset : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private BallPhysics ball;
    [SerializeField] private Transform ballStartPosition;

    [Header("Bounds")]
    [SerializeField] private float minX = -7f;
    [SerializeField] private float maxX = 4f;
    [SerializeField] private float minZ = -11f;
    [SerializeField] private float maxZ = 11f;
    [SerializeField] private float minY = -2f;

    [Header("Safety")]
    [SerializeField] private bool autoFitToWalls = true;
    [SerializeField] private float wallMargin = 0.8f;

    private void Awake()
    {
        if (ball == null)
            ball = FindFirstObjectByType<BallPhysics>();

        if (ballStartPosition == null)
        {
            GameObject start = GameObject.Find("BallStartPosition");
            if (start != null) ballStartPosition = start.transform;
        }

        if (autoFitToWalls)
            FitBoundsToWallObjects();
    }

    private void FitBoundsToWallObjects()
    {
        GameObject left = GameObject.Find("Wall_left");
        GameObject right = GameObject.Find("Wall_right");
        GameObject front = GameObject.Find("Wall_front");
        GameObject back = GameObject.Find("Wall_back");

        if (left != null && right != null)
        {
            float a = left.transform.position.x;
            float b = right.transform.position.x;
            minX = Mathf.Min(a, b) - wallMargin;
            maxX = Mathf.Max(a, b) + wallMargin;
        }

        if (front != null && back != null)
        {
            float a = front.transform.position.z;
            float b = back.transform.position.z;
            minZ = Mathf.Min(a, b) - wallMargin;
            maxZ = Mathf.Max(a, b) + wallMargin;
        }
    }

    private void Update()
    {
        if (ball == null || ballStartPosition == null)
            return;

        Vector3 pos = ball.transform.position;

        bool outX = pos.x < minX || pos.x > maxX;
        bool outZ = pos.z < minZ || pos.z > maxZ;
        bool outY = pos.y < minY;

        if (outX || outZ || outY)
        {
            Debug.Log($"OUT OF BOUNDS: pos = {pos}, outX={outX}, outZ={outZ}, outY={outY}");
            ball.ResetBall(ballStartPosition.position);
        }
    }
}
