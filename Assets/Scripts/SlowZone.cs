using UnityEngine;

public class SlowZone : FieldZone
{
    [SerializeField] private float slowRate = 0.05f;

    private BallPhysics currentBall;

    protected override void Start()
    {
        zoneColor = Color.magenta;
        base.Start();
    }

    protected override void ApplyZoneEffect(BallPhysics ball)
    {
        currentBall = ball;
    }

    protected override void RemoveZoneEffect(BallPhysics ball)
    {
        if (currentBall == ball)
        {
            currentBall = null;
        }
    }

    private void FixedUpdate()
    {
        if (currentBall != null)
        {
            currentBall.ApplySlowEffect(slowRate);
        }
    }
}
