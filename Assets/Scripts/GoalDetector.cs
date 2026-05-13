using UnityEngine;
using System;

public class GoalDetector : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private ScoringSystem scoringSystem;
    [SerializeField] private GoalkeeperAI goalkeeper;

    [Header("Settings")]
    [SerializeField] private bool isPlayerGoal = true;
    [SerializeField] private ParticleSystem goalEffect;
    [SerializeField] private float goalLockDuration = 2.2f;

    public event Action<int> OnGoalScored;

    private bool goalLocked = false;

    private void OnTriggerEnter(Collider other)
    {
        if (goalLocked)
            return;

        BallPhysics ball = other.GetComponent<BallPhysics>();

        if (ball != null && isPlayerGoal)
        {
            ProcessGoal(ball);
        }
    }

    private void ProcessGoal(BallPhysics ball)
    {
        goalLocked = true;

        int score = 100;

        if (scoringSystem != null)
        {
            score = scoringSystem.CalculateGoalScore(ball);
        }

        if (goalEffect != null)
        {
            goalEffect.Play();
        }

        OnGoalScored?.Invoke(score);

        if (goalkeeper != null)
        {
            goalkeeper.OnGoalScored();
        }

        Debug.Log($"GOAL! Score: {score}");

        Invoke(nameof(UnlockGoal), goalLockDuration);
    }

    private void UnlockGoal()
    {
        goalLocked = false;
    }
}
