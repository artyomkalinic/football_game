using UnityEngine;

public class HighFrictionZone : FieldZone
{
    [SerializeField] private float frictionMultiplier = 3f;

    protected override void Start()
    {
        zoneColor = Color.yellow;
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
