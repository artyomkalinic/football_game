using UnityEngine;

public class LowFrictionZone : FieldZone
{
    [SerializeField] private float frictionMultiplier = 0.2f;

    protected override void Start()
    {
        zoneColor = Color.cyan;
        base.Start();
    }

    protected override void ApplyZoneEffect(BallPhysics ball)
    {
        ball.SetFrictionMultiplier(frictionMultiplier);
    }

    protected override void RemoveZoneEffect(BallPhysics ball)
    {
        ball.SetFrictionMultiplier(1f);
    }
}
