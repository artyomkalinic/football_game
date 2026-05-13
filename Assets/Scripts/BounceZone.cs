using UnityEngine;

public class BounceZone : FieldZone
{
    [SerializeField] private float bounceMultiplier = 2f;

    protected override void Start()
    {
        zoneColor = Color.orange;
        base.Start();
    }

    protected override void ApplyZoneEffect(BallPhysics ball)
    {
        ball.SetBounceMultiplier(bounceMultiplier);
    }

    protected override void RemoveZoneEffect(BallPhysics ball)
    {
        ball.SetBounceMultiplier(1f);
    }
}
