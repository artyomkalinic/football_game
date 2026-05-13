using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;

public class GameManager : MonoBehaviour
{
    [Header("Game Mode")]
    [SerializeField] private GameMode gameMode = GameMode.Score;
    [SerializeField] private int targetScore = 1000;
    [SerializeField] private float timeLimit = 180f; // 3 minutes
    
    [Header("References")]
    [SerializeField] private BallPhysics ball;
    [SerializeField] private Transform ballStartPosition;
    [SerializeField] private GoalDetector playerGoal;
    [SerializeField] private ScoringSystem scoringSystem;
    [SerializeField] private GoalkeeperAI goalkeeper;
    
    [Header("UI References")]
    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private TextMeshProUGUI timerText;
    [SerializeField] private TextMeshProUGUI kickTypeText;
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private TextMeshProUGUI finalScoreText;
    
    [Header("Current State")]
    private int currentScore = 0;
    private float currentTime = 0;
    private bool gameActive = false;
    
    public enum GameMode
    {
        Score, 
        Time,   
        Endless   
    }
    
    private void Start()
    {
        InitializeGame();
    }
    
    private void Update()
    {
        if (!gameActive) return;
        
        UpdateTimer();
        CheckWinCondition();
    }
    
    private void InitializeGame()
    {
        if (playerGoal != null)
        {
            playerGoal.OnGoalScored += OnGoalScored;
        }
        
        if (scoringSystem != null)
        {
            scoringSystem.OnGoalScored += OnGoalScoredWithBonus;
        }
        
        ResetBall();
        currentScore = 0;
        currentTime = (gameMode == GameMode.Time) ? timeLimit : 0;
        gameActive = true;
        
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(false);
        }
        
        UpdateUI();
    }
    
    private void OnGoalScored(int score)
    {
        currentScore += score;
        
        Invoke(nameof(ResetBall), 2f);
        
        UpdateUI();
    }
    
    private void OnGoalScoredWithBonus(int score, string bonusDescription)
    {
        Debug.Log($"Goal scored with bonuses: {bonusDescription}");
    }
    
    private void UpdateTimer()
    {
        if (gameMode == GameMode.Time)
        {
            currentTime -= Time.deltaTime;
            if (currentTime <= 0)
            {
                currentTime = 0;
                EndGame();
            }
        }
        else
        {
            currentTime += Time.deltaTime;
        }
        
        UpdateUI();
    }
    
    private void CheckWinCondition()
    {
        if (gameMode == GameMode.Score && currentScore >= targetScore)
        {
            EndGame();
        }
    }
    
    private void ResetBall()
    {
        if (ball != null && ballStartPosition != null)
        {
            ball.ResetBall(ballStartPosition.position);
        }
    }
    
    private void UpdateUI()
    {
        if (scoreText != null)
        {
            scoreText.text = $"Score: {currentScore}";
            
            if (gameMode == GameMode.Score)
            {
                scoreText.text += $" / {targetScore}";
            }
        }
        
        if (timerText != null)
        {
            int minutes = Mathf.FloorToInt(currentTime / 60);
            int seconds = Mathf.FloorToInt(currentTime % 60);
            timerText.text = $"Time: {minutes:00}:{seconds:00}";
        }
    }
    
    public void UpdateKickTypeUI(KickType type)
    {
        if (kickTypeText != null)
        {
            kickTypeText.text = $"Kick: {type}";
            
            switch (type)
            {
                case KickType.Normal:
                    kickTypeText.color = Color.white;
                    break;
                case KickType.Curved:
                    kickTypeText.color = Color.cyan;
                    break;
                case KickType.Heavy:
                    kickTypeText.color = Color.red;
                    break;
            }
        }
    }
    
    private void EndGame()
    {
        gameActive = false;
        
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
        }
        
        if (finalScoreText != null)
        {
            finalScoreText.text = $"Final Score: {currentScore}";
        }
        
        Debug.Log($"Game Over! Final Score: {currentScore}");
    }
    
    public void RestartGame()
    {
        if (goalkeeper != null)
        {
            goalkeeper.ResetDifficulty();
        }
        
        InitializeGame();
    }
    
    public void SetGameMode(int mode)
    {
        gameMode = (GameMode)mode;
    }
    
    private void OnDestroy()
    {
        if (playerGoal != null)
        {
            playerGoal.OnGoalScored -= OnGoalScored;
        }
        
        if (scoringSystem != null)
        {
            scoringSystem.OnGoalScored -= OnGoalScoredWithBonus;
        }
    }
}
