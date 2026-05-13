using UnityEngine;
using System;

public class ScoringSystem : MonoBehaviour
{
    [Header("Base Points")]
    [SerializeField] private int baseGoalPoints = 100;
    
    [Header("Kick Type Multipliers")]
    [SerializeField] private float normalKickMultiplier = 1f;
    [SerializeField] private float curvedKickMultiplier = 1.5f;
    [SerializeField] private float heavyKickMultiplier = 1.3f;
    
    [Header("Condition Multipliers")]
    [SerializeField] private float wallBounceMultiplier = 1.2f;
    [SerializeField] private float slowZoneMultiplier = 1.3f;
    [SerializeField] private float multipleBouncesMultiplier = 1.5f;
    
    [Header("Combo Bonuses")]
    [SerializeField] private float comboBonus = 0.2f;
    
    public event Action<int, string> OnGoalScored;
    
    public int CalculateGoalScore(BallPhysics ball)
    {
        float totalMultiplier = 1f;
        string bonusDescription = "";
        int conditionCount = 0;
        
        KickType kickType = ball.GetLastKickType();
        switch (kickType)
        {
            case KickType.Normal:
                totalMultiplier *= normalKickMultiplier;
                break;
            case KickType.Curved:
                totalMultiplier *= curvedKickMultiplier;
                bonusDescription += "Curved Shot! ";
                conditionCount++;
                break;
            case KickType.Heavy:
                totalMultiplier *= heavyKickMultiplier;
                bonusDescription += "Power Shot! ";
                conditionCount++;
                break;
        }
        
        if (ball.BouncedOffWall())
        {
            totalMultiplier *= wallBounceMultiplier;
            bonusDescription += "Wall Bounce! ";
            conditionCount++;
            
            if (ball.GetWallBounceCount() > 1)
            {
                totalMultiplier *= multipleBouncesMultiplier;
                bonusDescription += $"x{ball.GetWallBounceCount()} Bounces! ";
                conditionCount++;
            }
        }
        
        if (ball.PassedThroughSlowZone())
        {
            totalMultiplier *= slowZoneMultiplier;
            bonusDescription += "Through Slow Zone! ";
            conditionCount++;
        }
        
        if (conditionCount > 1)
        {
            float comboMultiplier = 1f + (comboBonus * (conditionCount - 1));
            totalMultiplier *= comboMultiplier;
            bonusDescription += $"COMBO x{conditionCount}! ";
        }
        
        int finalScore = Mathf.RoundToInt(baseGoalPoints * totalMultiplier);
        
        OnGoalScored?.Invoke(finalScore, bonusDescription);
        
        return finalScore;
    }
    
    public string GetScoreBreakdown(BallPhysics ball)
    {
        string breakdown = $"Base: {baseGoalPoints} points\n";
        
        KickType kickType = ball.GetLastKickType();
        breakdown += $"Kick Type ({kickType}): x{GetKickTypeMultiplier(kickType)}\n";
        
        if (ball.BouncedOffWall())
        {
            breakdown += $"Wall Bounce: x{wallBounceMultiplier}\n";
            if (ball.GetWallBounceCount() > 1)
            {
                breakdown += $"Multiple Bounces ({ball.GetWallBounceCount()}): x{multipleBouncesMultiplier}\n";
            }
        }
        
        if (ball.PassedThroughSlowZone())
        {
            breakdown += $"Slow Zone: x{slowZoneMultiplier}\n";
        }
        
        return breakdown;
    }
    
    private float GetKickTypeMultiplier(KickType type)
    {
        switch (type)
        {
            case KickType.Normal: return normalKickMultiplier;
            case KickType.Curved: return curvedKickMultiplier;
            case KickType.Heavy: return heavyKickMultiplier;
            default: return 1f;
        }
    }
}
